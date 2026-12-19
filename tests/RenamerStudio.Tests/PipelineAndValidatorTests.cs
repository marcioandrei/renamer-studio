// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using RenamerStudio.Core.Engine;
using RenamerStudio.Core.Models;
using RenamerStudio.Core.Rules;

namespace RenamerStudio.Tests;

public sealed class PipelineAndValidatorTests
{
    private static FileEntry Entry(string name, string dir = @"C:\Pasta") => new()
    {
        FullPath = Path.Combine(dir, name),
        DirectoryPath = dir,
        OriginalName = name,
        IsIncluded = true
    };

    [Fact]
    public void CombinedRules_MatchesManualExampleAndSupportsDisabledRules()
    {
        var rules = new List<RenameRule>
        {
            new ReplaceRule { SearchText = "cas aula", ReplaceWith = "KAZ" },
            new SpaceRule { Action = SpaceAction.ReplaceWith, Replacement = "_" },
            new NumberingRule
            {
                StartNumber = 1,
                Step = 1,
                Digits = 2,
                Prefix = "Aula",
                Suffix = "_",
                PositionMode = InsertPositionMode.AtPosition,
                Position = 4
            }
        };

        var entry = Entry("cas aula introducao.mp4");
        var (full, ruler) = RenamePipeline.ApplyToEntry(entry, rules, protectExtension: true, sequenceIndex: 2, DateTime.Now);
        Assert.Equal("KAZ_Aula03_introducao.mp4", full);
        Assert.Equal("KAZ_Aula03_introducao", ruler);

        // Desativando a regra 2 (espaços)
        rules[1].IsEnabled = false;
        var (withDisabled, _) = RenamePipeline.ApplyToEntry(entry, rules, protectExtension: true, sequenceIndex: 2, DateTime.Now);
        Assert.Equal("KAZ Aula03_introducao.mp4", withDisabled);
    }

    [Fact]
    public void Validator_DetectsInternalDuplicateCollision()
    {
        var entries = new[] { Entry("Foto 1.jpg"), Entry("Foto1.jpg") };
        var rules = new RenameRule[] { new SpaceRule { Action = SpaceAction.RemoveAll } };

        var preview = RenamePipeline.BuildPreview(entries, rules, protectExtension: true);
        Assert.Equal(PreviewStatus.Error, preview[0].Status);
        Assert.Contains("repetido", preview[0].ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validator_DetectsExternalHiddenCollisionOutsideFilter()
    {
        var entries = new[] { Entry("Foto 1.jpg") };
        var rules = new RenameRule[] { new SpaceRule { Action = SpaceAction.RemoveAll } };
        var existing = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
        {
            [@"C:\Pasta"] = new(StringComparer.OrdinalIgnoreCase) { "Foto 1.jpg", "Foto1.jpg" }
        };

        var preview = RenamePipeline.BuildPreview(entries, rules, protectExtension: true, existing);
        Assert.Equal(PreviewStatus.Error, preview[0].Status);
        Assert.Contains("fora do filtro", preview[0].ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("CON", "reservado")]
    [InlineData("aux", "reservado")]
    [InlineData("COM1", "reservado")]
    [InlineData("nome:invalido", "proibido")]
    [InlineData("termina_com_ponto.", "ponto")]
    [InlineData("termina_com_espaco ", "espaço")]
    public void Validator_CatchesWindowsInvalidAndReservedNames(string targetBaseName, string expectedKeyword)
    {
        var entries = new[] { Entry("arquivo.txt") };
        var rules = new RenameRule[]
        {
            new PositionRule { StartPosition = 1, EndPosition = 100, ReplaceWith = targetBaseName }
        };

        var preview = RenamePipeline.BuildPreview(entries, rules, protectExtension: false);
        Assert.Equal(PreviewStatus.Error, preview[0].Status);
        Assert.Contains(expectedKeyword, preview[0].ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validator_DetectsPathExceedingMaxLength()
    {
        string longDir = @"C:\" + new string('a', 230);
        var entries = new[] { Entry("curto.txt", longDir) };
        var rules = new RenameRule[] { new InsertRule { TextToInsert = new string('x', 40), PositionMode = InsertPositionMode.Start } };

        var preview = RenamePipeline.BuildPreview(entries, rules, protectExtension: true);
        Assert.Equal(PreviewStatus.Error, preview[0].Status);
        Assert.Contains("260", preview[0].ErrorMessage);
    }

    [Fact]
    public void DiffHighlighter_IdentifiesAddedTokens()
    {
        var segments = DiffHighlighter.Compute("Praia.jpg", "Viagem2026_Praia.jpg");
        Assert.Equal(2, segments.Count);
        Assert.Equal(new DiffSegment("Viagem2026_", DiffKind.Added), segments[0]);
        Assert.Equal(new DiffSegment("Praia.jpg", DiffKind.Unchanged), segments[1]);
    }

    [Fact]
    public void NaturalStringComparer_SortsChaptersNumericallyLikeExplorer()
    {
        var names = new List<string>
        {
            "2024_Irizarry_cap10-174-209.pdf",
            "2024_Irizarry_cap2-031-062.pdf",
            "2024_Irizarry_cap20-325-336.pdf",
            "2024_Irizarry_capa.pdf",
            "2024_Irizarry_cap1-023-030.pdf",
            "2024_Irizarry_cap9-145-173.pdf"
        };

        names.Sort(RenamerStudio.Core.Services.NaturalStringComparer.Instance);

        Assert.Equal(
            [
                "2024_Irizarry_cap1-023-030.pdf",
                "2024_Irizarry_cap2-031-062.pdf",
                "2024_Irizarry_cap9-145-173.pdf",
                "2024_Irizarry_cap10-174-209.pdf",
                "2024_Irizarry_cap20-325-336.pdf",
                "2024_Irizarry_capa.pdf"
            ],
            names);
    }

    [Fact]
    public void ScanExplicitPaths_MultipleFolders_LoadsInnerFilesByDefaultOrFoldersWhenEnabled()
    {
        string tempRoot = Path.Combine(Path.GetTempPath(), "RenamerMultiDrop_" + Guid.NewGuid().ToString("N"));
        try
        {
            string dirA = Path.Combine(tempRoot, "LivroA");
            string dirB = Path.Combine(tempRoot, "LivroB");
            Directory.CreateDirectory(dirA);
            Directory.CreateDirectory(dirB);

            File.WriteAllText(Path.Combine(dirA, "cap2.pdf"), "a2");
            File.WriteAllText(Path.Combine(dirA, "cap10.pdf"), "a10");
            File.WriteAllText(Path.Combine(dirA, "notas.txt"), "txt");
            File.WriteAllText(Path.Combine(dirB, "cap1.pdf"), "b1");

            // Opção A (padrão: Pastas desmarcado) -> varre arquivos internos de cada pasta arrastada
            var scanFiles = RenamerStudio.Core.Services.FolderScannerService.ScanExplicitPaths(
                [dirA, dirB],
                filterPattern: "*.pdf",
                includeSubfolders: false,
                includeDirectories: false,
                readExif: false);

            Assert.Equal(3, scanFiles.Entries.Count);
            Assert.All(scanFiles.Entries, e => Assert.False(e.IsDirectory));
            Assert.Equal("LivroA", scanFiles.Entries[0].RelativeSubfolder);
            Assert.Equal("cap2.pdf", scanFiles.Entries[0].OriginalName);
            Assert.Equal("cap10.pdf", scanFiles.Entries[1].OriginalName);
            Assert.Equal("LivroB", scanFiles.Entries[2].RelativeSubfolder);
            Assert.Equal("cap1.pdf", scanFiles.Entries[2].OriginalName);

            // Quando Pastas está marcado -> lista as próprias pastas para renomeá-las
            var scanDirs = RenamerStudio.Core.Services.FolderScannerService.ScanExplicitPaths(
                [dirA, dirB],
                filterPattern: "*",
                includeSubfolders: false,
                includeDirectories: true,
                readExif: false);

            Assert.Equal(2, scanDirs.Entries.Count);
            Assert.All(scanDirs.Entries, e => Assert.True(e.IsDirectory));
            Assert.Equal(["LivroA", "LivroB"], scanDirs.Entries.Select(e => e.OriginalName).ToArray());
        }
        finally
        {
            try { if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, true); } catch { }
        }
    }
}
