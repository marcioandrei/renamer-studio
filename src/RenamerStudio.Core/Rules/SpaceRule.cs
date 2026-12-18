// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

namespace RenamerStudio.Core.Rules;

public enum SpaceAction
{
    RemoveAll,
    ReplaceWith,
    InsertAt,
    RemoveAt
}

public sealed class SpaceRule : RenameRule
{
    public SpaceAction Action { get; set; } = SpaceAction.RemoveAll;
    public string Replacement { get; set; } = "_";
    public int Position { get; set; } = 1;
    public bool CountFromEnd { get; set; }

    public override string RuleTypeKey => "space";

    public override string Description => Action switch
    {
        SpaceAction.RemoveAll => "Remover todos os espaços",
        SpaceAction.ReplaceWith => $"Substituir espaços por \"{Replacement}\"",
        SpaceAction.InsertAt when CountFromEnd => Position == 0
            ? "Inserir espaço no fim"
            : $"Inserir espaço antes dos últimos {Position} caracteres",
        SpaceAction.InsertAt => Position == 0
            ? "Inserir espaço no início"
            : $"Inserir espaço após o {Position}º caractere",
        SpaceAction.RemoveAt when CountFromEnd =>
            $"Remover espaço da {Position}ª posição (contando do fim)",
        SpaceAction.RemoveAt =>
            $"Remover espaço da {Position}ª posição",
        _ => "Regra de espaços"
    };

    public override string? ValidateConfiguration()
    {
        if (Action == SpaceAction.ReplaceWith && string.IsNullOrEmpty(Replacement))
            return "Para apagar todos os espaços, use a opção \"Remover todos os espaços\".";

        if (Action == SpaceAction.RemoveAt && Position < 1)
            return "A posição para remover espaço deve ser maior ou igual a 1.";

        return null;
    }

    public override string Apply(string target, RuleContext context)
    {
        if (string.IsNullOrEmpty(target) && Action != SpaceAction.InsertAt)
            return target;

        switch (Action)
        {
            case SpaceAction.RemoveAll:
                return target.Replace(" ", string.Empty, StringComparison.Ordinal);

            case SpaceAction.ReplaceWith:
                return target.Replace(" ", Replacement, StringComparison.Ordinal);

            case SpaceAction.InsertAt:
                return InsertAtPosition(target, " ", InsertPositionMode.AtPosition, Math.Max(0, Position), CountFromEnd);

            case SpaceAction.RemoveAt:
                if (Position < 1 || target.Length == 0)
                    return target;

                int idx = CountFromEnd ? target.Length - Position : Position - 1;
                if (idx >= 0 && idx < target.Length && target[idx] == ' ')
                    return target.Remove(idx, 1);

                return target;

            default:
                return target;
        }
    }

    public override RenameRule Clone() => new SpaceRule
    {
        Id = Id,
        IsEnabled = IsEnabled,
        Action = Action,
        Replacement = Replacement,
        Position = Position,
        CountFromEnd = CountFromEnd
    };
}
