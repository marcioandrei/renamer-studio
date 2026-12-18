// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Windows;

namespace RenamerStudio.App.Views;

public sealed partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
}
