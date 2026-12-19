// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Text.RegularExpressions;
using RenamerStudio.Core.Models;

namespace RenamerStudio.Core.Services;

public sealed class FolderScanResult
{
    public List<FileEntry> Entries { get; init; } = new();
    public Dictionary<string, HashSet<string>> AllExistingNamesByDirectory { get; init; } =
        new(StringComparer.OrdinalIgnoreCase);
}

/// <summary>
/// Lê arquivos (e opcionalmente subpastas e diretórios) aplicando filtros estilo Windows (*.jpg;*.png, Aula*).
/// Ignora itens ocultos ou de sistema por segurança.
/// </summary>
public static class FolderScannerService
{
    public static FolderScanResult ScanFolder(
        string folderPath,
        string filterPattern,
        bool includeSubfolders,
        bool includeDirectories,
        bool readExif = true)
    {
        var result = new FolderScanResult();
        if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
            return result;

        string normalizedRoot = Path.GetFullPath(folderPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var matchers = BuildFilterRegexes(filterPattern);

        var directoriesToScan = new Queue<string>();
        directoriesToScan.Enqueue(normalizedRoot);

        while (directoriesToScan.Count > 0)
        {
            string currentDir = directoriesToScan.Dequeue();
            var existingNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            result.AllExistingNamesByDirectory[currentDir] = existingNames;

            IEnumerable<FileSystemInfo> children;
            try
            {
                var dirInfo = new DirectoryInfo(currentDir);
                children = dirInfo.EnumerateFileSystemInfos();
            }
            catch
            {
                continue;
            }

            foreach (var info in children)
            {
                // Registra TODOS os nomes (mesmo ocultos/não filtrados) para detecção segura de conflitos
                existingNames.Add(info.Name);

                bool isHiddenOrSystem = (info.Attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0;
                if (isHiddenOrSystem)
                    continue;

                if (info is DirectoryInfo subDir)
                {
                    if (includeSubfolders)
                        directoriesToScan.Enqueue(subDir.FullName);

                    if (includeDirectories && MatchesAny(subDir.Name, matchers))
                    {
                        result.Entries.Add(CreateEntry(subDir, normalizedRoot, isDirectory: true, readExif: false));
                    }
                }
                else if (info is FileInfo file)
                {
                    if (MatchesAny(file.Name, matchers))
                    {
                        result.Entries.Add(CreateEntry(file, normalizedRoot, isDirectory: false, readExif: readExif));
                    }
                }
            }
        }

        // Ordenação padrão: Subpasta -> Nome original (ordem numérica natural, estilo Windows Explorer)
        result.Entries.Sort((a, b) =>
        {
            int c = NaturalStringComparer.Instance.Compare(a.RelativeSubfolder, b.RelativeSubfolder);
            return c != 0 ? c : NaturalStringComparer.Instance.Compare(a.OriginalName, b.OriginalName);
        });

        return result;
    }

    public static FolderScanResult ScanExplicitPaths(
        IEnumerable<string> paths,
        string filterPattern = "*",
        bool includeSubfolders = false,
        bool includeDirectories = false,
        bool readExif = true)
    {
        var result = new FolderScanResult();
        var seenDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenEntries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var matchers = BuildFilterRegexes(filterPattern);

        foreach (string rawPath in paths)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
                continue;

            string fullPath = Path.GetFullPath(rawPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string? parentDir = Path.GetDirectoryName(fullPath);
            if (string.IsNullOrEmpty(parentDir))
                continue;

            if (File.Exists(fullPath))
            {
                RegisterExistingNames(parentDir, seenDirs, result.AllExistingNamesByDirectory);
                var fi = new FileInfo(fullPath);
                if ((fi.Attributes & (FileAttributes.Hidden | FileAttributes.System)) == 0 &&
                    seenEntries.Add(fi.FullName))
                {
                    result.Entries.Add(CreateEntry(fi, parentDir, isDirectory: false, readExif: readExif));
                }
            }
            else if (Directory.Exists(fullPath))
            {
                var di = new DirectoryInfo(fullPath);
                if ((di.Attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0)
                    continue;

                if (includeDirectories)
                {
                    // Modo "Pastas" marcado: lista as próprias pastas arrastadas para renomear seus nomes
                    RegisterExistingNames(parentDir, seenDirs, result.AllExistingNamesByDirectory);
                    if (seenEntries.Add(di.FullName))
                    {
                        result.Entries.Add(CreateEntry(di, parentDir, isDirectory: true, readExif: false));
                    }
                }
                else
                {
                    // Modo padrão ("Pastas" desmarcado): varre os arquivos internos de cada pasta arrastada
                    var subScan = ScanFolder(fullPath, filterPattern, includeSubfolders, includeDirectories: false, readExif: readExif);

                    foreach (var kv in subScan.AllExistingNamesByDirectory)
                        result.AllExistingNamesByDirectory[kv.Key] = kv.Value;

                    string folderLabel = di.Name;
                    foreach (var entry in subScan.Entries)
                    {
                        if (!seenEntries.Add(entry.FullPath))
                            continue;

                        entry.RelativeSubfolder = string.IsNullOrEmpty(entry.RelativeSubfolder)
                            ? folderLabel
                            : Path.Combine(folderLabel, entry.RelativeSubfolder);
                        result.Entries.Add(entry);
                    }
                }
            }
        }

        result.Entries.Sort((a, b) =>
        {
            int c = NaturalStringComparer.Instance.Compare(a.RelativeSubfolder, b.RelativeSubfolder);
            return c != 0 ? c : NaturalStringComparer.Instance.Compare(a.OriginalName, b.OriginalName);
        });

        return result;
    }

    private static void RegisterExistingNames(
        string directory,
        HashSet<string> seenDirs,
        Dictionary<string, HashSet<string>> targetMap)
    {
        if (!seenDirs.Add(directory))
            return;

        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var name in Directory.EnumerateFileSystemEntries(directory).Select(Path.GetFileName))
            {
                if (!string.IsNullOrEmpty(name))
                    existing.Add(name);
            }
        }
        catch { }

        targetMap[directory] = existing;
    }

    private static FileEntry CreateEntry(FileSystemInfo info, string rootFolder, bool isDirectory, bool readExif)
    {
        string parentDir = Path.GetDirectoryName(info.FullName) ?? rootFolder;
        string rel = Path.GetRelativePath(rootFolder, parentDir);
        if (rel == ".")
            rel = string.Empty;

        long size = info is FileInfo fi ? fi.Length : 0;
        DateTime? exif = (!isDirectory && readExif && ExifDateReader.IsSupportedExtension(info.FullName))
            ? ExifDateReader.TryReadDateTaken(info.FullName)
            : null;

        return new FileEntry
        {
            FullPath = info.FullName,
            DirectoryPath = parentDir,
            RelativeSubfolder = rel,
            OriginalName = info.Name,
            IsDirectory = isDirectory,
            LastWriteTime = info.LastWriteTime,
            CreationTime = info.CreationTime,
            ExifDateTaken = exif,
            SizeBytes = size,
            IsIncluded = true
        };
    }

    public static List<Regex> BuildFilterRegexes(string? filterPattern)
    {
        var list = new List<Regex>();
        string raw = string.IsNullOrWhiteSpace(filterPattern) ? "*" : filterPattern;

        foreach (string part in raw.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string pattern = "^" + Regex.Escape(part)
                .Replace(@"\*", ".*")
                .Replace(@"\?", ".") + "$";
            list.Add(new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled));
        }

        if (list.Count == 0)
            list.Add(new Regex("^.*$", RegexOptions.Compiled));

        return list;
    }

    private static bool MatchesAny(string fileName, List<Regex> matchers)
    {
        foreach (var regex in matchers)
        {
            if (regex.IsMatch(fileName))
                return true;
        }
        return false;
    }
}
