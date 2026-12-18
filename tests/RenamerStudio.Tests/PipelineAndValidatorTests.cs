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
}
