// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Buffers.Binary;
using System.Globalization;
using System.Text;

namespace RenamerStudio.Core.Services;

/// <summary>
/// Leitor leve de data de captura EXIF (DateTimeOriginal / DateTime) em C# puro,
/// sem decodificar a imagem inteira e sem dependências externas.
/// Suporta arquivos JPEG e TIFF (Little-Endian "II" e Big-Endian "MM").
/// </summary>
public static class ExifDateReader
{
    private const ushort TagExifIfdPointer = 0x8769;
    private const ushort TagDateTimeOriginal = 0x9003;
    private const ushort TagDateTimeDigitized = 0x9004;
    private const ushort TagDateTime = 0x0132;

    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".tif", ".tiff"
    };

    public static bool IsSupportedExtension(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path));

    public static DateTime? TryReadDateTaken(string filePath)
    {
        if (!IsSupportedExtension(filePath))
            return null;

        try
        {
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return TryReadDateTaken(fs);
        }
        catch
        {
            return null;
        }
    }

    public static DateTime? TryReadDateTaken(Stream stream)
    {
        try
        {
            if (stream.Length < 12)
                return null;

            Span<byte> header = stackalloc byte[4];
            if (stream.Read(header) < 4)
                return null;

            // JPEG SOI: FF D8
            if (header[0] == 0xFF && header[1] == 0xD8)
            {
                stream.Position = 2;
                return ReadFromJpeg(stream);
            }

            // TIFF direto: "II" 2A 00 ou "MM" 00 2A
            if ((header[0] == 'I' && header[1] == 'I' && header[2] == 0x2A && header[3] == 0x00) ||
                (header[0] == 'M' && header[1] == 'M' && header[2] == 0x00 && header[3] == 0x2A))
            {
                stream.Position = 0;
                int toRead = (int)Math.Min(stream.Length, 256 * 1024);
                var buffer = new byte[toRead];
                int read = stream.Read(buffer, 0, toRead);
                return ParseTiffHeader(buffer.AsSpan(0, read));
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    private static DateTime? ReadFromJpeg(Stream stream)
    {
        Span<byte> markerBuf = stackalloc byte[4];

        while (stream.Position < stream.Length - 4)
        {
            int b = stream.ReadByte();
            if (b != 0xFF)
                return null;

            // Pula bytes 0xFF de preenchimento
            do
            {
                b = stream.ReadByte();
                if (b < 0) return null;
            } while (b == 0xFF);

            // Start of Scan (0xDA) ou EOI (0xD9): metadados terminaram
            if (b == 0xDA || b == 0xD9)
                return null;

            int lenHi = stream.ReadByte();
            int lenLo = stream.ReadByte();
            if (lenHi < 0 || lenLo < 0) return null;

            int segmentLength = (lenHi << 8) | lenLo;
            if (segmentLength < 2) return null;

            int payloadLength = segmentLength - 2;

            // APP1 = 0xE1
            if (b == 0xE1 && payloadLength >= 14)
            {
                var payload = new byte[payloadLength];
                int read = ReadExact(stream, payload);
                if (read >= 14 &&
                    payload[0] == 'E' && payload[1] == 'x' && payload[2] == 'i' &&
                    payload[3] == 'f' && payload[4] == 0 && payload[5] == 0)
                {
                    var dt = ParseTiffHeader(payload.AsSpan(6, read - 6));
                    if (dt.HasValue)
                        return dt;
                }
            }
            else
            {
                stream.Seek(payloadLength, SeekOrigin.Current);
            }
        }

        return null;
    }

    private static int ReadExact(Stream stream, byte[] buffer)
    {
        int total = 0;
        while (total < buffer.Length)
        {
            int n = stream.Read(buffer, total, buffer.Length - total);
            if (n <= 0) break;
            total += n;
        }
        return total;
    }

    private static DateTime? ParseTiffHeader(ReadOnlySpan<byte> tiff)
    {
        if (tiff.Length < 8)
            return null;

        bool littleEndian;
        if (tiff[0] == 'I' && tiff[1] == 'I')
            littleEndian = true;
        else if (tiff[0] == 'M' && tiff[1] == 'M')
            littleEndian = false;
        else
            return null;

        ushort magic = ReadUInt16(tiff, 2, littleEndian);
        if (magic != 42)
            return null;

        uint ifd0Offset = ReadUInt32(tiff, 4, littleEndian);
        DateTime? fallbackDateTime = null;
        uint? exifSubIfdOffset = null;

        if (TryScanIfd(tiff, ifd0Offset, littleEndian, out var dtOrig, out var dtFallback, out exifSubIfdOffset))
        {
            if (dtOrig.HasValue) return dtOrig;
            fallbackDateTime = dtFallback;
        }

        if (exifSubIfdOffset.HasValue)
        {
            if (TryScanIfd(tiff, exifSubIfdOffset.Value, littleEndian, out var subOrig, out var subFallback, out _))
            {
                if (subOrig.HasValue) return subOrig;
                fallbackDateTime ??= subFallback;
            }
        }

        return fallbackDateTime;
    }

    private static bool TryScanIfd(
        ReadOnlySpan<byte> tiff,
        uint ifdOffset,
        bool littleEndian,
        out DateTime? dateTimeOriginal,
        out DateTime? fallbackDate,
        out uint? exifIfdPointer)
    {
        dateTimeOriginal = null;
        fallbackDate = null;
        exifIfdPointer = null;

        if (ifdOffset > int.MaxValue || (int)ifdOffset + 2 > tiff.Length)
            return false;

        int pos = (int)ifdOffset;
        ushort entryCount = ReadUInt16(tiff, pos, littleEndian);
        pos += 2;

        for (int i = 0; i < entryCount; i++)
        {
            if (pos + 12 > tiff.Length)
                break;

            ushort tag = ReadUInt16(tiff, pos, littleEndian);
            ushort type = ReadUInt16(tiff, pos + 2, littleEndian);
            uint count = ReadUInt32(tiff, pos + 4, littleEndian);
            uint valueOrOffset = ReadUInt32(tiff, pos + 8, littleEndian);

            if (tag == TagExifIfdPointer && (type == 4 || type == 13))
            {
                exifIfdPointer = valueOrOffset;
            }
            else if (type == 2 && count >= 19 &&
                     (tag == TagDateTimeOriginal || tag == TagDateTimeDigitized || tag == TagDateTime))
            {
                int strOffset = (int)valueOrOffset;
                int strLen = (int)Math.Min(count, 32);
                if (strOffset >= 0 && strOffset + strLen <= tiff.Length)
                {
                    string raw = Encoding.ASCII.GetString(tiff.Slice(strOffset, strLen)).TrimEnd('\0', ' ');
                    if (TryParseExifDate(raw, out var parsed))
                    {
                        if (tag == TagDateTimeOriginal)
                            dateTimeOriginal = parsed;
                        else
                            fallbackDate ??= parsed;
                    }
                }
            }

            pos += 12;
        }

        return true;
    }

    private static bool TryParseExifDate(string raw, out DateTime result)
    {
        // Formato padrão EXIF: "yyyy:MM:dd HH:mm:ss"
        if (DateTime.TryParseExact(
                raw,
                ["yyyy:MM:dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss", "yyyy:MM:dd"],
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result))
        {
            return true;
        }

        result = default;
        return false;
    }

    private static ushort ReadUInt16(ReadOnlySpan<byte> data, int offset, bool littleEndian) =>
        littleEndian
            ? BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(offset, 2))
            : BinaryPrimitives.ReadUInt16BigEndian(data.Slice(offset, 2));

    private static uint ReadUInt32(ReadOnlySpan<byte> data, int offset, bool littleEndian) =>
        littleEndian
            ? BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset, 4))
            : BinaryPrimitives.ReadUInt32BigEndian(data.Slice(offset, 4));
}
