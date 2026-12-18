// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Text.RegularExpressions;

namespace RenamerStudio.Core.Rules;

public sealed class ReplaceRule : RenameRule
{
    public string SearchText { get; set; } = string.Empty;
    public string ReplaceWith { get; set; } = string.Empty;
    public bool CaseSensitive { get; set; }
    public bool UseRegex { get; set; }

    public override string RuleTypeKey => "replace";

    public override string Description
    {
        get
        {
            var flags = new List<string>();
            if (UseRegex) flags.Add("Regex");
            if (CaseSensitive) flags.Add("A≠a");
            string flagText = flags.Count > 0 ? $" [{string.Join(", ", flags)}]" : string.Empty;

            return string.IsNullOrEmpty(ReplaceWith)
                ? $"Remover texto \"{SearchText}\"{flagText}"
                : $"Trocar \"{SearchText}\" por \"{ReplaceWith}\"{flagText}";
        }
    }

    public override string? ValidateConfiguration()
    {
        if (string.IsNullOrEmpty(SearchText))
            return "Informe o texto a procurar.";

        if (UseRegex)
        {
            try
            {
                var options = CaseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
                _ = new Regex(SearchText, options, TimeSpan.FromMilliseconds(200));
            }
            catch (ArgumentException ex)
            {
                return $"Expressão regular inválida: {ex.Message}";
            }
        }

        return null;
    }

    public override string Apply(string target, RuleContext context)
    {
        if (string.IsNullOrEmpty(SearchText) || string.IsNullOrEmpty(target))
            return target;

        if (UseRegex)
        {
            try
            {
                var options = CaseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
                return Regex.Replace(target, SearchText, ReplaceWith ?? string.Empty, options, TimeSpan.FromMilliseconds(200));
            }
            catch (Exception)
            {
                return target;
            }
        }

        var comparison = CaseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        return target.Replace(SearchText, ReplaceWith ?? string.Empty, comparison);
    }

    public override RenameRule Clone() => new ReplaceRule
    {
        Id = Id,
        IsEnabled = IsEnabled,
        SearchText = SearchText,
        ReplaceWith = ReplaceWith,
        CaseSensitive = CaseSensitive,
        UseRegex = UseRegex
    };
}
