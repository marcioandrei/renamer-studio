// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Windows;
using RenamerStudio.App.Views;

namespace RenamerStudio.App;

public partial class App : Application
{
    public static string CurrentTheme { get; private set; } = "Light";

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainWindow = new MainWindow();
        MainWindow = mainWindow;
        mainWindow.Show();
    }

    public static void ApplyTheme(string themeName)
    {
        string normalized = string.Equals(themeName, "Dark", StringComparison.OrdinalIgnoreCase) ? "Dark" : "Light";
        CurrentTheme = normalized;

        var merged = Current.Resources.MergedDictionaries;
        if (merged.Count == 0)
            return;

        var newTheme = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/RenamerStudio;component/Themes/{normalized}Theme.xaml", UriKind.Absolute)
        };

        merged[0] = newTheme;
    }
}
