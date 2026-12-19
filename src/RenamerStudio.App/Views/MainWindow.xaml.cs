// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using RenamerStudio.App.ViewModels;

namespace RenamerStudio.App.Views;

public sealed partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainViewModel();
        DataContext = _vm;

        WireDialogs();
        _vm.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName is nameof(MainViewModel.IncludeSubfolders) or nameof(MainViewModel.ShowSubfolderColumn))
                UpdateSubfolderColumnVisibility();
        };

        Loaded += (_, _) =>
        {
            UpdateSubfolderColumnVisibility();
            _vm.InitializeStartup();
        };
    }

    private void UpdateSubfolderColumnVisibility()
    {
        SubfolderColumn.Visibility = _vm.ShowSubfolderColumn ? Visibility.Visible : Visibility.Collapsed;
    }

    private void WireDialogs()
    {
        _vm.ThemeChangedAction = theme =>
        {
            App.ApplyTheme(theme);
            // Atualiza o DataGrid para refletir imediatamente cores de DiffTextBlock no novo tema
            _vm.RecalculatePreview();
        };

        _vm.PickFolderFunc = initial =>
        {
            var dlg = new OpenFolderDialog
            {
                Title = "Escolha a pasta com os arquivos",
                InitialDirectory = !string.IsNullOrWhiteSpace(initial) && Directory.Exists(initial)
                    ? initial
                    : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            return dlg.ShowDialog(this) == true ? dlg.FolderName : null;
        };

        _vm.PickSaveFileFunc = (title, filter, initialDir) =>
        {
            var dlg = new SaveFileDialog
            {
                Title = title,
                Filter = filter,
                InitialDirectory = Directory.Exists(initialDir) ? initialDir : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                AddExtension = true
            };
            return dlg.ShowDialog(this) == true ? dlg.FileName : null;
        };

        _vm.PickOpenFileFunc = (title, filter, initialDir) =>
        {
            var dlg = new OpenFileDialog
            {
                Title = title,
                Filter = filter,
                InitialDirectory = Directory.Exists(initialDir) ? initialDir : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            return dlg.ShowDialog(this) == true ? dlg.FileName : null;
        };

        _vm.ConfirmActionFunc = (title, message) =>
            MessageBox.Show(this, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        _vm.AskYesNoCancelFunc = (title, message) =>
        {
            var res = MessageBox.Show(this, message, title, MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            return res switch
            {
                MessageBoxResult.Yes => YesNoCancelChoice.Yes,
                MessageBoxResult.No => YesNoCancelChoice.No,
                _ => YesNoCancelChoice.Cancel
            };
        };

        _vm.ShowMessageAction = (title, message, isError) =>
            MessageBox.Show(this, message, title, MessageBoxButton.OK, isError ? MessageBoxImage.Warning : MessageBoxImage.Information);

        _vm.OpenHistoryWindowAction = () =>
        {
            var win = new HistoryWindow(_vm.HistoryService, _vm.RefreshAfterExternalUndo)
            {
                Owner = this
            };
            win.ShowDialog();
        };

        _vm.OpenAboutWindowAction = () =>
        {
            var win = new AboutWindow { Owner = this };
            win.ShowDialog();
        };
    }

    // --- Eventos de Pasta e Filtro ---

    private void OnRecentFolderSelected(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox cb && cb.SelectedItem is string path && Directory.Exists(path))
        {
            _vm.LoadFolder(path);
        }
    }

    private void OnFolderComboKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Directory.Exists(_vm.FolderPath))
        {
            _vm.LoadFolder(_vm.FolderPath);
            e.Handled = true;
        }
    }

    private void OnFilterKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            _vm.ReloadCurrentFolder();
            e.Handled = true;
        }
    }

    // --- Eventos das Abas (auto-seleciona a opção ao focar o campo) ---

    private void OnInsertPosFocus(object sender, RoutedEventArgs e)
    {
        _vm.InsAtStart = false;
        _vm.InsAtEnd = false;
        _vm.InsAtPosition = true;
    }

    private void OnSpaceReplaceFocus(object sender, RoutedEventArgs e)
    {
        _vm.SpaceRemoveAll = false;
        _vm.SpaceInsertAt = false;
        _vm.SpaceRemoveAt = false;
        _vm.SpaceReplace = true;
    }

    private void OnSpaceInsertFocus(object sender, RoutedEventArgs e)
    {
        _vm.SpaceRemoveAll = false;
        _vm.SpaceReplace = false;
        _vm.SpaceRemoveAt = false;
        _vm.SpaceInsertAt = true;
    }

    private void OnSpaceRemoveFocus(object sender, RoutedEventArgs e)
    {
        _vm.SpaceRemoveAll = false;
        _vm.SpaceReplace = false;
        _vm.SpaceInsertAt = false;
        _vm.SpaceRemoveAt = true;
    }

    private void OnNumPosFocus(object sender, RoutedEventArgs e)
    {
        _vm.NumAtStart = false;
        _vm.NumAtEnd = false;
        _vm.NumAtPosition = true;
    }

    private void OnDatePosFocus(object sender, RoutedEventArgs e)
    {
        _vm.DateAtStart = false;
        _vm.DateAtEnd = false;
        _vm.DateAtPosition = true;
    }

    private void OnExtReplaceFocus(object sender, RoutedEventArgs e)
    {
        _vm.ExtToLower = false;
        _vm.ExtToUpper = false;
        _vm.ExtReplace = true;
    }

    private void OnIntegerPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void OnSignedIntegerPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(c => char.IsDigit(c) || c == '-');
    }

    // --- Edição de Regra com Duplo Clique ---

    private void OnRuleDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (RulesListBox.SelectedItem is RuleListItemViewModel ruleItem)
        {
            _vm.BeginEditRule(ruleItem);
        }
    }

    // --- Ordenação na Tabela (mantém numeração sincronizada com a ordem exibida) ---

    private void OnFilesGridSorting(object sender, DataGridSortingEventArgs e)
    {
        e.Handled = true;
        string? sortKey = e.Column.SortMemberPath;
        if (string.IsNullOrEmpty(sortKey))
            return;

        ListSortDirection nextDir = e.Column.SortDirection == ListSortDirection.Ascending
            ? ListSortDirection.Descending
            : ListSortDirection.Ascending;

        foreach (var col in FilesGrid.Columns)
            col.SortDirection = null;

        e.Column.SortDirection = nextDir;
        _vm.SortFilesBy(sortKey);
    }

    // --- Régua Interativa ---

    private void OnRulerRangeSelected(int start1Based, int end1Based)
    {
        _vm.ApplyRulerSelection(start1Based, end1Based);
    }

    // --- Drag & Drop ---

    private void OnWindowDragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            DropOverlay.Visibility = Visibility.Visible;
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }
        e.Handled = true;
    }

    private void OnWindowDragLeave(object sender, DragEventArgs e)
    {
        DropOverlay.Visibility = Visibility.Collapsed;
    }

    private void OnWindowDrop(object sender, DragEventArgs e)
    {
        DropOverlay.Visibility = Visibility.Collapsed;
        if (e.Data.GetDataPresent(DataFormats.FileDrop) &&
            e.Data.GetData(DataFormats.FileDrop) is string[] paths &&
            paths.Length > 0)
        {
            _vm.HandleDroppedPaths(paths);
        }
    }
}
