using Avalonia;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SteganographyApp.Models;

public partial class AppSettings : ObservableObject
{
    private static AppSettings? _instance;
    public static AppSettings Instance => _instance ??= new AppSettings();

    [ObservableProperty]
    private bool _darkMode = true;

    [ObservableProperty]
    private bool _saveNextToSource = true;

    [ObservableProperty]
    private string _defaultOutputSuffix = "_encoded";

    private AppSettings() { }

    partial void OnDarkModeChanged(bool value)
    {
        if (Application.Current != null)
        {
            Application.Current.RequestedThemeVariant = value ? ThemeVariant.Dark : ThemeVariant.Light;
        }
    }
}