// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Text;
using RenamerStudio.Core.Models;

namespace RenamerStudio.Core.Engine;

/// <summary>
/// Calcula segmentos de diferença (diff) entre o nome original e o nome proposto,
/// permitindo destacar na interface exatamente os caracteres adicionados ou alterados.
/// </summary>
public static class DiffHighlighter
{
    public static IReadOnlyList<DiffSegment> Compute(string original, string proposed)
    {
        if (string.IsNullOrEmpty(proposed))
            return Array.Empty<DiffSegment>();

        if (string.Equals(original, proposed, StringComparison.Ordinal))
            return new[] { new DiffSegment(proposed, DiffKind.Unchanged) };

        if (string.IsNullOrEmpty(original))
            return new[] { new DiffSegment(proposed, DiffKind.Added) };

        // Para nomes muito longos, usa prefixo/sufixo comum para manter O(N)
        if (original.Length > 180 || proposed.Length > 180)
            return ComputePrefixSuffixFallback(original, proposed);

        int m = original.Length;
        int n = proposed.Length;
        var dp = new int[m + 1, n + 1];

        for (int i = m - 1; i >= 0; i--)
        {
            for (int j = n - 1; j >= 0; j--)
            {
                if (original[i] == proposed[j])
                    dp[i, j] = dp[i + 1, j + 1] + 1;
                else
                    dp[i, j] = Math.Max(dp[i + 1, j], dp[i, j + 1]);
            }
        }

        // Reconstrução marcando cada caractere de `proposed` como Unchanged ou Added
        var kinds = new DiffKind[n];
        int oi = 0, pi = 0;
        while (pi < n)
        {
            if (oi < m && original[oi] == proposed[pi])
            {
                kinds[pi] = DiffKind.Unchanged;
                oi++;
                pi++;
            }
            else if (oi < m && dp[oi + 1, pi] >= dp[oi, pi + 1])
            {
                oi++;
            }
            else
            {
                kinds[pi] = DiffKind.Added;
                pi++;
            }
        }

        return MergeSegments(proposed, kinds);
    }

    private static IReadOnlyList<DiffSegment> ComputePrefixSuffixFallback(string original, string proposed)
    {
        int prefix = 0;
        int minLen = Math.Min(original.Length, proposed.Length);
        while (prefix < minLen && original[prefix] == proposed[prefix])
            prefix++;

        int suffix = 0;
        while (suffix < minLen - prefix &&
               original[original.Length - 1 - suffix] == proposed[proposed.Length - 1 - suffix])
            suffix++;

        var list = new List<DiffSegment>(3);
        if (prefix > 0)
            list.Add(new DiffSegment(proposed[..prefix], DiffKind.Unchanged));

        int midLen = proposed.Length - prefix - suffix;
        if (midLen > 0)
            list.Add(new DiffSegment(proposed.Substring(prefix, midLen), DiffKind.Added));

        if (suffix > 0)
            list.Add(new DiffSegment(proposed[(proposed.Length - suffix)..], DiffKind.Unchanged));

        return list;
    }

    private static IReadOnlyList<DiffSegment> MergeSegments(string text, DiffKind[] kinds)
    {
        var result = new List<DiffSegment>();
        var currentText = new StringBuilder();
        DiffKind currentKind = kinds[0];

        for (int i = 0; i < text.Length; i++)
        {
            if (kinds[i] != currentKind)
            {
                result.Add(new DiffSegment(currentText.ToString(), currentKind));
                currentText.Clear();
                currentKind = kinds[i];
            }
            currentText.Append(text[i]);
        }

        if (currentText.Length > 0)
            result.Add(new DiffSegment(currentText.ToString(), currentKind));

        return result;
    }
}
