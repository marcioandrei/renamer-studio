// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

namespace RenamerStudio.Core.Rules;

public sealed class InsertRule : RenameRule
{
    public string TextToInsert { get; set; } = string.Empty;
    public InsertPositionMode PositionMode { get; set; } = InsertPositionMode.Start;
    public int Position { get; set; } = 1;
    public bool CountFromEnd { get; set; }

    public override string RuleTypeKey => "insert";

    public override string Description =>
        $"Inserir \"{TextToInsert}\" {DescribePosition(PositionMode, Position, CountFromEnd)}";

    public override string? ValidateConfiguration() =>
        string.IsNullOrEmpty(TextToInsert) ? "Informe o texto a inserir." : null;

    public override string Apply(string target, RuleContext context) =>
        InsertAtPosition(target, TextToInsert, PositionMode, Position, CountFromEnd);

    public override RenameRule Clone() => new InsertRule
    {
        Id = Id,
        IsEnabled = IsEnabled,
        TextToInsert = TextToInsert,
        PositionMode = PositionMode,
        Position = Position,
        CountFromEnd = CountFromEnd
    };
}
