// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace RenamerStudio.App.Controls;

public sealed partial class PositionRulerControl : UserControl
{
    private const double CellWidth = 24.0;
    private readonly List<Border> _charBorders = new();
    private bool _isDragging;
    private int _anchorIndex = -1;
    private int _currentIndex = -1;

    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(PositionRulerControl),
        new PropertyMetadata(string.Empty, OnTextChanged));

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public event Action<int, int>? RangeSelected;

    public PositionRulerControl()
    {
        InitializeComponent();
        CellsPanel.MouseLeftButtonDown += OnCellsMouseDown;
        CellsPanel.MouseMove += OnCellsMouseMove;
        CellsPanel.MouseLeftButtonUp += OnCellsMouseUp;
    }

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is PositionRulerControl ctrl)
            ctrl.RebuildCells();
    }

    private void RebuildCells()
    {
        CellsPanel.Children.Clear();
        _charBorders.Clear();
        _anchorIndex = -1;
        _currentIndex = -1;

        string text = Text ?? string.Empty;
        if (text.Length == 0)
        {
            EmptyHint.Visibility = Visibility.Visible;
            RulerContentGrid.Visibility = Visibility.Collapsed;
            return;
        }

        EmptyHint.Visibility = Visibility.Collapsed;
        RulerContentGrid.Visibility = Visibility.Visible;

        int len = text.Length;
        for (int i = 0; i < len; i++)
        {
            char c = text[i];
            bool isSpace = c == ' ';
            int startPos = i + 1;
            int endPos = len - i;

            var col = new StackPanel
            {
                Width = CellWidth,
                Tag = i
            };

            var charBox = new Border
            {
                Width = CellWidth,
                Height = 26,
                BorderThickness = new Thickness(i == 0 ? 1 : 0, 1, 1, 1),
                Tag = isSpace,
                ToolTip = isSpace
                    ? $"Espaço — início: {startPos} | do fim: {endPos}"
                    : $"'{c}' — início: {startPos} | do fim: {endPos}"
            };
            charBox.SetResourceReference(Border.BorderBrushProperty, "BorderBrush");
            charBox.SetResourceReference(Border.BackgroundProperty, isSpace ? "RulerCellSpaceBgBrush" : "RulerCellBgBrush");

            var charText = new TextBlock
            {
                Text = isSpace ? "·" : c.ToString(),
                FontFamily = new FontFamily("Consolas, Cascadia Mono, Courier New"),
                FontSize = 13,
                FontWeight = isSpace ? FontWeights.Bold : FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            charText.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimaryBrush");
            charBox.Child = charText;
            _charBorders.Add(charBox);

            var lblStart = new TextBlock
            {
                Text = startPos.ToString(),
                FontSize = 10,
                Height = 16,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            lblStart.SetResourceReference(TextBlock.ForegroundProperty, "RulerStartIndexBrush");

            var lblEnd = new TextBlock
            {
                Text = endPos.ToString(),
                FontSize = 10,
                Height = 16,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            lblEnd.SetResourceReference(TextBlock.ForegroundProperty, "RulerEndIndexBrush");

            col.Children.Add(charBox);
            col.Children.Add(lblStart);
            col.Children.Add(lblEnd);
            CellsPanel.Children.Add(col);
        }
    }

    private int GetIndexFromPoint(Point pt)
    {
        if (_charBorders.Count == 0)
            return -1;
        int idx = (int)(pt.X / CellWidth);
        return Math.Clamp(idx, 0, _charBorders.Count - 1);
    }

    private void OnCellsMouseDown(object sender, MouseButtonEventArgs e)
    {
        int idx = GetIndexFromPoint(e.GetPosition(CellsPanel));
        if (idx < 0) return;

        _isDragging = true;
        _anchorIndex = idx;
        _currentIndex = idx;
        CellsPanel.CaptureMouse();
        UpdateSelectionVisuals();
    }

    private void OnCellsMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging) return;
        int idx = GetIndexFromPoint(e.GetPosition(CellsPanel));
        if (idx < 0 || idx == _currentIndex) return;

        _currentIndex = idx;
        UpdateSelectionVisuals();
    }

    private void OnCellsMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDragging) return;
        _isDragging = false;
        CellsPanel.ReleaseMouseCapture();

        if (_anchorIndex >= 0 && _currentIndex >= 0)
        {
            int a = Math.Min(_anchorIndex, _currentIndex) + 1;
            int b = Math.Max(_anchorIndex, _currentIndex) + 1;
            RangeSelected?.Invoke(a, b);
        }
    }

    private void UpdateSelectionVisuals()
    {
        int min = Math.Min(_anchorIndex, _currentIndex);
        int max = Math.Max(_anchorIndex, _currentIndex);

        for (int i = 0; i < _charBorders.Count; i++)
        {
            var box = _charBorders[i];
            bool isSpace = box.Tag is true;
            bool selected = _anchorIndex >= 0 && i >= min && i <= max;

            if (selected)
            {
                box.SetResourceReference(Border.BackgroundProperty, "RulerCellSelectedBgBrush");
                box.SetResourceReference(Border.BorderBrushProperty, "RulerCellSelectedBorderBrush");
            }
            else
            {
                box.SetResourceReference(Border.BackgroundProperty, isSpace ? "RulerCellSpaceBgBrush" : "RulerCellBgBrush");
                box.SetResourceReference(Border.BorderBrushProperty, "BorderBrush");
            }
        }
    }
}
