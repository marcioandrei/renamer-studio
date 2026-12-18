// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

namespace RenamerStudio.Core.Models;

public sealed class AppSettings
{
    public string Theme { get; set; } = "Light";
    public string? LastFolder { get; set; }
    public List<string> RecentFolders { get; set; } = new();
    public bool ProtectExtension { get; set; } = true;
    public bool IncludeSubfolders { get; set; } = false;
    public bool IncludeDirectories { get; set; } = false;
    public string LastFilter { get; set; } = "*";
}
