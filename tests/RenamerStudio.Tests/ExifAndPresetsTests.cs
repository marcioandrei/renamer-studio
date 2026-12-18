// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Buffers.Binary;
using System.Text;
using RenamerStudio.Core.Rules;
using RenamerStudio.Core.Services;

namespace RenamerStudio.Tests;

public sealed class ExifAndPresetsTests : IDisposable
{
    private readonly string _tempDir;

    public ExifAndPresetsTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "RenamerStudioPresets_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_tempDir)) Directory.Delete(_tempDir, true); } catch { }
    }

    [Fact]
    public void ExifDateReader_ParsesSyntheticJpegDateTimeOriginal()
    {
        // Monta um cabeçalho JPEG APP1/Exif Little-Endian mínimo contendo Tag 0x9003 (DateTimeOriginal)
        byte[] jpeg = BuildMinimalExifJpeg("2025:11:04 16:22:09");
        using var ms = new MemoryStream(jpeg);

        DateTime? parsed = ExifDateReader.TryReadDateTaken(ms);
        Assert.Equal(new DateTime(2025, 11, 4, 16, 22, 9), parsed);
    }

    [Fact]
    public void RulePresetService_RoundTripsJsonWithAllRuleTypes()
    {
        string presetPath = Path.Combine(_tempDir, "padrao.regras");
        var rules = new List<RenameRule>
        {
            new PositionRule { StartPosition = 1, EndPosition = 4, ReplaceWith = "X", CountFromEnd = true },
            new ReplaceRule { SearchText = "cas", ReplaceWith = "KAZ", UseRegex = true, IsEnabled = false },
            new CaseRule { Mode = CaseMode.TitlePortuguese },
            new CleanupRule { RemoveAccents = true, RemoveCopySuffixes = true },
            new DateMetadataRule { Source = DateSource.ExifDateTaken, DateFormat = "yyyy-MM-dd" },
            new ExtensionRule { Action = ExtensionAction.ToLower }
        };

        RulePresetService.Save(presetPath, protectExtension: false, rules);
        var loaded = RulePresetService.Load(presetPath);

        Assert.False(loaded.ProtectExtension);
        Assert.Equal(6, loaded.Rules.Count);
        Assert.IsType<PositionRule>(loaded.Rules[0]);
        Assert.False(loaded.Rules[1].IsEnabled);
        Assert.True(((ReplaceRule)loaded.Rules[1]).UseRegex);
        Assert.IsType<ExtensionRule>(loaded.Rules[5]);
    }

    [Fact]
    public void RulePresetService_ImportsLegacyXmlV12()
    {
        string xml = """
            <?xml version="1.0" encoding="utf-8"?>
            <ConjuntoRegras>
              <NaoAlterarExtensao>true</NaoAlterarExtensao>
              <Regras>
                <Regra>
                  <Tipo>Trocar</Tipo>
                  <Procurar>CAS</Procurar>
                  <TrocarPor>KAZ</TrocarPor>
                  <DiferenciarMaiusculas>true</DiferenciarMaiusculas>
                </Regra>
                <Regra>
                  <Tipo>Espacos</Tipo>
                  <Acao>Substituir</Acao>
                  <SubstituirPor>_</SubstituirPor>
                </Regra>
                <Regra>
                  <Tipo>Numeracao</Tipo>
                  <ComecarEm>10</ComecarEm>
                  <Passo>5</Passo>
                  <Digitos>3</Digitos>
                  <TextoAntes>Aula_</TextoAntes>
                  <TextoDepois>-</TextoDepois>
                  <Onde>Inicio</Onde>
                </Regra>
              </Regras>
            </ConjuntoRegras>
            """;

        string xmlPath = Path.Combine(_tempDir, "legado.regras");
        File.WriteAllText(xmlPath, xml, Encoding.UTF8);

        var loaded = RulePresetService.Load(xmlPath);
        Assert.True(loaded.ProtectExtension);
        Assert.Equal(3, loaded.Rules.Count);

        var r0 = Assert.IsType<ReplaceRule>(loaded.Rules[0]);
        Assert.Equal("CAS", r0.SearchText);
        Assert.True(r0.CaseSensitive);

        var r1 = Assert.IsType<SpaceRule>(loaded.Rules[1]);
        Assert.Equal(SpaceAction.ReplaceWith, r1.Action);
        Assert.Equal("_", r1.Replacement);

        var r2 = Assert.IsType<NumberingRule>(loaded.Rules[2]);
        Assert.Equal(10, r2.StartNumber);
        Assert.Equal(5, r2.Step);
        Assert.Equal(3, r2.Digits);
    }

    private static byte[] BuildMinimalExifJpeg(string exifDateString)
    {
        // TIFF header (8) + IFD0 (2 + 12 + 4 = 18) + ExifIFD (2 + 12 + 4 = 18) + ASCII string (20) = 64 bytes
        var tiff = new byte[64];
        tiff[0] = (byte)'I';
        tiff[1] = (byte)'I';
        BinaryPrimitives.WriteUInt16LittleEndian(tiff.AsSpan(2), 42);
        BinaryPrimitives.WriteUInt32LittleEndian(tiff.AsSpan(4), 8); // IFD0 offset

        // IFD0 at offset 8: 1 entry (0x8769 ExifIFDPointer -> 26)
        BinaryPrimitives.WriteUInt16LittleEndian(tiff.AsSpan(8), 1);
        BinaryPrimitives.WriteUInt16LittleEndian(tiff.AsSpan(10), 0x8769);
        BinaryPrimitives.WriteUInt16LittleEndian(tiff.AsSpan(12), 4); // LONG
        BinaryPrimitives.WriteUInt32LittleEndian(tiff.AsSpan(14), 1);
        BinaryPrimitives.WriteUInt32LittleEndian(tiff.AsSpan(18), 26); // ExifIFD offset

        // ExifIFD at offset 26: 1 entry (0x9003 DateTimeOriginal -> 44)
        BinaryPrimitives.WriteUInt16LittleEndian(tiff.AsSpan(26), 1);
        BinaryPrimitives.WriteUInt16LittleEndian(tiff.AsSpan(28), 0x9003);
        BinaryPrimitives.WriteUInt16LittleEndian(tiff.AsSpan(30), 2); // ASCII
        BinaryPrimitives.WriteUInt32LittleEndian(tiff.AsSpan(32), 20);
        BinaryPrimitives.WriteUInt32LittleEndian(tiff.AsSpan(36), 44);

        Encoding.ASCII.GetBytes(exifDateString + "\0").CopyTo(tiff, 44);

        using var ms = new MemoryStream();
        ms.Write([0xFF, 0xD8]); // SOI
        ms.Write([0xFF, 0xE1]); // APP1
        ushort app1Len = (ushort)(2 + 6 + tiff.Length);
        ms.WriteByte((byte)(app1Len >> 8));
        ms.WriteByte((byte)(app1Len & 0xFF));
        ms.Write("Exif\0\0"u8);
        ms.Write(tiff);
        ms.Write([0xFF, 0xD9]); // EOI
        return ms.ToArray();
    }
}
