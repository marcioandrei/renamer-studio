// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using RenamerStudio.Core.Models;

namespace RenamerStudio.Core.Rules;

public enum ExtensionAction
{
    ToLower,
    ToUpper,
    ReplaceExtension
}

public sealed class ExtensionRule : RenameRule
{
    public ExtensionAction Action { get; set; } = ExtensionAction.ToLower;
    public string FromExtension { get; set; } = string.Empty;
    public string ToExtension { get; set; } = ".jpg";

    public override string RuleTypeKey => "extension";

    public override string Description => Action switch
    {
        ExtensionAction.ToLower => "Extensão para minúsculas (.JPG → .jpg)",
        ExtensionAction.ToUpper => "Extensão para MAIÚSCULAS (.jpg → .JPG)",
        ExtensionAction.ReplaceExtension when string.IsNullOrWhiteSpace(FromExtension) =>
            $"Alterar extensão para \"{NormalizeExt(ToExtension)}\"",
        ExtensionAction.ReplaceExtension =>
            $"Trocar extensão \"{NormalizeExt(FromExtension)}\" por \"{NormalizeExt(ToExtension)}\"",
        _ => "Alterar extensão"
    };

    public override string Apply(string target, RuleContext context) => target;

    public override (string BaseName, string Extension) ApplyToParts(
        string baseName,
        string extension,
        bool protectExtension,
        RuleContext context)
    {
        if (context.Entry.IsDirectory)
            return (baseName, extension);

        string workingBase = baseName;
        string workingExt = extension;

        if (!protectExtension)
        {
            (workingBase, workingExt) = FileEntry.SplitName(baseName + extension, isDirectory: false);
        }

        string updatedExt = Action switch
        {
            ExtensionAction.ToLower => workingExt.ToLowerInvariant(),
            ExtensionAction.ToUpper => workingExt.ToUpperInvariant(),
            ExtensionAction.ReplaceExtension => ReplaceExt(workingExt),
            _ => workingExt
        };

        return protectExtension
            ? (workingBase, updatedExt)
            : (workingBase + updatedExt, string.Empty);
    }

    private string ReplaceExt(string currentExt)
    {
        string from = NormalizeExt(FromExtension);
        string to = NormalizeExt(ToExtension);

        if (string.IsNullOrEmpty(from))
        {
            return string.IsNullOrEmpty(currentExt) ? currentExt : to;
        }

        return string.Equals(currentExt, from, StringComparison.OrdinalIgnoreCase)
            ? to
            : currentExt;
    }

    public static string NormalizeExt(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;

        string trimmed = raw.Trim();
        return trimmed.StartsWith('.') ? trimmed : "." + trimmed;
    }

    public override RenameRule Clone() => new ExtensionRule
    {
        Id = Id,
        IsEnabled = IsEnabled,
        Action = Action,
        FromExtension = FromExtension,
        ToExtension = ToExtension
    };
}
