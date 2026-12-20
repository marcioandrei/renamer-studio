// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using RenamerStudio.Core.Engine;
using RenamerStudio.Core.Models;
using RenamerStudio.Core.Rules;
using RenamerStudio.Core.Services;

namespace RenamerStudio.App.ViewModels;

public enum YesNoCancelChoice
{
    Yes,
    No,
    Cancel
}

public sealed class MainViewModel : ViewModelBase
{
    private readonly SettingsService _settingsService;
    private readonly HistoryService _historyService;
    private readonly AppSettings _settings;

    private List<FileEntry> _entries = new();
    private Dictionary<string, HashSet<string>> _allExistingByDir = new(StringComparer.OrdinalIgnoreCase);
    private string[]? _explicitDroppedPaths;
    private bool _isBatchUpdating;
    private string? _lastSortColumn;
    private bool _sortAscending = true;
    private Guid? _editingRuleId;
    private BatchHistoryRecord? _latestUndoable;

    public MainViewModel(SettingsService? settingsService = null, HistoryService? historyService = null)
    {
        _settingsService = settingsService ?? new SettingsService();
        _historyService = historyService ?? new HistoryService();
        _settings = _settingsService.Load();

        _protectExtension = _settings.ProtectExtension;
        _includeSubfolders = _settings.IncludeSubfolders;
        _includeDirectories = _settings.IncludeDirectories;
        _filterText = string.IsNullOrWhiteSpace(_settings.LastFilter) ? "*" : _settings.LastFilter;
        _isDarkTheme = string.Equals(_settings.Theme, "Dark", StringComparison.OrdinalIgnoreCase);

        foreach (string folder in _settings.RecentFolders)
            RecentFolders.Add(folder);

        // Comandos
        ChooseFolderCommand = new RelayCommand(ChooseFolder);
        ReloadFolderCommand = new RelayCommand(ReloadCurrentFolder, () => _explicitDroppedPaths is not null || !string.IsNullOrWhiteSpace(FolderPath));
        OpenInExplorerCommand = new RelayCommand(OpenCurrentFolderInExplorer, () => !string.IsNullOrWhiteSpace(FolderPath) && Directory.Exists(FolderPath));
        ToggleThemeCommand = new RelayCommand(ToggleTheme);

        AddOrUpdateRuleCommand = new RelayCommand(AddOrUpdateRule);
        CancelEditRuleCommand = new RelayCommand(CancelEditRule, () => IsEditingRule);
        MoveRuleUpCommand = new RelayCommand(MoveRuleUp, () => SelectedRule is not null && Rules.IndexOf(SelectedRule) > 0);
        MoveRuleDownCommand = new RelayCommand(MoveRuleDown, () => SelectedRule is not null && Rules.IndexOf(SelectedRule) >= 0 && Rules.IndexOf(SelectedRule) < Rules.Count - 1);
        RemoveRuleCommand = new RelayCommand(RemoveSelectedRule, () => SelectedRule is not null);
        ClearRulesCommand = new RelayCommand(ClearRules, () => Rules.Count > 0);
        SavePresetsCommand = new RelayCommand(SavePresets, () => Rules.Count > 0);
        LoadPresetsCommand = new RelayCommand(LoadPresets);

        SelectAllCommand = new RelayCommand(() => SetAllIncluded(true), () => Rows.Count > 0);
        UnselectAllCommand = new RelayCommand(() => SetAllIncluded(false), () => Rows.Count > 0);
        MoveFileUpCommand = new RelayCommand(MoveFileUp, () => SelectedRow is not null && Rows.IndexOf(SelectedRow) > 0);
        MoveFileDownCommand = new RelayCommand(MoveFileDown, () => SelectedRow is not null && Rows.IndexOf(SelectedRow) >= 0 && Rows.IndexOf(SelectedRow) < Rows.Count - 1);
        ClearFilesCommand = new RelayCommand(ClearFiles, () => Rows.Count > 0 || _explicitDroppedPaths is not null || !string.IsNullOrWhiteSpace(FolderPath));

        ExportCsvCommand = new RelayCommand(ExportCsv, () => Rows.Count > 0);
        RenameCommand = new RelayCommand(ExecuteRename, () => CanRename);
        UndoLastCommand = new RelayCommand(UndoLastBatch, () => CanUndoLast);
        OpenHistoryCommand = new RelayCommand(() => OpenHistoryWindowAction?.Invoke());
        OpenAboutCommand = new RelayCommand(() => OpenAboutWindowAction?.Invoke());

        RefreshUndoState();
        UpdateDynamicPreviews();
        UpdateStatusBar();
    }

    // Callbacks de UI (injetados pela MainWindow)
    public Func<string?, string?>? PickFolderFunc { get; set; }
    public Func<string, string, string, string?>? PickSaveFileFunc { get; set; }
    public Func<string, string, string, string?>? PickOpenFileFunc { get; set; }
    public Func<string, string, bool>? ConfirmActionFunc { get; set; }
    public Func<string, string, YesNoCancelChoice>? AskYesNoCancelFunc { get; set; }
    public Action<string, string, bool>? ShowMessageAction { get; set; }
    public Action? OpenHistoryWindowAction { get; set; }
    public Action? OpenAboutWindowAction { get; set; }
    public Action<string>? ThemeChangedAction { get; set; }

    public HistoryService HistoryService => _historyService;

    // Coleções
    public ObservableCollection<string> RecentFolders { get; } = new();
    public ObservableCollection<RuleListItemViewModel> Rules { get; } = new();
    public ObservableCollection<PreviewRowViewModel> Rows { get; } = new();

    // Comandos
    public RelayCommand ChooseFolderCommand { get; }
    public RelayCommand ReloadFolderCommand { get; }
    public RelayCommand OpenInExplorerCommand { get; }
    public RelayCommand ToggleThemeCommand { get; }
    public RelayCommand AddOrUpdateRuleCommand { get; }
    public RelayCommand CancelEditRuleCommand { get; }
    public RelayCommand MoveRuleUpCommand { get; }
    public RelayCommand MoveRuleDownCommand { get; }
    public RelayCommand RemoveRuleCommand { get; }
    public RelayCommand ClearRulesCommand { get; }
    public RelayCommand SavePresetsCommand { get; }
    public RelayCommand LoadPresetsCommand { get; }
    public RelayCommand SelectAllCommand { get; }
    public RelayCommand UnselectAllCommand { get; }
    public RelayCommand MoveFileUpCommand { get; }
    public RelayCommand MoveFileDownCommand { get; }
    public RelayCommand ClearFilesCommand { get; }
    public RelayCommand ExportCsvCommand { get; }
    public RelayCommand RenameCommand { get; }
    public RelayCommand UndoLastCommand { get; }
    public RelayCommand OpenHistoryCommand { get; }
    public RelayCommand OpenAboutCommand { get; }

    // --- Propriedades de Pasta, Filtro e Opções Globais ---

    private string _folderPath = string.Empty;
    public string FolderPath
    {
        get => _folderPath;
        set
        {
            if (SetProperty(ref _folderPath, value))
            {
                ReloadFolderCommand.RaiseCanExecuteChanged();
                OpenInExplorerCommand.RaiseCanExecuteChanged();
                ClearFilesCommand.RaiseCanExecuteChanged();
            }
        }
    }

    private string _filterText = "*";
    public string FilterText
    {
        get => _filterText;
        set => SetProperty(ref _filterText, value);
    }

    private bool _includeSubfolders;
    public bool IncludeSubfolders
    {
        get => _includeSubfolders;
        set
        {
            if (SetProperty(ref _includeSubfolders, value))
            {
                _settings.IncludeSubfolders = value;
                _settingsService.Save(_settings);
                OnPropertyChanged(nameof(ShowSubfolderColumn));
                if (_explicitDroppedPaths is not null || !string.IsNullOrWhiteSpace(FolderPath))
                    ReloadCurrentFolder();
            }
        }
    }

    private bool _includeDirectories;
    public bool IncludeDirectories
    {
        get => _includeDirectories;
        set
        {
            if (SetProperty(ref _includeDirectories, value))
            {
                _settings.IncludeDirectories = value;
                _settingsService.Save(_settings);
                if (_explicitDroppedPaths is not null || !string.IsNullOrWhiteSpace(FolderPath))
                    ReloadCurrentFolder();
            }
        }
    }

    public bool ShowSubfolderColumn =>
        IncludeSubfolders || Rows.Any(r => !string.IsNullOrEmpty(r.RelativeSubfolder));

    private bool _protectExtension = true;
    public bool ProtectExtension
    {
        get => _protectExtension;
        set
        {
            if (SetProperty(ref _protectExtension, value))
            {
                _settings.ProtectExtension = value;
                _settingsService.Save(_settings);
                RecalculatePreview();
            }
        }
    }

    private bool _isDarkTheme;
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        private set
        {
            if (SetProperty(ref _isDarkTheme, value))
                OnPropertyChanged(nameof(ThemeButtonLabel));
        }
    }

    public string ThemeButtonLabel => IsDarkTheme ? "☀ Modo Claro" : "🌙 Modo Escuro";

    // --- Seleção na Lista de Regras e na Lista de Arquivos ---

    private RuleListItemViewModel? _selectedRule;
    public RuleListItemViewModel? SelectedRule
    {
        get => _selectedRule;
        set
        {
            if (SetProperty(ref _selectedRule, value))
            {
                MoveRuleUpCommand.RaiseCanExecuteChanged();
                MoveRuleDownCommand.RaiseCanExecuteChanged();
                RemoveRuleCommand.RaiseCanExecuteChanged();
                UpdateRuler();
            }
        }
    }

    private PreviewRowViewModel? _selectedRow;
    public PreviewRowViewModel? SelectedRow
    {
        get => _selectedRow;
        set
        {
            if (SetProperty(ref _selectedRow, value))
            {
                MoveFileUpCommand.RaiseCanExecuteChanged();
                MoveFileDownCommand.RaiseCanExecuteChanged();
                UpdateRuler();
            }
        }
    }

    private int _activeTabIndex;
    public int ActiveTabIndex
    {
        get => _activeTabIndex;
        set => SetProperty(ref _activeTabIndex, value);
    }

    // --- Estado de Edição de Regra ---

    public bool IsEditingRule => _editingRuleId.HasValue;
    public string AddOrUpdateButtonText => IsEditingRule ? "Salvar alteração da regra" : "Adicionar regra";

    private string _editingBannerText = string.Empty;
    public string EditingBannerText
    {
        get => _editingBannerText;
        private set => SetProperty(ref _editingBannerText, value);
    }

    // --- Aba 0: Por posição ---
    private int _posStart = 1;
    public int PosStart { get => _posStart; set => SetProperty(ref _posStart, Math.Max(1, value)); }

    private int _posEnd = 1;
    public int PosEnd { get => _posEnd; set => SetProperty(ref _posEnd, Math.Max(1, value)); }

    private string _posReplaceWith = string.Empty;
    public string PosReplaceWith { get => _posReplaceWith; set => SetProperty(ref _posReplaceWith, value); }

    private bool _posCountFromEnd;
    public bool PosCountFromEnd { get => _posCountFromEnd; set => SetProperty(ref _posCountFromEnd, value); }

    // --- Aba 1: Trocar texto ---
    private string _repSearchText = string.Empty;
    public string RepSearchText
    {
        get => _repSearchText;
        set { if (SetProperty(ref _repSearchText, value)) ValidateLiveRegex(); }
    }

    private string _repReplaceWith = string.Empty;
    public string RepReplaceWith { get => _repReplaceWith; set => SetProperty(ref _repReplaceWith, value); }

    private bool _repCaseSensitive;
    public bool RepCaseSensitive { get => _repCaseSensitive; set => SetProperty(ref _repCaseSensitive, value); }

    private bool _repUseRegex;
    public bool RepUseRegex
    {
        get => _repUseRegex;
        set { if (SetProperty(ref _repUseRegex, value)) ValidateLiveRegex(); }
    }

    private string _repRegexValidationMessage = string.Empty;
    public string RepRegexValidationMessage
    {
        get => _repRegexValidationMessage;
        private set => SetProperty(ref _repRegexValidationMessage, value);
    }

    // --- Aba 2: Inserir ---
    private string _insText = string.Empty;
    public string InsText { get => _insText; set => SetProperty(ref _insText, value); }

    private bool _insAtStart = true;
    public bool InsAtStart { get => _insAtStart; set => SetProperty(ref _insAtStart, value); }

    private bool _insAtEnd;
    public bool InsAtEnd { get => _insAtEnd; set => SetProperty(ref _insAtEnd, value); }

    private bool _insAtPosition;
    public bool InsAtPosition { get => _insAtPosition; set => SetProperty(ref _insAtPosition, value); }

    private int _insPosition = 1;
    public int InsPosition { get => _insPosition; set => SetProperty(ref _insPosition, Math.Max(0, value)); }

    private bool _insCountFromEnd;
    public bool InsCountFromEnd
    {
        get => _insCountFromEnd;
        set
        {
            if (SetProperty(ref _insCountFromEnd, value))
                OnPropertyChanged(nameof(InsPositionOptionLabel));
        }
    }

    public string InsPositionOptionLabel => InsCountFromEnd ? "Antes dos últimos:" : "Após o caractere nº:";

    // --- Aba 3: Espaços ---
    private bool _spaceRemoveAll = true;
    public bool SpaceRemoveAll { get => _spaceRemoveAll; set => SetProperty(ref _spaceRemoveAll, value); }

    private bool _spaceReplace;
    public bool SpaceReplace { get => _spaceReplace; set => SetProperty(ref _spaceReplace, value); }

    private bool _spaceInsertAt;
    public bool SpaceInsertAt { get => _spaceInsertAt; set => SetProperty(ref _spaceInsertAt, value); }

    private bool _spaceRemoveAt;
    public bool SpaceRemoveAt { get => _spaceRemoveAt; set => SetProperty(ref _spaceRemoveAt, value); }

    private string _spaceReplacement = "_";
    public string SpaceReplacement { get => _spaceReplacement; set => SetProperty(ref _spaceReplacement, value); }

    private int _spaceInsertPos = 1;
    public int SpaceInsertPos { get => _spaceInsertPos; set => SetProperty(ref _spaceInsertPos, Math.Max(0, value)); }

    private int _spaceRemovePos = 1;
    public int SpaceRemovePos { get => _spaceRemovePos; set => SetProperty(ref _spaceRemovePos, Math.Max(1, value)); }

    private bool _spaceCountFromEnd;
    public bool SpaceCountFromEnd
    {
        get => _spaceCountFromEnd;
        set
        {
            if (SetProperty(ref _spaceCountFromEnd, value))
            {
                OnPropertyChanged(nameof(SpaceInsertLabel));
                OnPropertyChanged(nameof(SpaceRemoveLabel));
            }
        }
    }

    public string SpaceInsertLabel => SpaceCountFromEnd ? "Inserir espaço antes dos últimos:" : "Inserir espaço após o nº:";
    public string SpaceRemoveLabel => SpaceCountFromEnd ? "Remover espaço na posição (do fim):" : "Remover espaço na posição:";

    // --- Aba 4: Numeração ---
    private int _numStart = 1;
    public int NumStart { get => _numStart; set { if (SetProperty(ref _numStart, value)) UpdateDynamicPreviews(); } }

    private int _numStep = 1;
    public int NumStep { get => _numStep; set { if (SetProperty(ref _numStep, value)) UpdateDynamicPreviews(); } }

    private int _numDigits = 2;
    public int NumDigits { get => _numDigits; set { if (SetProperty(ref _numDigits, Math.Clamp(value, 1, 10))) UpdateDynamicPreviews(); } }

    private string _numPrefix = string.Empty;
    public string NumPrefix { get => _numPrefix; set { if (SetProperty(ref _numPrefix, value)) UpdateDynamicPreviews(); } }

    private string _numSuffix = "_";
    public string NumSuffix { get => _numSuffix; set { if (SetProperty(ref _numSuffix, value)) UpdateDynamicPreviews(); } }

    private bool _numAtStart = true;
    public bool NumAtStart { get => _numAtStart; set => SetProperty(ref _numAtStart, value); }

    private bool _numAtEnd;
    public bool NumAtEnd { get => _numAtEnd; set => SetProperty(ref _numAtEnd, value); }

    private bool _numAtPosition;
    public bool NumAtPosition { get => _numAtPosition; set => SetProperty(ref _numAtPosition, value); }

    private int _numPosition = 1;
    public int NumPosition { get => _numPosition; set => SetProperty(ref _numPosition, Math.Max(0, value)); }

    private bool _numCountFromEnd;
    public bool NumCountFromEnd
    {
        get => _numCountFromEnd;
        set
        {
            if (SetProperty(ref _numCountFromEnd, value))
                OnPropertyChanged(nameof(NumPositionOptionLabel));
        }
    }

    private bool _numResetPerFolder = true;
    public bool NumResetPerFolder { get => _numResetPerFolder; set => SetProperty(ref _numResetPerFolder, value); }

    public string NumPositionOptionLabel => NumCountFromEnd ? "Antes dos últimos:" : "Após o nº:";

    private string _numSamplePreview = string.Empty;
    public string NumSamplePreview { get => _numSamplePreview; private set => SetProperty(ref _numSamplePreview, value); }

    // --- Aba 5: Maiúsculas / Minúsculas ---
    private bool _caseUpper;
    public bool CaseUpper { get => _caseUpper; set => SetProperty(ref _caseUpper, value); }

    private bool _caseLower;
    public bool CaseLower { get => _caseLower; set => SetProperty(ref _caseLower, value); }

    private bool _caseSentence;
    public bool CaseSentence { get => _caseSentence; set => SetProperty(ref _caseSentence, value); }

    private bool _caseTitlePtBr = true;
    public bool CaseTitlePtBr { get => _caseTitlePtBr; set => SetProperty(ref _caseTitlePtBr, value); }

    private bool _caseTitleAll;
    public bool CaseTitleAll { get => _caseTitleAll; set => SetProperty(ref _caseTitleAll, value); }

    // --- Aba 6: Limpeza ---
    private bool _cleanRemoveAccents = true;
    public bool CleanRemoveAccents { get => _cleanRemoveAccents; set => SetProperty(ref _cleanRemoveAccents, value); }

    private bool _cleanCollapseSpaces;
    public bool CleanCollapseSpaces { get => _cleanCollapseSpaces; set => SetProperty(ref _cleanCollapseSpaces, value); }

    private bool _cleanCollapseSeparators;
    public bool CleanCollapseSeparators { get => _cleanCollapseSeparators; set => SetProperty(ref _cleanCollapseSeparators, value); }

    private bool _cleanTrimSpaces;
    public bool CleanTrimSpaces { get => _cleanTrimSpaces; set => SetProperty(ref _cleanTrimSpaces, value); }

    private bool _cleanCopySuffixes;
    public bool CleanCopySuffixes { get => _cleanCopySuffixes; set => SetProperty(ref _cleanCopySuffixes, value); }

    // --- Aba 7: Datas / EXIF ---
    private int _dateSourceIndex;
    public int DateSourceIndex
    {
        get => _dateSourceIndex;
        set
        {
            if (SetProperty(ref _dateSourceIndex, value))
                OnPropertyChanged(nameof(IsExifSourceSelected));
        }
    }

    public bool IsExifSourceSelected => DateSourceIndex == 2;

    private bool _dateFallbackUseModified = true;
    public bool DateFallbackUseModified { get => _dateFallbackUseModified; set => SetProperty(ref _dateFallbackUseModified, value); }

    private string _dateFormat = "yyyy-MM-dd";
    public string DateFormat { get => _dateFormat; set { if (SetProperty(ref _dateFormat, value)) UpdateDynamicPreviews(); } }

    private string _datePrefix = string.Empty;
    public string DatePrefix { get => _datePrefix; set { if (SetProperty(ref _datePrefix, value)) UpdateDynamicPreviews(); } }

    private string _dateSuffix = "_";
    public string DateSuffix { get => _dateSuffix; set { if (SetProperty(ref _dateSuffix, value)) UpdateDynamicPreviews(); } }

    private bool _dateAtStart = true;
    public bool DateAtStart { get => _dateAtStart; set => SetProperty(ref _dateAtStart, value); }

    private bool _dateAtEnd;
    public bool DateAtEnd { get => _dateAtEnd; set => SetProperty(ref _dateAtEnd, value); }

    private bool _dateAtPosition;
    public bool DateAtPosition { get => _dateAtPosition; set => SetProperty(ref _dateAtPosition, value); }

    private int _datePosition = 1;
    public int DatePosition { get => _datePosition; set => SetProperty(ref _datePosition, Math.Max(0, value)); }

    private bool _dateCountFromEnd;
    public bool DateCountFromEnd
    {
        get => _dateCountFromEnd;
        set
        {
            if (SetProperty(ref _dateCountFromEnd, value))
                OnPropertyChanged(nameof(DatePositionOptionLabel));
        }
    }

    public string DatePositionOptionLabel => DateCountFromEnd ? "Antes dos últimos:" : "Após o nº:";

    private string _dateSamplePreview = string.Empty;
    public string DateSamplePreview { get => _dateSamplePreview; private set => SetProperty(ref _dateSamplePreview, value); }

    // --- Aba 8: Extensão ---
    private bool _extToLower = true;
    public bool ExtToLower { get => _extToLower; set => SetProperty(ref _extToLower, value); }

    private bool _extToUpper;
    public bool ExtToUpper { get => _extToUpper; set => SetProperty(ref _extToUpper, value); }

    private bool _extReplace;
    public bool ExtReplace { get => _extReplace; set => SetProperty(ref _extReplace, value); }

    private string _extFrom = ".jpeg";
    public string ExtFrom { get => _extFrom; set => SetProperty(ref _extFrom, value); }

    private string _extTo = ".jpg";
    public string ExtTo { get => _extTo; set => SetProperty(ref _extTo, value); }

    // --- Régua de Posições ---
    private int _rulerModeIndex;
    public int RulerModeIndex
    {
        get => _rulerModeIndex;
        set
        {
            if (SetProperty(ref _rulerModeIndex, value))
                UpdateRuler();
        }
    }

    private string _rulerText = string.Empty;
    public string RulerText { get => _rulerText; private set => SetProperty(ref _rulerText, value); }

    private string _rulerHeaderText = "Régua de posições — clique em um item da lista";
    public string RulerHeaderText { get => _rulerHeaderText; private set => SetProperty(ref _rulerHeaderText, value); }

    private string _rulerSelectionInfo = "Dica: clique ou arraste caracteres na régua para preencher posições automaticamente.";
    public string RulerSelectionInfo { get => _rulerSelectionInfo; private set => SetProperty(ref _rulerSelectionInfo, value); }

    // --- Barra de Status e Execução ---
    private string _statusSummary = "Escolha uma pasta ou arraste arquivos para começar.";
    public string StatusSummary { get => _statusSummary; private set => SetProperty(ref _statusSummary, value); }

    private bool _hasErrors;
    public bool HasErrors { get => _hasErrors; private set => SetProperty(ref _hasErrors, value); }

    private bool _canRename;
    public bool CanRename
    {
        get => _canRename;
        private set
        {
            if (SetProperty(ref _canRename, value))
                RenameCommand.RaiseCanExecuteChanged();
        }
    }

    private bool _canUndoLast;
    public bool CanUndoLast
    {
        get => _canUndoLast;
        private set
        {
            if (SetProperty(ref _canUndoLast, value))
                UndoLastCommand.RaiseCanExecuteChanged();
        }
    }

    private string _undoLastTooltip = "Nenhuma renomeação disponível para desfazer.";
    public string UndoLastTooltip { get => _undoLastTooltip; private set => SetProperty(ref _undoLastTooltip, value); }

    // =========================================================
    // MÉTODOS PÚBLICOS DE INTERAÇÃO
    // =========================================================

    public void InitializeStartup()
    {
        ThemeChangedAction?.Invoke(_settings.Theme);

        if (!string.IsNullOrWhiteSpace(_settings.LastFolder) && Directory.Exists(_settings.LastFolder))
        {
            LoadFolder(_settings.LastFolder!);
        }
    }

    public void LoadFolder(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            return;

        _explicitDroppedPaths = null;
        FolderPath = Path.GetFullPath(path);
        SettingsService.RegisterRecentFolder(_settings, FolderPath);
        _settings.LastFilter = FilterText;
        _settingsService.Save(_settings);

        RecentFolders.Clear();
        foreach (string f in _settings.RecentFolders)
            RecentFolders.Add(f);

        ReloadCurrentFolder();
    }

    public void HandleDroppedPaths(string[] droppedPaths)
    {
        if (droppedPaths is null || droppedPaths.Length == 0)
            return;

        // Se o usuário soltou uma única pasta, abre essa pasta normalmente
        if (droppedPaths.Length == 1 && Directory.Exists(droppedPaths[0]))
        {
            LoadFolder(droppedPaths[0]);
            return;
        }

        // Várias pastas ou seleção mista: guarda o conjunto solto para recarregar corretamente
        _explicitDroppedPaths = droppedPaths;

        int dirCount = droppedPaths.Count(Directory.Exists);
        int fileCount = droppedPaths.Count(File.Exists);

        string? commonParent = droppedPaths
            .Select(p => Path.GetDirectoryName(Path.GetFullPath(p)))
            .Where(d => !string.IsNullOrEmpty(d))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count() == 1
                ? Path.GetDirectoryName(Path.GetFullPath(droppedPaths[0]))
                : null;

        FolderPath = commonParent ?? $"{dirCount + fileCount} itens arrastados";
        ReloadCurrentFolder();
    }

    public void ReloadCurrentFolder()
    {
        _settings.LastFilter = FilterText;
        _settingsService.Save(_settings);

        FolderScanResult scan;
        if (_explicitDroppedPaths is not null)
        {
            scan = FolderScannerService.ScanExplicitPaths(
                _explicitDroppedPaths,
                FilterText,
                IncludeSubfolders,
                IncludeDirectories);
        }
        else
        {
            if (string.IsNullOrWhiteSpace(FolderPath) || !Directory.Exists(FolderPath))
                return;

            scan = FolderScannerService.ScanFolder(
                FolderPath,
                FilterText,
                IncludeSubfolders,
                IncludeDirectories);
        }

        _entries = scan.Entries;
        _allExistingByDir = scan.AllExistingNamesByDirectory;
        _lastSortColumn = null;

        RebuildRowsFromEntries();
    }

    public void SortFilesBy(string columnKey)
    {
        if (_entries.Count == 0)
            return;

        if (_lastSortColumn == columnKey)
            _sortAscending = !_sortAscending;
        else
        {
            _lastSortColumn = columnKey;
            _sortAscending = true;
        }

        Comparison<FileEntry> cmp = columnKey switch
        {
            "OriginalName" => (a, b) => NaturalStringComparer.Instance.Compare(a.OriginalName, b.OriginalName),
            "ModifiedDate" => (a, b) => DateTime.Compare(a.LastWriteTime, b.LastWriteTime),
            "ExifDate" => (a, b) => DateTime.Compare(a.ExifDateTaken ?? a.LastWriteTime, b.ExifDateTaken ?? b.LastWriteTime),
            "SizeBytes" => (a, b) => a.SizeBytes.CompareTo(b.SizeBytes),
            "RelativeSubfolder" => (a, b) =>
            {
                int c = NaturalStringComparer.Instance.Compare(a.RelativeSubfolder, b.RelativeSubfolder);
                return c != 0 ? c : NaturalStringComparer.Instance.Compare(a.OriginalName, b.OriginalName);
            },
            _ => (a, b) => NaturalStringComparer.Instance.Compare(a.OriginalName, b.OriginalName)
        };

        _entries.Sort((a, b) => _sortAscending ? cmp(a, b) : cmp(b, a));
        RebuildRowsFromEntries();
    }

    public void MoveFileRow(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= _entries.Count || toIndex < 0 || toIndex >= _entries.Count || fromIndex == toIndex)
            return;

        var entry = _entries[fromIndex];
        _entries.RemoveAt(fromIndex);
        _entries.Insert(toIndex, entry);

        RebuildRowsFromEntries(selectEntry: entry);
    }

    public void BeginEditRule(RuleListItemViewModel item)
    {
        if (item is null)
            return;

        foreach (var r in Rules)
            r.IsBeingEdited = false;

        _editingRuleId = item.Rule.Id;
        item.IsBeingEdited = true;
        EditingBannerText = $"Editando regra #{item.Index}: {item.Description}";
        OnPropertyChanged(nameof(IsEditingRule));
        OnPropertyChanged(nameof(AddOrUpdateButtonText));
        CancelEditRuleCommand.RaiseCanExecuteChanged();

        LoadRuleIntoEditor(item.Rule);
    }

    /// <summary>
    /// Recebe seleção de intervalo (1-based, da esquerda para direita) feita diretamente na régua
    /// e preenche os campos numéricos da aba ativa.
    /// </summary>
    public void ApplyRulerSelection(int start1Based, int end1Based)
    {
        if (string.IsNullOrEmpty(RulerText))
            return;

        int len = RulerText.Length;
        int a = Math.Clamp(Math.Min(start1Based, end1Based), 1, len);
        int b = Math.Clamp(Math.Max(start1Based, end1Based), 1, len);

        int fromEndA = len - b + 1;
        int fromEndB = len - a + 1;

        switch (ActiveTabIndex)
        {
            case 0: // Por posição
                if (PosCountFromEnd)
                {
                    PosStart = fromEndA;
                    PosEnd = fromEndB;
                    RulerSelectionInfo = $"Selecionado na régua: do {fromEndA}º ao {fromEndB}º (contando do fim).";
                }
                else
                {
                    PosStart = a;
                    PosEnd = b;
                    RulerSelectionInfo = $"Selecionado na régua: do {a}º ao {b}º caractere (\"{RulerText[(a - 1)..b]}\").";
                }
                break;

            case 2: // Inserir
                InsAtStart = false;
                InsAtEnd = false;
                InsAtPosition = true;
                InsPosition = InsCountFromEnd ? len - b : b;
                RulerSelectionInfo = InsCountFromEnd
                    ? $"Inserção ajustada: antes dos últimos {InsPosition} caracteres."
                    : $"Inserção ajustada: após o {InsPosition}º caractere.";
                break;

            case 3: // Espaços
                if (SpaceRemoveAt)
                {
                    SpaceRemovePos = SpaceCountFromEnd ? fromEndB : a;
                    RulerSelectionInfo = $"Remover espaço ajustado para a posição {SpaceRemovePos}.";
                }
                else
                {
                    SpaceRemoveAll = false;
                    SpaceReplace = false;
                    SpaceRemoveAt = false;
                    SpaceInsertAt = true;
                    SpaceInsertPos = SpaceCountFromEnd ? len - b : b;
                    RulerSelectionInfo = $"Inserir espaço ajustado para a posição {SpaceInsertPos}.";
                }
                break;

            case 4: // Numeração
                NumAtStart = false;
                NumAtEnd = false;
                NumAtPosition = true;
                NumPosition = NumCountFromEnd ? len - b : b;
                RulerSelectionInfo = NumCountFromEnd
                    ? $"Numeração ajustada: antes dos últimos {NumPosition} caracteres."
                    : $"Numeração ajustada: após o {NumPosition}º caractere.";
                break;

            case 7: // Datas / EXIF
                DateAtStart = false;
                DateAtEnd = false;
                DateAtPosition = true;
                DatePosition = DateCountFromEnd ? len - b : b;
                RulerSelectionInfo = DateCountFromEnd
                    ? $"Data ajustada: antes dos últimos {DatePosition} caracteres."
                    : $"Data ajustada: após o {DatePosition}º caractere.";
                break;

            default:
                RulerSelectionInfo = $"Trecho na régua: posições {a}–{b} (do fim: {fromEndA}–{fromEndB}) → \"{RulerText[(a - 1)..b]}\".";
                break;
        }
    }

    public void RefreshAfterExternalUndo()
    {
        RefreshUndoState();
        ReloadCurrentFolder();
    }

    // =========================================================
    // LÓGICA INTERNA DE REGRAS E PRÉVIA
    // =========================================================

    private void ChooseFolder()
    {
        string? picked = PickFolderFunc?.Invoke(FolderPath);
        if (!string.IsNullOrWhiteSpace(picked))
            LoadFolder(picked);
    }

    private void OpenCurrentFolderInExplorer()
    {
        if (string.IsNullOrWhiteSpace(FolderPath) || !Directory.Exists(FolderPath))
            return;

        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{FolderPath}\"") { UseShellExecute = true });
        }
        catch { }
    }

    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        _settings.Theme = IsDarkTheme ? "Dark" : "Light";
        _settingsService.Save(_settings);
        ThemeChangedAction?.Invoke(_settings.Theme);
    }

    private RenameRule? BuildRuleFromActiveTab()
    {
        RenameRule rule = ActiveTabIndex switch
        {
            0 => new PositionRule
            {
                StartPosition = PosStart,
                EndPosition = PosEnd,
                ReplaceWith = PosReplaceWith,
                CountFromEnd = PosCountFromEnd
            },
            1 => new ReplaceRule
            {
                SearchText = RepSearchText,
                ReplaceWith = RepReplaceWith,
                CaseSensitive = RepCaseSensitive,
                UseRegex = RepUseRegex
            },
            2 => new InsertRule
            {
                TextToInsert = InsText,
                PositionMode = InsAtStart ? InsertPositionMode.Start : InsAtEnd ? InsertPositionMode.End : InsertPositionMode.AtPosition,
                Position = InsPosition,
                CountFromEnd = InsCountFromEnd
            },
            3 => new SpaceRule
            {
                Action = SpaceRemoveAll ? SpaceAction.RemoveAll : SpaceReplace ? SpaceAction.ReplaceWith : SpaceInsertAt ? SpaceAction.InsertAt : SpaceAction.RemoveAt,
                Replacement = SpaceReplacement,
                Position = SpaceRemoveAt ? SpaceRemovePos : SpaceInsertPos,
                CountFromEnd = SpaceCountFromEnd
            },
            4 => new NumberingRule
            {
                StartNumber = NumStart,
                Step = NumStep,
                Digits = NumDigits,
                Prefix = NumPrefix,
                Suffix = NumSuffix,
                PositionMode = NumAtStart ? InsertPositionMode.Start : NumAtEnd ? InsertPositionMode.End : InsertPositionMode.AtPosition,
                Position = NumPosition,
                CountFromEnd = NumCountFromEnd,
                ResetPerFolder = NumResetPerFolder
            },
            5 => new CaseRule
            {
                Mode = CaseUpper ? CaseMode.Upper : CaseLower ? CaseMode.Lower : CaseSentence ? CaseMode.Sentence : CaseTitlePtBr ? CaseMode.TitlePortuguese : CaseMode.TitleAllWords
            },
            6 => new CleanupRule
            {
                RemoveAccents = CleanRemoveAccents,
                CollapseRepeatedSpaces = CleanCollapseSpaces,
                CollapseRepeatedSeparators = CleanCollapseSeparators,
                TrimSpaces = CleanTrimSpaces,
                RemoveCopySuffixes = CleanCopySuffixes
            },
            7 => new DateMetadataRule
            {
                Source = DateSourceIndex switch
                {
                    1 => DateSource.CreationDate,
                    2 => DateSource.ExifDateTaken,
                    3 => DateSource.CurrentDate,
                    _ => DateSource.ModifiedDate
                },
                ExifFallback = DateFallbackUseModified ? ExifFallbackMode.UseModifiedDate : ExifFallbackMode.SkipFile,
                DateFormat = DateFormat,
                Prefix = DatePrefix,
                Suffix = DateSuffix,
                PositionMode = DateAtStart ? InsertPositionMode.Start : DateAtEnd ? InsertPositionMode.End : InsertPositionMode.AtPosition,
                Position = DatePosition,
                CountFromEnd = DateCountFromEnd
            },
            8 => new ExtensionRule
            {
                Action = ExtToLower ? ExtensionAction.ToLower : ExtToUpper ? ExtensionAction.ToUpper : ExtensionAction.ReplaceExtension,
                FromExtension = ExtFrom,
                ToExtension = ExtTo
            },
            _ => throw new InvalidOperationException("Aba desconhecida.")
        };

        string? error = rule.ValidateConfiguration();
        if (error is not null)
        {
            ShowMessageAction?.Invoke("Regra incompleta ou inválida", error, true);
            return null;
        }

        return rule;
    }

    private void LoadRuleIntoEditor(RenameRule rule)
    {
        switch (rule)
        {
            case PositionRule p:
                ActiveTabIndex = 0;
                PosStart = p.StartPosition;
                PosEnd = p.EndPosition;
                PosReplaceWith = p.ReplaceWith;
                PosCountFromEnd = p.CountFromEnd;
                break;

            case ReplaceRule r:
                ActiveTabIndex = 1;
                RepSearchText = r.SearchText;
                RepReplaceWith = r.ReplaceWith;
                RepCaseSensitive = r.CaseSensitive;
                RepUseRegex = r.UseRegex;
                break;

            case InsertRule ins:
                ActiveTabIndex = 2;
                InsText = ins.TextToInsert;
                InsAtStart = ins.PositionMode == InsertPositionMode.Start;
                InsAtEnd = ins.PositionMode == InsertPositionMode.End;
                InsAtPosition = ins.PositionMode == InsertPositionMode.AtPosition;
                InsPosition = ins.Position;
                InsCountFromEnd = ins.CountFromEnd;
                break;

            case SpaceRule s:
                ActiveTabIndex = 3;
                SpaceRemoveAll = s.Action == SpaceAction.RemoveAll;
                SpaceReplace = s.Action == SpaceAction.ReplaceWith;
                SpaceInsertAt = s.Action == SpaceAction.InsertAt;
                SpaceRemoveAt = s.Action == SpaceAction.RemoveAt;
                SpaceReplacement = s.Replacement;
                if (s.Action == SpaceAction.RemoveAt) SpaceRemovePos = s.Position;
                else SpaceInsertPos = s.Position;
                SpaceCountFromEnd = s.CountFromEnd;
                break;

            case NumberingRule n:
                ActiveTabIndex = 4;
                NumStart = n.StartNumber;
                NumStep = n.Step;
                NumDigits = n.Digits;
                NumPrefix = n.Prefix;
                NumSuffix = n.Suffix;
                NumAtStart = n.PositionMode == InsertPositionMode.Start;
                NumAtEnd = n.PositionMode == InsertPositionMode.End;
                NumAtPosition = n.PositionMode == InsertPositionMode.AtPosition;
                NumPosition = n.Position;
                NumCountFromEnd = n.CountFromEnd;
                NumResetPerFolder = n.ResetPerFolder;
                break;

            case CaseRule c:
                ActiveTabIndex = 5;
                CaseUpper = c.Mode == CaseMode.Upper;
                CaseLower = c.Mode == CaseMode.Lower;
                CaseSentence = c.Mode == CaseMode.Sentence;
                CaseTitlePtBr = c.Mode == CaseMode.TitlePortuguese;
                CaseTitleAll = c.Mode == CaseMode.TitleAllWords;
                break;

            case CleanupRule cl:
                ActiveTabIndex = 6;
                CleanRemoveAccents = cl.RemoveAccents;
                CleanCollapseSpaces = cl.CollapseRepeatedSpaces;
                CleanCollapseSeparators = cl.CollapseRepeatedSeparators;
                CleanTrimSpaces = cl.TrimSpaces;
                CleanCopySuffixes = cl.RemoveCopySuffixes;
                break;

            case DateMetadataRule d:
                ActiveTabIndex = 7;
                DateSourceIndex = d.Source switch
                {
                    DateSource.CreationDate => 1,
                    DateSource.ExifDateTaken => 2,
                    DateSource.CurrentDate => 3,
                    _ => 0
                };
                DateFallbackUseModified = d.ExifFallback == ExifFallbackMode.UseModifiedDate;
                DateFormat = d.DateFormat;
                DatePrefix = d.Prefix;
                DateSuffix = d.Suffix;
                DateAtStart = d.PositionMode == InsertPositionMode.Start;
                DateAtEnd = d.PositionMode == InsertPositionMode.End;
                DateAtPosition = d.PositionMode == InsertPositionMode.AtPosition;
                DatePosition = d.Position;
                DateCountFromEnd = d.CountFromEnd;
                break;

            case ExtensionRule e:
                ActiveTabIndex = 8;
                ExtToLower = e.Action == ExtensionAction.ToLower;
                ExtToUpper = e.Action == ExtensionAction.ToUpper;
                ExtReplace = e.Action == ExtensionAction.ReplaceExtension;
                ExtFrom = e.FromExtension;
                ExtTo = e.ToExtension;
                break;
        }
    }

    private void AddOrUpdateRule()
    {
        var built = BuildRuleFromActiveTab();
        if (built is null)
            return;

        if (_editingRuleId.HasValue)
        {
            var existing = Rules.FirstOrDefault(r => r.Rule.Id == _editingRuleId.Value);
            if (existing is not null)
            {
                built.Id = existing.Rule.Id;
                built.IsEnabled = existing.Rule.IsEnabled;
                existing.ReplaceRule(built);
                SelectedRule = existing;
            }
            CancelEditRule();
        }
        else
        {
            var vm = new RuleListItemViewModel(built, Rules.Count + 1, RecalculatePreview);
            Rules.Add(vm);
            SelectedRule = vm;
        }

        RefreshRuleCommands();
        RecalculatePreview();
    }

    private void CancelEditRule()
    {
        _editingRuleId = null;
        EditingBannerText = string.Empty;
        foreach (var r in Rules)
            r.IsBeingEdited = false;

        OnPropertyChanged(nameof(IsEditingRule));
        OnPropertyChanged(nameof(AddOrUpdateButtonText));
        CancelEditRuleCommand.RaiseCanExecuteChanged();
    }

    private void MoveRuleUp()
    {
        if (SelectedRule is null) return;
        int idx = Rules.IndexOf(SelectedRule);
        if (idx <= 0) return;

        var item = SelectedRule;
        Rules.Move(idx, idx - 1);
        ReindexRules();
        SelectedRule = item;
        RefreshRuleCommands();
        RecalculatePreview();
    }

    private void MoveRuleDown()
    {
        if (SelectedRule is null) return;
        int idx = Rules.IndexOf(SelectedRule);
        if (idx < 0 || idx >= Rules.Count - 1) return;

        var item = SelectedRule;
        Rules.Move(idx, idx + 1);
        ReindexRules();
        SelectedRule = item;
        RefreshRuleCommands();
        RecalculatePreview();
    }

    private void RemoveSelectedRule()
    {
        if (SelectedRule is null) return;
        if (_editingRuleId == SelectedRule.Rule.Id)
            CancelEditRule();

        int idx = Rules.IndexOf(SelectedRule);
        Rules.RemoveAt(idx);
        ReindexRules();
        if (Rules.Count > 0)
            SelectedRule = Rules[Math.Min(idx, Rules.Count - 1)];

        RefreshRuleCommands();
        RecalculatePreview();
    }

    private void ClearRules()
    {
        CancelEditRule();
        Rules.Clear();
        SelectedRule = null;
        RulerSelectionInfo = "Dica: clique ou arraste caracteres na régua para preencher posições automaticamente.";
        RefreshRuleCommands();
        RecalculatePreview();
    }

    private void ReindexRules()
    {
        for (int i = 0; i < Rules.Count; i++)
            Rules[i].Index = i + 1;
    }

    private void RefreshRuleCommands()
    {
        MoveRuleUpCommand.RaiseCanExecuteChanged();
        MoveRuleDownCommand.RaiseCanExecuteChanged();
        RemoveRuleCommand.RaiseCanExecuteChanged();
        ClearRulesCommand.RaiseCanExecuteChanged();
        SavePresetsCommand.RaiseCanExecuteChanged();
    }

    private void SavePresets()
    {
        string defaultDir = RulePresetService.GetDefaultPresetsDirectory();
        string? path = PickSaveFileFunc?.Invoke(
            "Salvar conjunto de regras",
            "Conjunto de regras (*.regras)|*.regras",
            defaultDir);

        if (string.IsNullOrWhiteSpace(path))
            return;

        try
        {
            RulePresetService.Save(path, ProtectExtension, Rules.Select(r => r.Rule));
            ShowMessageAction?.Invoke("Conjunto salvo", $"Regras salvas com sucesso em:\n{path}", false);
        }
        catch (Exception ex)
        {
            ShowMessageAction?.Invoke("Erro ao salvar regras", ex.Message, true);
        }
    }

    private void LoadPresets()
    {
        string defaultDir = RulePresetService.GetDefaultPresetsDirectory();
        string? path = PickOpenFileFunc?.Invoke(
            "Carregar conjunto de regras",
            "Conjunto de regras (*.regras)|*.regras|Todos os arquivos (*.*)|*.*",
            defaultDir);

        if (string.IsNullOrWhiteSpace(path))
            return;

        try
        {
            var preset = RulePresetService.Load(path);
            if (preset.Rules.Count == 0)
            {
                ShowMessageAction?.Invoke("Arquivo sem regras", "O arquivo selecionado não contém regras válidas.", true);
                return;
            }

            bool replace = true;
            if (Rules.Count > 0)
            {
                var choice = AskYesNoCancelFunc?.Invoke(
                    "Carregar conjunto de regras",
                    "Já existem regras na lista.\n\nSim = substituir as regras atuais\nNão = acrescentar no final da lista\nCancelar = não fazer nada")
                    ?? YesNoCancelChoice.Cancel;

                if (choice == YesNoCancelChoice.Cancel)
                    return;

                replace = choice == YesNoCancelChoice.Yes;
            }

            if (replace)
            {
                CancelEditRule();
                Rules.Clear();
                ProtectExtension = preset.ProtectExtension;
            }

            foreach (var r in preset.Rules)
            {
                Rules.Add(new RuleListItemViewModel(r, Rules.Count + 1, RecalculatePreview));
            }

            ReindexRules();
            RefreshRuleCommands();
            RecalculatePreview();
        }
        catch (Exception ex)
        {
            ShowMessageAction?.Invoke("Erro ao carregar regras", $"Não foi possível ler o arquivo:\n{ex.Message}", true);
        }
    }

    private void SetAllIncluded(bool included)
    {
        _isBatchUpdating = true;
        foreach (var row in Rows)
            row.IsIncluded = included;
        _isBatchUpdating = false;
        RecalculatePreview();
    }

    private void MoveFileUp()
    {
        if (SelectedRow is null) return;
        int idx = Rows.IndexOf(SelectedRow);
        if (idx > 0) MoveFileRow(idx, idx - 1);
    }

    private void MoveFileDown()
    {
        if (SelectedRow is null) return;
        int idx = Rows.IndexOf(SelectedRow);
        if (idx >= 0 && idx < Rows.Count - 1) MoveFileRow(idx, idx + 1);
    }

    private void ClearFiles()
    {
        _explicitDroppedPaths = null;
        _entries.Clear();
        _allExistingByDir.Clear();
        _lastSortColumn = null;
        FolderPath = string.Empty;
        Rows.Clear();
        SelectedRow = null;
        RulerSelectionInfo = "Dica: clique ou arraste caracteres na régua para preencher posições automaticamente.";

        OnPropertyChanged(nameof(ShowSubfolderColumn));
        ReloadFolderCommand.RaiseCanExecuteChanged();
        SelectAllCommand.RaiseCanExecuteChanged();
        UnselectAllCommand.RaiseCanExecuteChanged();
        ClearFilesCommand.RaiseCanExecuteChanged();
        ExportCsvCommand.RaiseCanExecuteChanged();
        MoveFileUpCommand.RaiseCanExecuteChanged();
        MoveFileDownCommand.RaiseCanExecuteChanged();

        UpdateRuler();
        UpdateStatusBar();
    }

    private void RebuildRowsFromEntries(FileEntry? selectEntry = null)
    {
        string? prevSelectedPath = selectEntry?.FullPath ?? SelectedRow?.Entry.FullPath;

        var rules = Rules.Select(r => r.Rule).ToList();
        var previews = RenamePipeline.BuildPreview(_entries, rules, ProtectExtension, _allExistingByDir);

        Rows.Clear();
        PreviewRowViewModel? toSelect = null;

        foreach (var p in previews)
        {
            var vm = new PreviewRowViewModel(p, OnRowIncludeToggled);
            Rows.Add(vm);
            if (prevSelectedPath is not null &&
                string.Equals(p.Entry.FullPath, prevSelectedPath, StringComparison.OrdinalIgnoreCase))
            {
                toSelect = vm;
            }
        }

        SelectedRow = toSelect ?? Rows.FirstOrDefault();

        OnPropertyChanged(nameof(ShowSubfolderColumn));
        ReloadFolderCommand.RaiseCanExecuteChanged();
        SelectAllCommand.RaiseCanExecuteChanged();
        UnselectAllCommand.RaiseCanExecuteChanged();
        ClearFilesCommand.RaiseCanExecuteChanged();
        ExportCsvCommand.RaiseCanExecuteChanged();
        MoveFileUpCommand.RaiseCanExecuteChanged();
        MoveFileDownCommand.RaiseCanExecuteChanged();

        UpdateRuler();
        UpdateStatusBar();
    }

    private void OnRowIncludeToggled()
    {
        if (!_isBatchUpdating)
            RecalculatePreview();
    }

    public void RecalculatePreview()
    {
        var rules = Rules.Select(r => r.Rule).ToList();
        var previews = RenamePipeline.BuildPreview(_entries, rules, ProtectExtension, _allExistingByDir);

        for (int i = 0; i < Rows.Count && i < previews.Count; i++)
            Rows[i].UpdatePreview(previews[i]);

        UpdateRuler();
        UpdateStatusBar();
    }

    private void UpdateRuler()
    {
        if (SelectedRow is null)
        {
            RulerText = string.Empty;
            RulerHeaderText = "Régua de posições — clique em um item da lista";
            return;
        }

        var entry = SelectedRow.Entry;
        var rules = Rules.Select(r => r.Rule).ToList();
        string extNote = ProtectExtension && !entry.IsDirectory ? "sem a extensão" : "nome completo";

        if (RulerModeIndex == 0 || rules.Count == 0)
        {
            var (baseName, _) = FileEntry.SplitName(entry.OriginalName, entry.IsDirectory);
            RulerText = ProtectExtension && !entry.IsDirectory ? baseName : entry.OriginalName;
            RulerHeaderText = $"Régua de posições — nome original ({extNote})";
            return;
        }

        // Calcula índices sequenciais reais (global e dentro da própria pasta) do item selecionado
        int seqIdx = 0;
        int folderSeqIdx = 0;
        for (int i = 0; i < Rows.Count; i++)
        {
            if (Rows[i] == SelectedRow) break;
            if (Rows[i].IsIncluded)
            {
                seqIdx++;
                if (string.Equals(Rows[i].Entry.DirectoryPath, entry.DirectoryPath, StringComparison.OrdinalIgnoreCase))
                    folderSeqIdx++;
            }
        }

        if (RulerModeIndex == 2 && SelectedRule is not null)
        {
            int upTo = Rules.IndexOf(SelectedRule) + 1;
            var (_, rulerTarget) = RenamePipeline.ApplyToEntry(entry, rules, ProtectExtension, seqIdx, DateTime.Now, upTo, folderSeqIdx);
            RulerText = rulerTarget;
            RulerHeaderText = $"Régua de posições — após a regra #{upTo} ({extNote})";
        }
        else
        {
            var (_, rulerTarget) = RenamePipeline.ApplyToEntry(entry, rules, ProtectExtension, seqIdx, DateTime.Now, folderSequenceIndex: folderSeqIdx);
            RulerText = rulerTarget;
            RulerHeaderText = $"Régua de posições — após todas as regras ativas ({extNote})";
        }
    }

    private void UpdateStatusBar()
    {
        if (Rows.Count == 0)
        {
            HasErrors = false;
            CanRename = false;
            StatusSummary = string.IsNullOrWhiteSpace(FolderPath)
                ? "Escolha uma pasta ou arraste arquivos para começar."
                : "Nenhum item encontrado para o filtro atual.";
            return;
        }

        int total = Rows.Count;
        int willRename = Rows.Count(r => r.Status is PreviewStatus.WillRename or PreviewStatus.Warning);
        int errors = Rows.Count(r => r.Status == PreviewStatus.Error);
        int warnings = Rows.Count(r => r.Status == PreviewStatus.Warning);

        HasErrors = errors > 0;
        CanRename = errors == 0 && willRename > 0;

        var parts = new List<string>
        {
            $"{total} {(total == 1 ? "item listado" : "itens listados")}",
            $"{willRename} {(willRename == 1 ? "será renomeado" : "serão renomeados")}"
        };

        if (warnings > 0)
            parts.Add($"{warnings} aviso(s)");

        if (errors > 0)
            parts.Add($"{errors} problema(s) em vermelho — passe o mouse para ver");

        StatusSummary = string.Join("  •  ", parts);
    }

    private void ExecuteRename()
    {
        var previewItems = Rows.Select(r => r.Preview).ToList();
        int count = previewItems.Count(p => p.Entry.IsIncluded && p.HasChange && p.Status is PreviewStatus.WillRename or PreviewStatus.Warning);
        if (count == 0)
            return;

        bool confirmed = ConfirmActionFunc?.Invoke(
            "Confirmar renomeação",
            $"Renomear {count} {(count == 1 ? "item" : "itens")}?\n\nA operação é feita em duas etapas com reversão automática em caso de erro e ficará registrada no histórico.")
            ?? false;

        if (!confirmed)
            return;

        var result = TwoPhaseRenamer.Execute(previewItems, FolderPath);
        if (!result.Success)
        {
            string rollbackMsg = result.RollbackAttempted
                ? (result.RollbackSucceeded
                    ? "\n\nTodas as alterações parciais foram desfeitas automaticamente. Nenhum arquivo foi alterado."
                    : "\n\nAtenção: não foi possível reverter todos os arquivos automaticamente.")
                : string.Empty;

            ShowMessageAction?.Invoke("Erro ao renomear", $"{result.ErrorMessage}{rollbackMsg}", true);
            ReloadCurrentFolder();
            return;
        }

        if (result.HistoryRecord is not null)
            _historyService.SaveRecord(result.HistoryRecord);

        RefreshUndoState();
        ReloadCurrentFolder();
        ShowMessageAction?.Invoke(
            "Renomeação concluída",
            $"{result.RenamedCount} {(result.RenamedCount == 1 ? "item renomeado" : "itens renomeados")} com sucesso.",
            false);
    }

    private void UndoLastBatch()
    {
        RefreshUndoState();
        if (_latestUndoable is null)
            return;

        bool confirmed = ConfirmActionFunc?.Invoke(
            "Desfazer última renomeação",
            $"Desfazer o lote de {_latestUndoable.ExecutedAt:dd/MM/yyyy HH:mm} ({_latestUndoable.ItemCount} itens em \"{_latestUndoable.RootFolder}\")?")
            ?? false;

        if (!confirmed)
            return;

        var result = TwoPhaseRenamer.Undo(_latestUndoable);
        if (!result.Success)
        {
            ShowMessageAction?.Invoke("Não foi possível desfazer", result.ErrorMessage ?? "Erro desconhecido.", true);
            return;
        }

        _historyService.MarkAsUndone(_latestUndoable.Id);
        RefreshUndoState();
        ReloadCurrentFolder();

        ShowMessageAction?.Invoke(
            "Renomeação desfeita",
            $"{result.RenamedCount} {(result.RenamedCount == 1 ? "item voltou" : "itens voltaram")} ao nome anterior.",
            false);
    }

    private void RefreshUndoState()
    {
        _latestUndoable = _historyService.GetLatestUndoable();
        CanUndoLast = _latestUndoable is not null;
        UndoLastTooltip = _latestUndoable is null
            ? "Nenhuma renomeação pendente no histórico para desfazer."
            : $"Desfazer lote de {_latestUndoable.ExecutedAt:dd/MM/yyyy HH:mm} ({_latestUndoable.ItemCount} itens)";
    }

    private void ExportCsv()
    {
        string defaultDir = !string.IsNullOrWhiteSpace(FolderPath) && Directory.Exists(FolderPath)
            ? FolderPath
            : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        string? path = PickSaveFileFunc?.Invoke(
            "Exportar relatório Antes → Depois (CSV)",
            "Planilha CSV (*.csv)|*.csv",
            defaultDir);

        if (string.IsNullOrWhiteSpace(path))
            return;

        try
        {
            CsvExportService.ExportPreview(path, Rows.Select(r => r.Preview));
            ShowMessageAction?.Invoke("Relatório exportado", $"Arquivo CSV salvo em:\n{path}", false);
        }
        catch (Exception ex)
        {
            ShowMessageAction?.Invoke("Erro ao exportar CSV", ex.Message, true);
        }
    }

    private void ValidateLiveRegex()
    {
        if (!RepUseRegex || string.IsNullOrEmpty(RepSearchText))
        {
            RepRegexValidationMessage = string.Empty;
            return;
        }

        try
        {
            _ = new Regex(RepSearchText, RegexOptions.None, TimeSpan.FromMilliseconds(100));
            RepRegexValidationMessage = string.Empty;
        }
        catch (ArgumentException ex)
        {
            RepRegexValidationMessage = $"Regex inválida: {ex.Message}";
        }
    }

    private void UpdateDynamicPreviews()
    {
        var numPreview = new NumberingRule
        {
            StartNumber = NumStart,
            Step = NumStep == 0 ? 1 : NumStep,
            Digits = NumDigits,
            Prefix = NumPrefix,
            Suffix = NumSuffix
        };
        NumSamplePreview = $"Ex.: {numPreview.FormatSample(3)}";

        try
        {
            string formatted = DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture);
            DateSamplePreview = $"Ex.: {DatePrefix}{formatted}{DateSuffix}Arquivo.jpg";
        }
        catch
        {
            DateSamplePreview = "Formato inválido (use yyyy, MM, dd, HH, mm...)";
        }
    }
}
