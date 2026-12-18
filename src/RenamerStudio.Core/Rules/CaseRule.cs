// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Globalization;
using System.Text;

namespace RenamerStudio.Core.Rules;

public enum CaseMode
{
    Upper,
    Lower,
    Sentence,
    TitlePortuguese,
    TitleAllWords
}

public sealed class CaseRule : RenameRule
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    private static readonly HashSet<string> PortugueseLowercaseWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "o", "as", "os", "ao", "aos", "à", "às",
        "de", "da", "do", "das", "dos",
        "e", "em", "na", "no", "nas", "nos",
        "por", "para", "com", "sem", "sob", "sobre",
        "ou", "um", "uma", "uns", "umas", "pelo", "pela", "pelos", "pelas"
    };

    public CaseMode Mode { get; set; } = CaseMode.TitlePortuguese;

    public override string RuleTypeKey => "case";

    public override string Description => Mode switch
    {
        CaseMode.Upper => "Converter para MAIÚSCULAS",
        CaseMode.Lower => "Converter para minúsculas",
        CaseMode.Sentence => "Primeira letra maiúscula (estilo frase)",
        CaseMode.TitlePortuguese => "Título Inteligente (PT-BR)",
        CaseMode.TitleAllWords => "Capitalizar Todas As Palavras",
        _ => "Alterar maiúsculas/minúsculas"
    };

    public override string Apply(string target, RuleContext context)
    {
        if (string.IsNullOrEmpty(target))
            return target;

        return Mode switch
        {
            CaseMode.Upper => target.ToUpper(PtBr),
            CaseMode.Lower => target.ToLower(PtBr),
            CaseMode.Sentence => ApplySentenceCase(target),
            CaseMode.TitlePortuguese => ApplyTitleCase(target, respectPortuguesePrepositions: true),
            CaseMode.TitleAllWords => ApplyTitleCase(target, respectPortuguesePrepositions: false),
            _ => target
        };
    }

    private static string ApplySentenceCase(string text)
    {
        string lower = text.ToLower(PtBr);
        var sb = new StringBuilder(lower.Length);
        bool capitalized = false;

        foreach (char c in lower)
        {
            if (!capitalized && char.IsLetter(c))
            {
                sb.Append(char.ToUpper(c, PtBr));
                capitalized = true;
            }
            else
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }

    private static string ApplyTitleCase(string text, bool respectPortuguesePrepositions)
    {
        var sb = new StringBuilder(text.Length);
        int i = 0;
        int wordIndex = 0;

        while (i < text.Length)
        {
            if (char.IsLetter(text[i]))
            {
                int start = i;
                while (i < text.Length && char.IsLetter(text[i]))
                    i++;

                string word = text[start..i];
                string lower = word.ToLower(PtBr);

                if (respectPortuguesePrepositions && wordIndex > 0 && PortugueseLowercaseWords.Contains(lower))
                {
                    sb.Append(lower);
                }
                else
                {
                    sb.Append(char.ToUpper(lower[0], PtBr));
                    if (lower.Length > 1)
                        sb.Append(lower.AsSpan(1));
                }

                wordIndex++;
            }
            else
            {
                sb.Append(text[i]);
                i++;
            }
        }

        return sb.ToString();
    }

    public override RenameRule Clone() => new CaseRule
    {
        Id = Id,
        IsEnabled = IsEnabled,
        Mode = Mode
    };
}
