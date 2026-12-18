// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace RenamerStudio.Core.Rules;

public sealed partial class CleanupRule : RenameRule
{
    public bool RemoveAccents { get; set; } = true;
    public bool CollapseRepeatedSpaces { get; set; }
    public bool CollapseRepeatedSeparators { get; set; }
    public bool TrimSpaces { get; set; }
    public bool RemoveCopySuffixes { get; set; }

    public override string RuleTypeKey => "cleanup";

    public override string Description
    {
        get
        {
            var items = new List<string>();
            if (RemoveAccents) items.Add("remover acentos");
            if (CollapseRepeatedSpaces) items.Add("espaços duplos");
            if (CollapseRepeatedSeparators) items.Add("separadores repetidos");
            if (TrimSpaces) items.Add("espaços nas pontas");
            if (RemoveCopySuffixes) items.Add("sufixos de cópia");
            return items.Count == 0
                ? "Limpeza (nenhuma opção)"
                : "Limpeza: " + string.Join(", ", items);
        }
    }

    public override string? ValidateConfiguration()
    {
        if (!RemoveAccents && !CollapseRepeatedSpaces && !CollapseRepeatedSeparators && !TrimSpaces && !RemoveCopySuffixes)
            return "Marque pelo menos uma opção de limpeza.";
        return null;
    }

    public override string Apply(string target, RuleContext context)
    {
        if (string.IsNullOrEmpty(target))
            return target;

        string result = target;

        if (RemoveCopySuffixes)
        {
            // Remove padrões como " - Cópia", " - Cópia (2)", " - Copy", " (1)", " (2)" repetidamente no fim
            string prev;
            do
            {
                prev = result;
                result = CopySuffixRegex().Replace(result, string.Empty);
            } while (!string.Equals(prev, result, StringComparison.Ordinal));
        }

        if (RemoveAccents)
        {
            result = StripDiacritics(result);
        }

        if (CollapseRepeatedSpaces)
        {
            result = MultiSpaceRegex().Replace(result, " ");
        }

        if (CollapseRepeatedSeparators)
        {
            result = MultiUnderscoreRegex().Replace(result, "_");
            result = MultiDashRegex().Replace(result, "-");
        }

        if (TrimSpaces)
        {
            result = result.Trim();
        }

        return result;
    }

    private static string StripDiacritics(string text)
    {
        string normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (char c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    [GeneratedRegex(@"(\s*-\s*C[oó]pia(\s*\(\d+\))?|\s*-\s*Copy(\s*\(\d+\))?|\s+\(\d+\))$", RegexOptions.IgnoreCase)]
    private static partial Regex CopySuffixRegex();

    [GeneratedRegex(@" {2,}")]
    private static partial Regex MultiSpaceRegex();

    [GeneratedRegex(@"_{2,}")]
    private static partial Regex MultiUnderscoreRegex();

    [GeneratedRegex(@"-{2,}")]
    private static partial Regex MultiDashRegex();

    public override RenameRule Clone() => new CleanupRule
    {
        Id = Id,
        IsEnabled = IsEnabled,
        RemoveAccents = RemoveAccents,
        CollapseRepeatedSpaces = CollapseRepeatedSpaces,
        CollapseRepeatedSeparators = CollapseRepeatedSeparators,
        TrimSpaces = TrimSpaces,
        RemoveCopySuffixes = RemoveCopySuffixes
    };
}
