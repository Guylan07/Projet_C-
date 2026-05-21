using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using SteganographyApp.ViewModels;
using SteganographyApp.Views;

namespace SteganographyApp;

public partial class App : Application
{
    public static ThemeVariant CurrentTheme { get; set; } = ThemeVariant.Dark;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    public static void SetTheme(ThemeVariant theme)
    {
        CurrentTheme = theme;
        if (Current != null)
        {
            Current.RequestedThemeVariant = theme;
        }
    }
}