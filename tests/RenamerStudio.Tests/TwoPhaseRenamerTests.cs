// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using RenamerStudio.Core.Engine;
using RenamerStudio.Core.Models;
using RenamerStudio.Core.Rules;
using RenamerStudio.Core.Services;

namespace RenamerStudio.Tests;

public sealed class TwoPhaseRenamerTests : IDisposable
{
    private readonly string _tempDir;

    public TwoPhaseRenamerTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "RenamerStudioTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }
        catch { }
    }

    [Fact]
    public void Execute_SupportsCyclicSwapAndUndo()
    {
        string pathA = Path.Combine(_tempDir, "A.txt");
        string pathB = Path.Combine(_tempDir, "B.txt");
        File.WriteAllText(pathA, "conteudo-A");
        File.WriteAllText(pathB, "conteudo-B");

        var scan = FolderScannerService.ScanFolder(_tempDir, "*", false, false, readExif: false);
        var items = new List<PreviewItem>
        {
            new() { Entry = scan.Entries[0], ProposedName = "B.txt", Status = PreviewStatus.WillRename },
            new() { Entry = scan.Entries[1], ProposedName = "A.txt", Status = PreviewStatus.WillRename }
        };

        var result = TwoPhaseRenamer.Execute(items, _tempDir);
        Assert.True(result.Success);
        Assert.Equal(2, result.RenamedCount);
        Assert.NotNull(result.HistoryRecord);
        Assert.Equal("conteudo-A", File.ReadAllText(pathB));
        Assert.Equal("conteudo-B", File.ReadAllText(pathA));

        // Desfazer devolve os conteúdos originais
        var undoResult = TwoPhaseRenamer.Undo(result.HistoryRecord!);
        Assert.True(undoResult.Success);
        Assert.Equal("conteudo-A", File.ReadAllText(pathA));
        Assert.Equal("conteudo-B", File.ReadAllText(pathB));
    }

    [Fact]
    public void Execute_SupportsCaseOnlyRenameOnWindows()
    {
        string original = Path.Combine(_tempDir, "relatorio.txt");
        File.WriteAllText(original, "dados");

        var scan = FolderScannerService.ScanFolder(_tempDir, "*", false, false, readExif: false);
        var preview = RenamePipeline.BuildPreview(scan.Entries, [new CaseRule { Mode = CaseMode.Upper }], protectExtension: true);

        var result = TwoPhaseRenamer.Execute(preview, _tempDir);
        Assert.True(result.Success);

        string actualName = Path.GetFileName(Directory.GetFiles(_tempDir)[0]);
        Assert.Equal("RELATORIO.txt", actualName);
    }

    [Fact]
    public void Execute_RollsBackAutomaticallyWhenOneFileIsLocked()
    {
        string f1 = Path.Combine(_tempDir, "doc1.txt");
        string f2 = Path.Combine(_tempDir, "doc2.txt");
        File.WriteAllText(f1, "um");
        File.WriteAllText(f2, "dois");

        var scan = FolderScannerService.ScanFolder(_tempDir, "*", false, false, readExif: false);
        var preview = RenamePipeline.BuildPreview(
            scan.Entries,
            [new InsertRule { TextToInsert = "NOVO_", PositionMode = InsertPositionMode.Start }],
            protectExtension: true);

        // Mantém doc2.txt aberto com bloqueio exclusivo para provocar erro no meio do lote
        using (new FileStream(f2, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            var result = TwoPhaseRenamer.Execute(preview, _tempDir);
            Assert.False(result.Success);
            Assert.True(result.RollbackAttempted);
            Assert.True(result.RollbackSucceeded);
        }

        // doc1.txt precisa ter voltado intacto ao nome original
        Assert.True(File.Exists(f1));
        Assert.True(File.Exists(f2));
        Assert.False(File.Exists(Path.Combine(_tempDir, "NOVO_doc1.txt")));
    }

    [Fact]
    public void Execute_RenamesFilesAndParentFoldersSafelyAndUndoes()
    {
        string subDir = Path.Combine(_tempDir, "pasta antiga");
        Directory.CreateDirectory(subDir);
        string innerFile = Path.Combine(subDir, "meu arquivo.txt");
        File.WriteAllText(innerFile, "ok");

        var scan = FolderScannerService.ScanFolder(_tempDir, "*", includeSubfolders: true, includeDirectories: true, readExif: false);
        var preview = RenamePipeline.BuildPreview(
            scan.Entries,
            [new SpaceRule { Action = SpaceAction.ReplaceWith, Replacement = "_" }],
            protectExtension: true,
            scan.AllExistingNamesByDirectory);

        var result = TwoPhaseRenamer.Execute(preview, _tempDir);
        Assert.True(result.Success);
        Assert.Equal(2, result.RenamedCount);

        string renamedFile = Path.Combine(_tempDir, "pasta_antiga", "meu_arquivo.txt");
        Assert.True(File.Exists(renamedFile));

        var undo = TwoPhaseRenamer.Undo(result.HistoryRecord!);
        Assert.True(undo.Success);
        Assert.True(File.Exists(innerFile));
    }
}
