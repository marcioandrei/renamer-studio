// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using RenamerStudio.Core.Models;

namespace RenamerStudio.Core.Engine;

/// <summary>
/// Valida conflitos, caracteres proibidos, nomes reservados do Windows e limite de caminho.
/// </summary>
public static class ConflictValidator
{
    private static readonly char[] ForbiddenChars = ['\\', '/', ':', '*', '?', '"', '<', '>', '|'];

    private static readonly HashSet<string> ReservedWindowsNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    };

    public const int MaxWindowsPathLength = 260;
    public const int WarningPathLength = 240;

    public static void Validate(
        IReadOnlyList<PreviewItem> items,
        IReadOnlyDictionary<string, HashSet<string>>? allExistingNamesByDirectory = null)
    {
        // 1. Validações individuais de sintaxe e regras do Windows
        foreach (var item in items)
        {
            if (!item.Entry.IsIncluded)
            {
                item.Status = PreviewStatus.Unchanged;
                item.ErrorMessage = null;
                item.WarningMessage = null;
                continue;
            }

            if (!item.HasChange)
            {
                item.Status = PreviewStatus.Unchanged;
                item.ErrorMessage = null;
                item.WarningMessage = null;
                continue;
            }

            string? syntaxError = ValidateSingleFileName(item.ProposedName, item.TargetFullPath);
            if (syntaxError is not null)
            {
                item.Status = PreviewStatus.Error;
                item.ErrorMessage = syntaxError;
                continue;
            }

            if (item.TargetFullPath.Length >= WarningPathLength)
            {
                item.Status = PreviewStatus.Warning;
                item.WarningMessage = $"Caminho longo ({item.TargetFullPath.Length} caracteres; próximo ao limite de {MaxWindowsPathLength}).";
            }
            else
            {
                item.Status = PreviewStatus.WillRename;
                item.ErrorMessage = null;
                item.WarningMessage = null;
            }
        }

        // 2. Validação de colisões por diretório (case-insensitive, padrão NTFS do Windows)
        var itemsByDir = items.GroupBy(i => i.Entry.DirectoryPath, StringComparer.OrdinalIgnoreCase);

        foreach (var group in itemsByDir)
        {
            string dir = group.Key;
            var dirItems = group.ToList();

            // Conjunto de nomes originais presentes na lista deste diretório
            var listedOriginals = new HashSet<string>(
                dirItems.Select(i => i.Entry.OriginalName),
                StringComparer.OrdinalIgnoreCase);

            // Mapa de destino final (nome em minúsculas) -> itens que vão ocupar esse nome
            var targetOwners = new Dictionary<string, List<PreviewItem>>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in dirItems)
            {
                // Se o item está excluído, sem mudança ou com erro de sintaxe, ele permanece no nome original
                string finalName = (item.Entry.IsIncluded && item.HasChange && item.Status != PreviewStatus.Error)
                    ? item.ProposedName
                    : item.Entry.OriginalName;

                if (!targetOwners.TryGetValue(finalName, out var owners))
                {
                    owners = new List<PreviewItem>();
                    targetOwners[finalName] = owners;
                }
                owners.Add(item);
            }

            // Conflito interno: 2 ou mais itens disputando o mesmo nome final
            foreach (var kv in targetOwners)
            {
                if (kv.Value.Count > 1)
                {
                    foreach (var item in kv.Value)
                    {
                        if (item.Entry.IsIncluded && item.HasChange)
                        {
                            item.Status = PreviewStatus.Error;
                            item.ErrorMessage = $"Nome repetido na pasta: \"{kv.Key}\".";
                        }
                    }
                }
            }

            // Conflito externo: colisão com arquivo/pasta que existe na pasta mas está fora do filtro
            if (allExistingNamesByDirectory is not null &&
                allExistingNamesByDirectory.TryGetValue(dir, out var existingNames))
            {
                foreach (var item in dirItems)
                {
                    if (!item.Entry.IsIncluded || !item.HasChange || item.Status == PreviewStatus.Error)
                        continue;

                    // Se o nome proposto existe no disco e NÃO pertence a nenhum item listado (que possa estar sendo movido)
                    if (existingNames.Contains(item.ProposedName) && !listedOriginals.Contains(item.ProposedName))
                    {
                        item.Status = PreviewStatus.Error;
                        item.ErrorMessage = $"Já existe um arquivo ou pasta chamado \"{item.ProposedName}\" na pasta (fora do filtro atual).";
                    }
                }
            }
        }
    }

    public static string? ValidateSingleFileName(string name, string fullTargetPath)
    {
        if (string.IsNullOrEmpty(name))
            return "O novo nome ficou vazio.";

        if (string.IsNullOrWhiteSpace(name))
            return "O novo nome contém apenas espaços.";

        if (name == "." || name == "..")
            return "Nome inválido para o Windows.";

        if (name.EndsWith(' ') || name.EndsWith('.'))
            return "O Windows não permite nomes terminados em espaço ou ponto.";

        foreach (char c in name)
        {
            if (c < 32 || Array.IndexOf(ForbiddenChars, c) >= 0)
                return $"Contém caractere proibido pelo Windows: '{(c < 32 ? $"0x{(int)c:X2}" : c.ToString())}'.";
        }

        // Nomes reservados do Windows (verificados sem a extensão, ex.: "CON.txt" também é inválido)
        string nameBeforeDot = name.Split('.')[0].TrimEnd();
        if (ReservedWindowsNames.Contains(nameBeforeDot))
            return $"\"{nameBeforeDot.ToUpperInvariant()}\" é um nome reservado do Windows.";

        if (fullTargetPath.Length >= MaxWindowsPathLength)
            return $"Caminho completo tem {fullTargetPath.Length} caracteres (excede o limite de {MaxWindowsPathLength} do Windows).";

        return null;
    }
}
