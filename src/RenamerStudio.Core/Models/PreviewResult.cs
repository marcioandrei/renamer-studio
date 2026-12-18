// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

namespace RenamerStudio.Core.Models;

public enum PreviewStatus
{
    Unchanged,
    WillRename,
    Warning,
    Error
}

public enum DiffKind
{
    Unchanged,
    Added
}

public sealed record DiffSegment(string Text, DiffKind Kind);

public sealed class PreviewItem
{
    public required FileEntry Entry { get; init; }
    public string ProposedName { get; set; } = string.Empty;
    public PreviewStatus Status { get; set; } = PreviewStatus.Unchanged;
    public string? ErrorMessage { get; set; }
    public string? WarningMessage { get; set; }
    public IReadOnlyList<DiffSegment> DiffSegments { get; set; } = Array.Empty<DiffSegment>();

    public bool HasChange => !string.Equals(Entry.OriginalName, ProposedName, StringComparison.Ordinal);

    public string TargetFullPath => Path.Combine(Entry.DirectoryPath, ProposedName);
}
