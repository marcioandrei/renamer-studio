// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

namespace RenamerStudio.Core.Models;

public sealed record RenameOperationItem(
    string OriginalFullPath,
    string NewFullPath,
    bool IsDirectory);

public sealed class BatchHistoryRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public DateTime ExecutedAt { get; set; } = DateTime.Now;
    public string RootFolder { get; set; } = string.Empty;
    public bool IsUndone { get; set; }
    public DateTime? UndoneAt { get; set; }
    public List<RenameOperationItem> Operations { get; set; } = new();

    public int ItemCount => Operations.Count;
}
