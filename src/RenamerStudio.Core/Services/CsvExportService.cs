// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Text;
using RenamerStudio.Core.Models;

namespace RenamerStudio.Core.Services;

/// <summary>
/// Exporta o relatório "Antes → Depois" em CSV UTF-8 com BOM (compatível direto com Excel).
/// </summary>
public static class CsvExportService
{
    public static void ExportPreview(string filePath, IEnumerable<PreviewItem> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Incluir;Tipo;Subpasta;Nome original;Novo nome;Status;Observacao");

        foreach (var item in items)
        {
            string include = item.Entry.IsIncluded ? "Sim" : "Não";
            string kind = item.Entry.IsDirectory ? "Pasta" : "Arquivo";
            string status = item.Status switch
            {
                PreviewStatus.WillRename => "Renomear",
                PreviewStatus.Warning => "Aviso",
                PreviewStatus.Error => "Erro",
                _ => "Sem mudança"
            };
            string note = item.ErrorMessage ?? item.WarningMessage ?? string.Empty;

            sb.Append(Escape(include)).Append(';')
              .Append(Escape(kind)).Append(';')
              .Append(Escape(item.Entry.RelativeSubfolder)).Append(';')
              .Append(Escape(item.Entry.OriginalName)).Append(';')
              .Append(Escape(item.ProposedName)).Append(';')
              .Append(Escape(status)).Append(';')
              .AppendLine(Escape(note));
        }

        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        // UTF-8 com BOM garante acentos corretos ao abrir no Microsoft Excel no Windows
        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        if (value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";

        return value;
    }
}
