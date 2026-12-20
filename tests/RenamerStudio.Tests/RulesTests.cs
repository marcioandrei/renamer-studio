// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using RenamerStudio.Core.Engine;
using RenamerStudio.Core.Models;
using RenamerStudio.Core.Rules;

namespace RenamerStudio.Tests;

public sealed class RulesTests
{
    private static FileEntry MakeEntry(string name, DateTime? modified = null, DateTime? created = null, DateTime? exif = null, bool isDir = false) =>
        new()
        {
            FullPath = Path.Combine(@"C:\Teste", name),
            DirectoryPath = @"C:\Teste",
            OriginalName = name,
            IsDirectory = isDir,
            LastWriteTime = modified ?? new DateTime(2026, 3, 15, 14, 30, 0),
            CreationTime = created ?? new DateTime(2026, 1, 10, 9, 0, 0),
            ExifDateTaken = exif,
            IsIncluded = true
        };

    [Theory]
    [InlineData("REL_2023_Janeiro.pdf", 5, 8, "2024", false, "REL_2024_Janeiro.pdf")]
    [InlineData("ABCDEF.txt", 2, 3, "", false, "ADEF.txt")]
    [InlineData("ABCDEFGH.pdf", 5, 6, "XX", false, "ABCDXXGH.pdf")]
    [InlineData("AB.txt", 5, 8, "XX", false, "AB.txt")]
    [InlineData("Contrato_2023.pdf", 1, 5, "", true, "Contrato.pdf")]
    [InlineData("Ata_Assembleia_2023.pdf", 1, 5, "", true, "Ata_Assembleia.pdf")]
    public void PositionRule_WorksFromStartAndFromEnd(
        string original, int start, int end, string replaceWith, bool fromEnd, string expected)
    {
        var rule = new PositionRule
        {
            StartPosition = start,
            EndPosition = end,
            ReplaceWith = replaceWith,
            CountFromEnd = fromEnd
        };

        var (proposed, _) = RenamePipeline.ApplyToEntry(MakeEntry(original), [rule], protectExtension: true, 0, DateTime.Now);
        Assert.Equal(expected, proposed);
    }

    [Theory]
    [InlineData("CAS_Projeto_01.dwg", "CAS", "KAZ", false, false, "KAZ_Projeto_01.dwg")]
    [InlineData("cas_CAS_01.jpg", "CAS", "KAZ", false, false, "KAZ_KAZ_01.jpg")]
    [InlineData("cas_CAS_01.jpg", "CAS", "KAZ", true, false, "cas_KAZ_01.jpg")]
    [InlineData("Foto - Cópia.jpg", " - Cópia", "", false, false, "Foto.jpg")]
    [InlineData("IMG_20260315_001.jpg", @"_(\d{4})(\d{2})(\d{2})_", "_$1-$2-$3_", false, true, "IMG_2026-03-15_001.jpg")]
    public void ReplaceRule_PlainAndRegex(
        string original, string search, string replace, bool caseSensitive, bool regex, string expected)
    {
        var rule = new ReplaceRule
        {
            SearchText = search,
            ReplaceWith = replace,
            CaseSensitive = caseSensitive,
            UseRegex = regex
        };

        var (proposed, _) = RenamePipeline.ApplyToEntry(MakeEntry(original), [rule], protectExtension: true, 0, DateTime.Now);
        Assert.Equal(expected, proposed);
    }

    [Fact]
    public void ReplaceRule_DetectsInvalidRegex()
    {
        var rule = new ReplaceRule { SearchText = "[unclosed", UseRegex = true };
        Assert.NotNull(rule.ValidateConfiguration());
    }

    [Theory]
    [InlineData("Praia.jpg", "Viagem2026_", InsertPositionMode.Start, 0, false, "Viagem2026_Praia.jpg")]
    [InlineData("Contrato.pdf", "_assinado", InsertPositionMode.End, 0, false, "Contrato_assinado.pdf")]
    [InlineData("foto.jpg", "-", InsertPositionMode.AtPosition, 2, false, "fo-to.jpg")]
    [InlineData("Relatorio2024.pdf", "_", InsertPositionMode.AtPosition, 4, true, "Relatorio_2024.pdf")]
    public void InsertRule_AllPositions(
        string original, string text, InsertPositionMode mode, int pos, bool fromEnd, string expected)
    {
        var rule = new InsertRule
        {
            TextToInsert = text,
            PositionMode = mode,
            Position = pos,
            CountFromEnd = fromEnd
        };

        var (proposed, _) = RenamePipeline.ApplyToEntry(MakeEntry(original), [rule], protectExtension: true, 0, DateTime.Now);
        Assert.Equal(expected, proposed);
    }

    [Theory]
    [InlineData("Meu Documento Final.docx", SpaceAction.RemoveAll, "_", 1, false, "MeuDocumentoFinal.docx")]
    [InlineData("Ata da Reunião.pdf", SpaceAction.ReplaceWith, "_", 1, false, "Ata_da_Reunião.pdf")]
    [InlineData("ABCDEF.txt", SpaceAction.InsertAt, "_", 3, false, "ABC DEF.txt")]
    [InlineData("ABC DEF.txt", SpaceAction.RemoveAt, "_", 4, false, "ABCDEF.txt")]
    [InlineData("ABC DEF.txt", SpaceAction.RemoveAt, "_", 2, false, "ABC DEF.txt")]
    [InlineData("Ata 2024.pdf", SpaceAction.RemoveAt, "_", 5, true, "Ata2024.pdf")]
    public void SpaceRule_AllActions(
        string original, SpaceAction action, string rep, int pos, bool fromEnd, string expected)
    {
        var rule = new SpaceRule
        {
            Action = action,
            Replacement = rep,
            Position = pos,
            CountFromEnd = fromEnd
        };

        var (proposed, _) = RenamePipeline.ApplyToEntry(MakeEntry(original), [rule], protectExtension: true, 0, DateTime.Now);
        Assert.Equal(expected, proposed);
    }

    [Fact]
    public void NumberingRule_SkipsExcludedItemsAndRespectsOrder()
    {
        var entries = new[]
        {
            MakeEntry("Introducao.mp4"),
            new FileEntry
            {
                FullPath = @"C:\Teste\Ignorar.mp4",
                DirectoryPath = @"C:\Teste",
                OriginalName = "Ignorar.mp4",
                IsIncluded = false
            },
            MakeEntry("Conceitos.mp4")
        };

        var rule = new NumberingRule
        {
            StartNumber = 1,
            Step = 1,
            Digits = 2,
            Prefix = "Aula_",
            Suffix = " - ",
            PositionMode = InsertPositionMode.Start
        };

        var preview = RenamePipeline.BuildPreview(entries, [rule], protectExtension: true);
        Assert.Equal("Aula_01 - Introducao.mp4", preview[0].ProposedName);
        Assert.Equal("Ignorar.mp4", preview[1].ProposedName);
        Assert.Equal("Aula_02 - Conceitos.mp4", preview[2].ProposedName);
    }

    [Fact]
    public void NumberingRule_ResetsPerFolderWhenEnabledAndContinuesWhenDisabled()
    {
        var entries = new[]
        {
            new FileEntry { FullPath = @"C:\Livros\Boone\a.pdf", DirectoryPath = @"C:\Livros\Boone", OriginalName = "a.pdf", IsIncluded = true },
            new FileEntry { FullPath = @"C:\Livros\Boone\ignorar.pdf", DirectoryPath = @"C:\Livros\Boone", OriginalName = "ignorar.pdf", IsIncluded = false },
            new FileEntry { FullPath = @"C:\Livros\Boone\b.pdf", DirectoryPath = @"C:\Livros\Boone", OriginalName = "b.pdf", IsIncluded = true },
            new FileEntry { FullPath = @"C:\Livros\Irizarry\c.pdf", DirectoryPath = @"C:\Livros\Irizarry", OriginalName = "c.pdf", IsIncluded = true },
            new FileEntry { FullPath = @"C:\Livros\Irizarry\d.pdf", DirectoryPath = @"C:\Livros\Irizarry", OriginalName = "d.pdf", IsIncluded = true }
        };

        // Padrão: ResetPerFolder = true (reinicia em cada pasta a partir de StartNumber = 0)
        var resetRule = new NumberingRule
        {
            StartNumber = 0,
            Step = 1,
            Digits = 2,
            Prefix = "_cap",
            Suffix = "",
            PositionMode = InsertPositionMode.End,
            ResetPerFolder = true
        };

        var perFolder = RenamePipeline.BuildPreview(entries, [resetRule], protectExtension: true);
        Assert.Equal("a_cap00.pdf", perFolder[0].ProposedName);
        Assert.Equal("ignorar.pdf", perFolder[1].ProposedName);
        Assert.Equal("b_cap01.pdf", perFolder[2].ProposedName);
        Assert.Equal("c_cap00.pdf", perFolder[3].ProposedName);
        Assert.Equal("d_cap01.pdf", perFolder[4].ProposedName);

        // Quando desmarcado: contagem contínua global entre pastas
        var globalRule = (NumberingRule)resetRule.Clone();
        globalRule.ResetPerFolder = false;

        var global = RenamePipeline.BuildPreview(entries, [globalRule], protectExtension: true);
        Assert.Equal("a_cap00.pdf", global[0].ProposedName);
        Assert.Equal("b_cap01.pdf", global[2].ProposedName);
        Assert.Equal("c_cap02.pdf", global[3].ProposedName);
        Assert.Equal("d_cap03.pdf", global[4].ProposedName);
    }

    [Theory]
    [InlineData("ata da reunião de março.pdf", CaseMode.Upper, "ATA DA REUNIÃO DE MARÇO.pdf")]
    [InlineData("ATA DA REUNIÃO.pdf", CaseMode.Lower, "ata da reunião.pdf")]
    [InlineData("ata da reunião de março.pdf", CaseMode.Sentence, "Ata da reunião de março.pdf")]
    [InlineData("ata da reunião de março e abril.pdf", CaseMode.TitlePortuguese, "Ata da Reunião de Março e Abril.pdf")]
    [InlineData("de volta para o futuro.pdf", CaseMode.TitlePortuguese, "De Volta para o Futuro.pdf")]
    [InlineData("ata da reunião.pdf", CaseMode.TitleAllWords, "Ata Da Reunião.pdf")]
    public void CaseRule_AllModes(string original, CaseMode mode, string expected)
    {
        var rule = new CaseRule { Mode = mode };
        var (proposed, _) = RenamePipeline.ApplyToEntry(MakeEntry(original), [rule], protectExtension: true, 0, DateTime.Now);
        Assert.Equal(expected, proposed);
    }

    [Fact]
    public void CleanupRule_RemovesAccentsCopiesAndDuplicates()
    {
        var rule = new CleanupRule
        {
            RemoveAccents = true,
            CollapseRepeatedSpaces = true,
            CollapseRepeatedSeparators = true,
            TrimSpaces = true,
            RemoveCopySuffixes = true
        };

        var (proposed, _) = RenamePipeline.ApplyToEntry(
            MakeEntry("  Relatório__final   de  Ação - Cópia (2).pdf"),
            [rule],
            protectExtension: true,
            0,
            DateTime.Now);

        Assert.Equal("Relatorio_final de Acao.pdf", proposed);
    }

    [Fact]
    public void DateMetadataRule_UsesExifAndFallback()
    {
        var exifDate = new DateTime(2025, 7, 20, 18, 45, 0);
        var modDate = new DateTime(2026, 3, 15, 10, 0, 0);

        var ruleWithFallback = new DateMetadataRule
        {
            Source = DateSource.ExifDateTaken,
            ExifFallback = ExifFallbackMode.UseModifiedDate,
            DateFormat = "yyyy-MM-dd",
            Suffix = "_"
        };

        var withExif = MakeEntry("Foto1.jpg", modified: modDate, exif: exifDate);
        var withoutExif = MakeEntry("Foto2.jpg", modified: modDate, exif: null);

        Assert.Equal("2025-07-20_Foto1.jpg", RenamePipeline.ApplyToEntry(withExif, [ruleWithFallback], true, 0, DateTime.Now).ProposedName);
        Assert.Equal("2026-03-15_Foto2.jpg", RenamePipeline.ApplyToEntry(withoutExif, [ruleWithFallback], true, 0, DateTime.Now).ProposedName);

        var ruleSkip = new DateMetadataRule
        {
            Source = DateSource.ExifDateTaken,
            ExifFallback = ExifFallbackMode.SkipFile,
            DateFormat = "yyyy-MM-dd",
            Suffix = "_"
        };

        Assert.Equal("Foto2.jpg", RenamePipeline.ApplyToEntry(withoutExif, [ruleSkip], true, 0, DateTime.Now).ProposedName);
    }

    [Fact]
    public void ExtensionRule_WorksEvenWhenExtensionIsProtected()
    {
        var toLower = new ExtensionRule { Action = ExtensionAction.ToLower };
        Assert.Equal("Foto.jpg", RenamePipeline.ApplyToEntry(MakeEntry("Foto.JPG"), [toLower], protectExtension: true, 0, DateTime.Now).ProposedName);

        var replaceJpeg = new ExtensionRule
        {
            Action = ExtensionAction.ReplaceExtension,
            FromExtension = ".jpeg",
            ToExtension = ".jpg"
        };
        Assert.Equal("Foto.jpg", RenamePipeline.ApplyToEntry(MakeEntry("Foto.JPEG"), [replaceJpeg], protectExtension: true, 0, DateTime.Now).ProposedName);
        Assert.Equal("Doc.pdf", RenamePipeline.ApplyToEntry(MakeEntry("Doc.pdf"), [replaceJpeg], protectExtension: true, 0, DateTime.Now).ProposedName);
    }
}
