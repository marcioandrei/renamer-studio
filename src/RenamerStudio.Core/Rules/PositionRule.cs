// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

namespace RenamerStudio.Core.Rules;

public sealed class PositionRule : RenameRule
{
    public int StartPosition { get; set; } = 1;
    public int EndPosition { get; set; } = 1;
    public string ReplaceWith { get; set; } = string.Empty;
    public bool CountFromEnd { get; set; }

    public override string RuleTypeKey => "position";

    public override string Description
    {
        get
        {
            int a = Math.Min(StartPosition, EndPosition);
            int b = Math.Max(StartPosition, EndPosition);
            string suffix = CountFromEnd ? " (contando do fim)" : string.Empty;

            return string.IsNullOrEmpty(ReplaceWith)
                ? $"Remover do {a}º ao {b}º caractere{suffix}"
                : $"Substituir do {a}º ao {b}º caractere por \"{ReplaceWith}\"{suffix}";
        }
    }

    public override string Apply(string target, RuleContext context)
    {
        if (string.IsNullOrEmpty(target))
            return target;

        int a = Math.Max(1, Math.Min(StartPosition, EndPosition));
        int b = Math.Max(1, Math.Max(StartPosition, EndPosition));

        if (!CountFromEnd)
        {
            int idxStart = a - 1;
            if (idxStart >= target.Length)
                return target;

            int idxEnd = Math.Min(target.Length, b);
            return string.Concat(target.AsSpan(0, idxStart), ReplaceWith, target.AsSpan(idxEnd));
        }
        else
        {
            // Posição 1 = último caractere (target.Length - 1)
            int lastInclusive = target.Length - a;
            if (lastInclusive < 0)
                return target;

            int idxStart = Math.Max(0, target.Length - b);
            int idxEnd = lastInclusive + 1;
            return string.Concat(target.AsSpan(0, idxStart), ReplaceWith, target.AsSpan(idxEnd));
        }
    }

    public override RenameRule Clone() => new PositionRule
    {
        Id = Id,
        IsEnabled = IsEnabled,
        StartPosition = StartPosition,
        EndPosition = EndPosition,
        ReplaceWith = ReplaceWith,
        CountFromEnd = CountFromEnd
    };
}
