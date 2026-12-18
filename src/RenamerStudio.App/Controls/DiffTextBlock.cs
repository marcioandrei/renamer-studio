// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using RenamerStudio.Core.Models;

namespace RenamerStudio.App.Controls;

/// <summary>
/// TextBlock especializado que renderiza os segmentos de diff da prévia com destaque visual
/// respeitando o tema ativo (Claro ou Escuro) e o status (Renomear, Aviso, Erro, Sem mudança).
/// </summary>
public sealed class DiffTextBlock : TextBlock
{
    public static readonly DependencyProperty SegmentsProperty = DependencyProperty.Register(
        nameof(Segments),
        typeof(IReadOnlyList<DiffSegment>),
        typeof(DiffTextBlock),
        new PropertyMetadata(null, OnVisualChanged));

    public static readonly DependencyProperty PreviewStatusProperty = DependencyProperty.Register(
        nameof(PreviewStatus),
        typeof(PreviewStatus),
        typeof(DiffTextBlock),
        new PropertyMetadata(PreviewStatus.Unchanged, OnVisualChanged));

    public IReadOnlyList<DiffSegment>? Segments
    {
        get => (IReadOnlyList<DiffSegment>?)GetValue(SegmentsProperty);
        set => SetValue(SegmentsProperty, value);
    }

    public PreviewStatus PreviewStatus
    {
        get => (PreviewStatus)GetValue(PreviewStatusProperty);
        set => SetValue(PreviewStatusProperty, value);
    }

    public DiffTextBlock()
    {
        TextTrimming = TextTrimming.CharacterEllipsis;
        Loaded += (_, _) => RenderInlines();
    }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DiffTextBlock block)
            block.RenderInlines();
    }

    public void RenderInlines()
    {
        Inlines.Clear();
        var segments = Segments;
        if (segments is null || segments.Count == 0)
            return;

        if (PreviewStatus == PreviewStatus.Error)
        {
            var run = new Run(string.Concat(segments.Select(s => s.Text)))
            {
                FontWeight = FontWeights.SemiBold
            };
            run.SetResourceReference(TextElement.ForegroundProperty, "ErrorForegroundBrush");
            Inlines.Add(run);
            return;
        }

        if (PreviewStatus == PreviewStatus.Unchanged)
        {
            var run = new Run(string.Concat(segments.Select(s => s.Text)));
            run.SetResourceReference(TextElement.ForegroundProperty, "TextMutedBrush");
            Inlines.Add(run);
            return;
        }

        string baseFgKey = PreviewStatus == PreviewStatus.Warning
            ? "WarningForegroundBrush"
            : "SuccessForegroundBrush";

        foreach (var seg in segments)
        {
            var run = new Run(seg.Text);
            if (seg.Kind == DiffKind.Added)
            {
                run.FontWeight = FontWeights.SemiBold;
                run.SetResourceReference(TextElement.BackgroundProperty, "DiffAddedBackgroundBrush");
                run.SetResourceReference(TextElement.ForegroundProperty, "DiffAddedForegroundBrush");
            }
            else
            {
                run.SetResourceReference(TextElement.ForegroundProperty, baseFgKey);
            }

            Inlines.Add(run);
        }
    }
}
