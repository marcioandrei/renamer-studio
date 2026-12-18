// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Text;
using System.Text.Json;
using RenamerStudio.Core.Models;

namespace RenamerStudio.Core.Services;

/// <summary>
/// Persiste preferências do usuário (tema claro/escuro, última pasta, pastas recentes e opções).
/// </summary>
public sealed class SettingsService
{
    private const int MaxRecentFolders = 10;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _settingsFilePath;

    public SettingsService(string? customDirectory = null)
    {
        string dir = customDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RenamerStudio");
        _settingsFilePath = Path.Combine(dir, "settings.json");
    }

    public AppSettings Load()
    {
        try
        {
            if (File.Exists(_settingsFilePath))
            {
                string json = File.ReadAllText(_settingsFilePath, Encoding.UTF8);
                return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
            }
        }
        catch
        {
            // Retorna configuração padrão se houver erro de leitura
        }

        return new AppSettings();
    }

    public void Save(AppSettings settings)
    {
        try
        {
            string? dir = Path.GetDirectoryName(_settingsFilePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(_settingsFilePath, JsonSerializer.Serialize(settings, JsonOptions), Encoding.UTF8);
        }
        catch
        {
            // Falha silenciosa em preferências não bloqueia o uso
        }
    }

    public static void RegisterRecentFolder(AppSettings settings, string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
            return;

        string normalized = Path.GetFullPath(folderPath).TrimEnd(Path.DirectorySeparatorChar);
        settings.LastFolder = normalized;
        settings.RecentFolders.RemoveAll(f => string.Equals(f, normalized, StringComparison.OrdinalIgnoreCase));
        settings.RecentFolders.Insert(0, normalized);

        if (settings.RecentFolders.Count > MaxRecentFolders)
            settings.RecentFolders.RemoveRange(MaxRecentFolders, settings.RecentFolders.Count - MaxRecentFolders);
    }
}
