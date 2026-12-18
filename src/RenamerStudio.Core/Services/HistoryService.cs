// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Text;
using System.Text.Json;
using RenamerStudio.Core.Models;

namespace RenamerStudio.Core.Services;

/// <summary>
/// Persiste o histórico de lotes renomeados em JSON para permitir desfazer
/// renomeações mesmo após fechar e reabrir o Renamer-Studio.
/// </summary>
public sealed class HistoryService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _historyDir;

    public HistoryService(string? customDirectory = null)
    {
        _historyDir = customDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RenamerStudio",
            "history");
    }

    public string HistoryDirectory => _historyDir;

    public void SaveRecord(BatchHistoryRecord record)
    {
        Directory.CreateDirectory(_historyDir);
        string fileName = $"{record.ExecutedAt:yyyyMMdd_HHmmss}_{record.Id}.json";
        string path = Path.Combine(_historyDir, fileName);
        File.WriteAllText(path, JsonSerializer.Serialize(record, JsonOptions), Encoding.UTF8);
    }

    public List<BatchHistoryRecord> LoadAll()
    {
        var records = new List<BatchHistoryRecord>();
        if (!Directory.Exists(_historyDir))
            return records;

        foreach (string file in Directory.EnumerateFiles(_historyDir, "*.json"))
        {
            try
            {
                string json = File.ReadAllText(file, Encoding.UTF8);
                var record = JsonSerializer.Deserialize<BatchHistoryRecord>(json, JsonOptions);
                if (record is not null)
                    records.Add(record);
            }
            catch
            {
                // Ignora arquivo corrompido
            }
        }

        return records.OrderByDescending(r => r.ExecutedAt).ToList();
    }

    public BatchHistoryRecord? GetLatestUndoable() =>
        LoadAll().FirstOrDefault(r => !r.IsUndone && r.Operations.Count > 0);

    public void MarkAsUndone(string recordId)
    {
        if (!Directory.Exists(_historyDir))
            return;

        foreach (string file in Directory.EnumerateFiles(_historyDir, $"*{recordId}.json"))
        {
            try
            {
                string json = File.ReadAllText(file, Encoding.UTF8);
                var record = JsonSerializer.Deserialize<BatchHistoryRecord>(json, JsonOptions);
                if (record is not null && record.Id == recordId)
                {
                    record.IsUndone = true;
                    record.UndoneAt = DateTime.Now;
                    File.WriteAllText(file, JsonSerializer.Serialize(record, JsonOptions), Encoding.UTF8);
                    break;
                }
            }
            catch
            {
                // Ignora erro de escrita
            }
        }
    }

    public void DeleteRecord(string recordId)
    {
        if (!Directory.Exists(_historyDir))
            return;

        foreach (string file in Directory.EnumerateFiles(_historyDir, $"*{recordId}.json"))
        {
            try { File.Delete(file); } catch { }
        }
    }

    public void ClearAll()
    {
        if (!Directory.Exists(_historyDir))
            return;

        foreach (string file in Directory.EnumerateFiles(_historyDir, "*.json"))
        {
            try { File.Delete(file); } catch { }
        }
    }
}
