// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Text.Json.Serialization;
using RenamerStudio.Core.Models;

namespace RenamerStudio.Core.Rules;

public enum InsertPositionMode
{
    Start,
    End,
    AtPosition
}

public sealed record RuleContext(
    FileEntry Entry,
    int SequenceIndex,
    DateTime ReferenceNow,
    int FolderSequenceIndex = 0);

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(PositionRule), "position")]
[JsonDerivedType(typeof(ReplaceRule), "replace")]
[JsonDerivedType(typeof(InsertRule), "insert")]
[JsonDerivedType(typeof(SpaceRule), "space")]
[JsonDerivedType(typeof(NumberingRule), "numbering")]
[JsonDerivedType(typeof(CaseRule), "case")]
[JsonDerivedType(typeof(CleanupRule), "cleanup")]
[JsonDerivedType(typeof(DateMetadataRule), "date")]
[JsonDerivedType(typeof(ExtensionRule), "extension")]
public abstract class RenameRule
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public bool IsEnabled { get; set; } = true;

    [JsonIgnore]
    public abstract string RuleTypeKey { get; }

    [JsonIgnore]
    public abstract string Description { get; }

    public abstract string Apply(string target, RuleContext context);

    public virtual (string BaseName, string Extension) ApplyToParts(
        string baseName,
        string extension,
        bool protectExtension,
        RuleContext context)
    {
        if (protectExtension)
        {
            return (Apply(baseName, context), extension);
        }

        string combined = baseName + extension;
        string updated = Apply(combined, context);
        return (updated, string.Empty);
    }

    public virtual string? ValidateConfiguration() => null;

    public abstract RenameRule Clone();

    protected static string InsertAtPosition(
        string target,
        string text,
        InsertPositionMode mode,
        int position,
        bool countFromEnd)
    {
        if (string.IsNullOrEmpty(text))
            return target;

        return mode switch
        {
            InsertPositionMode.Start => text + target,
            InsertPositionMode.End => target + text,
            InsertPositionMode.AtPosition => countFromEnd
                ? target.Insert(Math.Clamp(target.Length - position, 0, target.Length), text)
                : target.Insert(Math.Clamp(position, 0, target.Length), text),
            _ => target
        };
    }

    protected static string DescribePosition(InsertPositionMode mode, int position, bool countFromEnd)
    {
        return mode switch
        {
            InsertPositionMode.Start => "no início",
            InsertPositionMode.End => "no fim",
            InsertPositionMode.AtPosition when countFromEnd =>
                position == 0 ? "no fim" : $"antes dos últimos {position} caracteres",
            InsertPositionMode.AtPosition =>
                position == 0 ? "no início" : $"após o {position}º caractere",
            _ => string.Empty
        };
    }
}
