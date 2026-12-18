// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Text;
using RenamerStudio.Core.Engine;
using RenamerStudio.Core.Models;
using RenamerStudio.Core.Rules;
using RenamerStudio.Core.Services;

namespace RenamerStudio.Tests;

public sealed class HistoryAndCsvTests : IDisposable
{
    private readonly string _tempDir;

    public HistoryAndCsvTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "RenamerStudioHist_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_tempDir)) Directory.Delete(_tempDir, true); } catch { }
    }

    [Fact]
    public void HistoryService_PersistsAcrossInstancesAndTracksUndoState()
    {
        var svc1 = new HistoryService(_tempDir);
        var rec = new BatchHistoryRecord
        {
            RootFolder = @"C:\Aulas",
            Operations = [new RenameOperationItem(@"C:\Aulas\a.mp4", @"C:\Aulas\Aula_01.mp4", false)]
        };
        svc1.SaveRecord(rec);

        // Simula reabrir o aplicativo com nova instância do serviço
        var svc2 = new HistoryService(_tempDir);
        var latest = svc2.GetLatestUndoable();
        Assert.NotNull(latest);
        Assert.Equal(rec.Id, latest!.Id);

        svc2.MarkAsUndone(rec.Id);
        Assert.Null(svc2.GetLatestUndoable());
        Assert.True(svc2.LoadAll().Single().IsUndone);
    }

    [Fact]
    public void CsvExportService_WritesUtf8BomWithSemicolonColumns()
    {
        var entry = new FileEntry
        {
            FullPath = @"C:\Aulas\Ata da Reunião.pdf",
            DirectoryPath = @"C:\Aulas",
            RelativeSubfolder = "2026",
            OriginalName = "Ata da Reunião.pdf",
            IsIncluded = true
        };
        var preview = RenamePipeline.BuildPreview([entry], [new CleanupRule { RemoveAccents = true }], true);

        string csvPath = Path.Combine(_tempDir, "relatorio.csv");
        CsvExportService.ExportPreview(csvPath, preview);

        byte[] raw = File.ReadAllBytes(csvPath);
        Assert.True(raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF);

        string text = File.ReadAllText(csvPath, Encoding.UTF8);
        Assert.Contains("Incluir;Tipo;Subpasta;Nome original;Novo nome;Status;Observacao", text);
        Assert.Contains("Sim;Arquivo;2026;Ata da Reunião.pdf;Ata da Reuniao.pdf;Renomear;", text);
    }

    [Fact]
    public void SettingsService_SavesAndDeduplicatesRecentFolders()
    {
        var svc = new SettingsService(_tempDir);
        var settings = new AppSettings { Theme = "Dark" };
        SettingsService.RegisterRecentFolder(settings, @"C:\PastaA");
        SettingsService.RegisterRecentFolder(settings, @"C:\PastaB");
        SettingsService.RegisterRecentFolder(settings, @"C:\PastaA");

        svc.Save(settings);
        var loaded = svc.Load();

        Assert.Equal("Dark", loaded.Theme);
        Assert.Equal(2, loaded.RecentFolders.Count);
        Assert.Equal(@"C:\PastaA", loaded.RecentFolders[0]);
    }
}
