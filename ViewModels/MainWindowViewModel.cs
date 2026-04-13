using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SteganographyApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage;

    [ObservableProperty]
    private string _activeNav = "home";

    public MainWindowViewModel()
    {
        _currentPage = new HomePageViewModel();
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
            "encode"   => new EncodePageViewModel(),
            "decode"   => new DecodePageViewModel(),
            "settings" => new SettingsPageViewModel(),
            _          => new HomePageViewModel(),
        };
    }
}
