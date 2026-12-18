// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using RenamerStudio.Core.Rules;

namespace RenamerStudio.App.ViewModels;

public sealed class RuleListItemViewModel : ViewModelBase
{
    private readonly Action _onToggled;
    private int _index;
    private bool _isBeingEdited;

    public RuleListItemViewModel(RenameRule rule, int index, Action onToggled)
    {
        Rule = rule;
        _index = index;
        _onToggled = onToggled;
    }

    public RenameRule Rule { get; private set; }

    public int Index
    {
        get => _index;
        set
        {
            if (SetProperty(ref _index, value))
                OnPropertyChanged(nameof(NumberLabel));
        }
    }

    public string NumberLabel => $"{Index}.";

    public bool IsEnabled
    {
        get => Rule.IsEnabled;
        set
        {
            if (Rule.IsEnabled == value) return;
            Rule.IsEnabled = value;
            OnPropertyChanged();
            _onToggled();
        }
    }

    public bool IsBeingEdited
    {
        get => _isBeingEdited;
        set => SetProperty(ref _isBeingEdited, value);
    }

    public string Description => Rule.Description;

    public void ReplaceRule(RenameRule updated)
    {
        Rule = updated;
        OnPropertyChanged(nameof(Rule));
        OnPropertyChanged(nameof(IsEnabled));
        OnPropertyChanged(nameof(Description));
    }
}
