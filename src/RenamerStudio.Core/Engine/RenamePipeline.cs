// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using RenamerStudio.Core.Models;
using RenamerStudio.Core.Rules;

namespace RenamerStudio.Core.Engine;

/// <summary>
/// Aplica o conjunto ordenado de regras ativas aos itens carregados e gera a prévia completa.
/// </summary>
public sealed class RenamePipeline
{
    public static (string ProposedName, string RulerTargetText) ApplyToEntry(
        FileEntry entry,
        IReadOnlyList<RenameRule> rules,
        bool protectExtension,
        int sequenceIndex,
        DateTime referenceNow,
        int? maxRulesToApply = null,
        int? folderSequenceIndex = null)
    {
        var (baseName, extension) = FileEntry.SplitName(entry.OriginalName, entry.IsDirectory);
        var context = new RuleContext(entry, sequenceIndex, referenceNow, folderSequenceIndex ?? sequenceIndex);

        int limit = maxRulesToApply.HasValue
            ? Math.Clamp(maxRulesToApply.Value, 0, rules.Count)
            : rules.Count;

        for (int i = 0; i < limit; i++)
        {
            var rule = rules[i];
            if (!rule.IsEnabled)
                continue;

            (baseName, extension) = rule.ApplyToParts(baseName, extension, protectExtension, context);
        }

        string proposedFull = baseName + extension;
        string rulerTarget = protectExtension ? baseName : proposedFull;
        return (proposedFull, rulerTarget);
    }

    public static List<PreviewItem> BuildPreview(
        IReadOnlyList<FileEntry> entries,
        IReadOnlyList<RenameRule> rules,
        bool protectExtension,
        IReadOnlyDictionary<string, HashSet<string>>? allExistingNamesByDirectory = null,
        DateTime? referenceNow = null)
    {
        DateTime now = referenceNow ?? DateTime.Now;
        var results = new List<PreviewItem>(entries.Count);
        int sequenceIndex = 0;
        var folderCounters = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in entries)
        {
            if (!entry.IsIncluded)
            {
                results.Add(new PreviewItem
                {
                    Entry = entry,
                    ProposedName = entry.OriginalName,
                    Status = PreviewStatus.Unchanged,
                    DiffSegments = new[] { new DiffSegment(entry.OriginalName, DiffKind.Unchanged) }
                });
                continue;
            }

            folderCounters.TryGetValue(entry.DirectoryPath, out int folderSeqIndex);
            folderCounters[entry.DirectoryPath] = folderSeqIndex + 1;

            var (proposedName, _) = ApplyToEntry(
                entry,
                rules,
                protectExtension,
                sequenceIndex,
                now,
                folderSequenceIndex: folderSeqIndex);
            sequenceIndex++;

            var item = new PreviewItem
            {
                Entry = entry,
                ProposedName = proposedName,
                DiffSegments = DiffHighlighter.Compute(entry.OriginalName, proposedName)
            };
            results.Add(item);
        }

        ConflictValidator.Validate(results, allExistingNamesByDirectory);
        return results;
    }
}
