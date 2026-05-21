using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SteganographyApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly HomePageViewModel _homePage = new();
    private readonly EncodePageViewModel _encodePage = new();
    private readonly DecodePageViewModel _decodePage = new();
    private readonly SettingsPageViewModel _settingsPage = new();

    [ObservableProperty]
    private ViewModelBase _currentPage;

    [ObservableProperty]
    private string _activeNav = "home";

    public MainWindowViewModel()
    {
        _currentPage = _homePage;
    }

    public bool IsHomeActive     => ActiveNav == "home";
    public bool IsEncodeActive   => ActiveNav == "encode";
    public bool IsDecodeActive   => ActiveNav == "decode";
    public bool IsSettingsActive => ActiveNav == "settings";

    partial void OnActiveNavChanged(string value)
    {
        OnPropertyChanged(nameof(IsHomeActive));
        OnPropertyChanged(nameof(IsEncodeActive));
        OnPropertyChanged(nameof(IsDecodeActive));
        OnPropertyChanged(nameof(IsSettingsActive));
    }

    [RelayCommand]
    private void NavigateTo(string page)
    {
        ActiveNav = page;
        CurrentPage = page switch
        {
            "encode"   => _encodePage,
            "decode"   => _decodePage,
            "settings" => _settingsPage,
            _          => _homePage,
        };
    }
}