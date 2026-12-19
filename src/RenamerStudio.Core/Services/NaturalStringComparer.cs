// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

namespace RenamerStudio.Core.Services;

/// <summary>
/// Comparador de ordem numérica natural (estilo Windows Explorer):
/// "cap1", "cap2", ..., "cap9", "cap10", "cap20" em vez de "cap1", "cap10", "cap2".
/// Suporta números de qualquer tamanho sem overflow e respeita acentuação da cultura atual.
/// </summary>
public sealed class NaturalStringComparer : IComparer<string?>
{
    public static NaturalStringComparer Instance { get; } = new();

    private NaturalStringComparer() { }

    public int Compare(string? x, string? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;

        int ix = 0, iy = 0;
        int lx = x.Length, ly = y.Length;

        while (ix < lx && iy < ly)
        {
            bool dx = char.IsAsciiDigit(x[ix]);
            bool dy = char.IsAsciiDigit(y[iy]);

            if (dx && dy)
            {
                int sx = ix;
                while (ix < lx && char.IsAsciiDigit(x[ix])) ix++;
                int sy = iy;
                while (iy < ly && char.IsAsciiDigit(y[iy])) iy++;

                int cmp = CompareNumericRuns(x.AsSpan(sx, ix - sx), y.AsSpan(sy, iy - sy));
                if (cmp != 0) return cmp;
            }
            else if (dx != dy)
            {
                // Dígitos vêm antes de letras/símbolos na mesma posição (padrão Windows Explorer)
                return dx ? -1 : 1;
            }
            else
            {
                int sx = ix;
                while (ix < lx && !char.IsAsciiDigit(x[ix])) ix++;
                int sy = iy;
                while (iy < ly && !char.IsAsciiDigit(y[iy])) iy++;

                string chunkX = x[sx..ix];
                string chunkY = y[sy..iy];
                int cmp = StringComparer.CurrentCultureIgnoreCase.Compare(chunkX, chunkY);
                if (cmp != 0) return cmp;
            }
        }

        return (lx - ix).CompareTo(ly - iy);
    }

    private static int CompareNumericRuns(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
    {
        ReadOnlySpan<char> trimmedA = a.TrimStart('0');
        ReadOnlySpan<char> trimmedB = b.TrimStart('0');

        int lenCmp = trimmedA.Length.CompareTo(trimmedB.Length);
        if (lenCmp != 0) return lenCmp;

        int valCmp = trimmedA.SequenceCompareTo(trimmedB);
        if (valCmp != 0) return valCmp;

        // Desempate determinístico para zeros à esquerda (ex.: "1" vs "01")
        return a.Length.CompareTo(b.Length);
    }
}
