using Avalonia;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SteganographyApp.ViewModels;

public partial class SettingsPageViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool _darkMode = true;

    [ObservableProperty]
    private bool _saveNextToSource = false;

    [ObservableProperty]
    private string _defaultOutputSuffix = "_encoded";

    partial void OnDarkModeChanged(bool value)
    {
        if (Application.Current != null)
        {
            Application.Current.RequestedThemeVariant = value ? ThemeVariant.Dark : ThemeVariant.Light;
        }
    }
}