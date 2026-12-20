// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

namespace RenamerStudio.Core.Rules;

public sealed class NumberingRule : RenameRule
{
    public int StartNumber { get; set; } = 1;
    public int Step { get; set; } = 1;
    public int Digits { get; set; } = 2;
    public string Prefix { get; set; } = string.Empty;
    public string Suffix { get; set; } = "_";
    public InsertPositionMode PositionMode { get; set; } = InsertPositionMode.Start;
    public int Position { get; set; } = 1;
    public bool CountFromEnd { get; set; }
    public bool ResetPerFolder { get; set; } = true;

    public override string RuleTypeKey => "numbering";

    public override string Description
    {
        get
        {
            string s1 = FormatToken(0);
            string s2 = FormatToken(1);
            string scope = ResetPerFolder ? " (por pasta)" : string.Empty;
            return $"Numerar \"{s1}\", \"{s2}\", ... {DescribePosition(PositionMode, Position, CountFromEnd)}{scope}";
        }
    }

    public string FormatToken(int sequenceIndex)
    {
        int safeDigits = Math.Clamp(Digits, 1, 10);
        long value = (long)StartNumber + (long)sequenceIndex * Step;
        string numStr = value < 0
            ? "-" + Math.Abs(value).ToString($"D{safeDigits}")
            : value.ToString($"D{safeDigits}");
        return $"{Prefix}{numStr}{Suffix}";
    }

    public string FormatSample(int count = 3)
    {
        var parts = new string[count];
        for (int i = 0; i < count; i++)
            parts[i] = FormatToken(i);
        return string.Join(", ", parts) + "...";
    }

    public override string? ValidateConfiguration()
    {
        if (Step == 0)
            return "O passo não pode ser zero.";
        if (Digits < 1 || Digits > 10)
            return "A quantidade de dígitos deve estar entre 1 e 10.";
        return null;
    }

    public override string Apply(string target, RuleContext context)
    {
        int seqIndex = ResetPerFolder ? context.FolderSequenceIndex : context.SequenceIndex;
        string token = FormatToken(seqIndex);
        return InsertAtPosition(target, token, PositionMode, Position, CountFromEnd);
    }

    public override RenameRule Clone() => new NumberingRule
    {
        Id = Id,
        IsEnabled = IsEnabled,
        StartNumber = StartNumber,
        Step = Step,
        Digits = Digits,
        Prefix = Prefix,
        Suffix = Suffix,
        PositionMode = PositionMode,
        Position = Position,
        CountFromEnd = CountFromEnd,
        ResetPerFolder = ResetPerFolder
    };
}
