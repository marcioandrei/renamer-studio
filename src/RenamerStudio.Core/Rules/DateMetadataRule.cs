// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Globalization;

namespace RenamerStudio.Core.Rules;

public enum DateSource
{
    ModifiedDate,
    CreationDate,
    ExifDateTaken,
    CurrentDate
}

public enum ExifFallbackMode
{
    UseModifiedDate,
    SkipFile
}

public sealed class DateMetadataRule : RenameRule
{
    public DateSource Source { get; set; } = DateSource.ModifiedDate;
    public ExifFallbackMode ExifFallback { get; set; } = ExifFallbackMode.UseModifiedDate;
    public string DateFormat { get; set; } = "yyyy-MM-dd";
    public string Prefix { get; set; } = string.Empty;
    public string Suffix { get; set; } = "_";
    public InsertPositionMode PositionMode { get; set; } = InsertPositionMode.Start;
    public int Position { get; set; } = 1;
    public bool CountFromEnd { get; set; }

    public override string RuleTypeKey => "date";

    public override string Description
    {
        get
        {
            string srcLabel = Source switch
            {
                DateSource.ModifiedDate => "Modificação",
                DateSource.CreationDate => "Criação",
                DateSource.ExifDateTaken => "EXIF (foto)",
                DateSource.CurrentDate => "Data atual",
                _ => "Data"
            };
            return $"Inserir data ({srcLabel}: \"{Prefix}{DateFormat}{Suffix}\") {DescribePosition(PositionMode, Position, CountFromEnd)}";
        }
    }

    public override string? ValidateConfiguration()
    {
        if (string.IsNullOrWhiteSpace(DateFormat))
            return "Informe o formato da data (ex.: yyyy-MM-dd).";

        try
        {
            _ = DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            return "Formato de data inválido. Exemplos: yyyy-MM-dd, dd-MM-yyyy, yyyyMMdd.";
        }

        return null;
    }

    public override string Apply(string target, RuleContext context)
    {
        DateTime? date = Source switch
        {
            DateSource.ModifiedDate => context.Entry.LastWriteTime,
            DateSource.CreationDate => context.Entry.CreationTime,
            DateSource.CurrentDate => context.ReferenceNow,
            DateSource.ExifDateTaken => context.Entry.ExifDateTaken
                ?? (ExifFallback == ExifFallbackMode.UseModifiedDate ? context.Entry.LastWriteTime : null),
            _ => null
        };

        if (date is null)
            return target;

        string formatted;
        try
        {
            formatted = date.Value.ToString(DateFormat, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            return target;
        }

        string token = $"{Prefix}{formatted}{Suffix}";
        return InsertAtPosition(target, token, PositionMode, Position, CountFromEnd);
    }

    public override RenameRule Clone() => new DateMetadataRule
    {
        Id = Id,
        IsEnabled = IsEnabled,
        Source = Source,
        ExifFallback = ExifFallback,
        DateFormat = DateFormat,
        Prefix = Prefix,
        Suffix = Suffix,
        PositionMode = PositionMode,
        Position = Position,
        CountFromEnd = CountFromEnd
    };
}
