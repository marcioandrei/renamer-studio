// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.IO;
using System.Windows;
using System.Windows.Controls;
using RenamerStudio.Core.Engine;
using RenamerStudio.Core.Models;
using RenamerStudio.Core.Services;

namespace RenamerStudio.App.Views;

public sealed partial class HistoryWindow : Window
{
    private readonly HistoryService _historyService;
    private readonly Action _onUndoCompleted;

    private sealed class BatchRow
    {
        public required BatchHistoryRecord Record { get; init; }
        public string DateLabel => Record.ExecutedAt.ToString("dd/MM/yyyy HH:mm:ss");
        public string StatusLabel => Record.IsUndone ? "Desfeito" : "Ativo";
        public string FolderLabel => string.IsNullOrEmpty(Record.RootFolder) ? "(arquivos avulsos)" : Record.RootFolder;
        public string CountLabel => $"{Record.ItemCount} {(Record.ItemCount == 1 ? "item" : "itens")}";
    }

    private sealed class OpRow
    {
        public required string OriginalName { get; init; }
        public required string NewName { get; init; }
    }

    public HistoryWindow(HistoryService historyService, Action onUndoCompleted)
    {
        InitializeComponent();
        _historyService = historyService;
        _onUndoCompleted = onUndoCompleted;
        LoadBatches();
    }

    private void LoadBatches()
    {
        var records = _historyService.LoadAll();
        var rows = records.Select(r => new BatchRow { Record = r }).ToList();
        BatchesList.ItemsSource = rows;
        FooterHint.Text = rows.Count == 0
            ? "Nenhum lote registrado no histórico."
            : $"{rows.Count} {(rows.Count == 1 ? "lote registrado" : "lotes registrados")} no histórico local";
        FooterHint.ToolTip = _historyService.HistoryDirectory;

        if (rows.Count > 0)
            BatchesList.SelectedIndex = 0;
        else
        {
            OperationsGrid.ItemsSource = null;
            UndoSelectedBtn.IsEnabled = false;
        }
    }

    private void OnBatchSelected(object sender, SelectionChangedEventArgs e)
    {
        if (BatchesList.SelectedItem is not BatchRow selected)
        {
            OperationsGrid.ItemsSource = null;
            UndoSelectedBtn.IsEnabled = false;
            return;
        }

        DetailsHeader.Text = $"Lote de {selected.DateLabel} — {selected.CountLabel} ({selected.StatusLabel})";
        OperationsGrid.ItemsSource = selected.Record.Operations
            .Select(o => new OpRow
            {
                OriginalName = Path.GetFileName(o.OriginalFullPath),
                NewName = Path.GetFileName(o.NewFullPath)
            })
            .ToList();

        UndoSelectedBtn.IsEnabled = !selected.Record.IsUndone && selected.Record.Operations.Count > 0;
    }

    private void OnUndoSelectedClick(object sender, RoutedEventArgs e)
    {
        if (BatchesList.SelectedItem is not BatchRow selected || selected.Record.IsUndone)
            return;

        var confirm = MessageBox.Show(
            this,
            $"Desfazer o lote de {selected.DateLabel} ({selected.CountLabel})?",
            "Confirmar reversão",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirm != MessageBoxResult.Yes)
            return;

        var result = TwoPhaseRenamer.Undo(selected.Record);
        if (!result.Success)
        {
            MessageBox.Show(this, result.ErrorMessage ?? "Erro ao desfazer.", "Não foi possível desfazer", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        _historyService.MarkAsUndone(selected.Record.Id);
        LoadBatches();
        _onUndoCompleted();

        MessageBox.Show(
            this,
            $"{result.RenamedCount} {(result.RenamedCount == 1 ? "item voltou" : "itens voltaram")} ao nome anterior.",
            "Lote desfeito",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void OnClearHistoryClick(object sender, RoutedEventArgs e)
    {
        var confirm = MessageBox.Show(
            this,
            "Apagar todos os registros salvos no histórico? Isso não altera nenhum arquivo já renomeado, mas impede desfazer lotes antigos.",
            "Limpar histórico",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirm != MessageBoxResult.Yes)
            return;

        _historyService.ClearAll();
        LoadBatches();
        _onUndoCompleted();
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
}
