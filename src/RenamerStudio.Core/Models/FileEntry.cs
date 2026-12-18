// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

namespace RenamerStudio.Core.Models;

/// <summary>
/// Representa um arquivo ou pasta carregado na lista do Renamer-Studio.
/// </summary>
public sealed class FileEntry
{
    public string FullPath { get; set; } = string.Empty;
    public string DirectoryPath { get; set; } = string.Empty;
    public string RelativeSubfolder { get; set; } = string.Empty;
    public string OriginalName { get; set; } = string.Empty;
    public bool IsDirectory { get; set; }
    public DateTime LastWriteTime { get; set; }
    public DateTime CreationTime { get; set; }
    public DateTime? ExifDateTaken { get; set; }
    public long SizeBytes { get; set; }
    public bool IsIncluded { get; set; } = true;

    /// <summary>
    /// Separa o nome em (baseName, extension).
    /// Pastas e arquivos ocultos estilo ".gitignore" mantêm extensão vazia.
    /// </summary>
    public static (string BaseName, string Extension) SplitName(string fileName, bool isDirectory)
    {
        if (isDirectory || string.IsNullOrEmpty(fileName))
            return (fileName, string.Empty);

        int lastDot = fileName.LastIndexOf('.');
        if (lastDot <= 0)
            return (fileName, string.Empty);

        return (fileName[..lastDot], fileName[lastDot..]);
    }
}
