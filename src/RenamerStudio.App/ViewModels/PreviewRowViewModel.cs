// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using RenamerStudio.Core.Models;

namespace RenamerStudio.App.ViewModels;

public sealed class PreviewRowViewModel : ViewModelBase
{
    private readonly Action _onIncludeToggled;
    private PreviewItem _preview;

    public PreviewRowViewModel(PreviewItem preview, Action onIncludeToggled)
    {
        _preview = preview;
        _onIncludeToggled = onIncludeToggled;
    }

    public FileEntry Entry => _preview.Entry;
    public PreviewItem Preview => _preview;

    public bool IsIncluded
    {
        get => _preview.Entry.IsIncluded;
        set
        {
            if (_preview.Entry.IsIncluded == value) return;
            _preview.Entry.IsIncluded = value;
            OnPropertyChanged();
            _onIncludeToggled();
        }
    }

    public string OriginalName => _preview.Entry.OriginalName;
    public string ProposedName => _preview.ProposedName;
    public string RelativeSubfolder => _preview.Entry.RelativeSubfolder;
    public string TypeBadge => _preview.Entry.IsDirectory ? "Pasta" : "Arquivo";
    public bool IsDirectory => _preview.Entry.IsDirectory;
    public DateTime ModifiedDate => _preview.Entry.LastWriteTime;
    public string ModifiedDisplay => _preview.Entry.LastWriteTime.ToString("dd/MM/yyyy HH:mm");
    public string ExifDisplay => _preview.Entry.ExifDateTaken?.ToString("dd/MM/yyyy HH:mm") ?? "—";
    public long SizeBytes => _preview.Entry.SizeBytes;
    public string SizeDisplay => _preview.Entry.IsDirectory ? "—" : FormatSize(_preview.Entry.SizeBytes);

    public PreviewStatus Status => _preview.Status;
    public IReadOnlyList<DiffSegment> DiffSegments => _preview.DiffSegments;
    public string? TooltipMessage => _preview.ErrorMessage ?? _preview.WarningMessage;

    public void UpdatePreview(PreviewItem updated)
    {
        _preview = updated;
        OnPropertyChanged(nameof(Preview));
        OnPropertyChanged(nameof(ProposedName));
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(DiffSegments));
        OnPropertyChanged(nameof(TooltipMessage));
    }

    private static string FormatSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        if (bytes < 1024L * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
        return $"{bytes / (1024.0 * 1024.0 * 1024.0):F2} GB";
    }
}
