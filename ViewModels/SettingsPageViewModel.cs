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
}
