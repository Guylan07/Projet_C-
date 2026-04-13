using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using SteganographyApp.ViewModels;

namespace SteganographyApp.Views;

public partial class DecodePageView : UserControl
{
    public DecodePageView()
    {
        InitializeComponent();
    }

    private async void OnPickImage(object sender, RoutedEventArgs e)
    {
        if (DataContext is not DecodePageViewModel vm) return;

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Sélectionner une image encodée",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Images PNG / BMP")
                {
                    Patterns = ["*.png", "*.bmp"]
                }
            ]
        });

        if (files.Count > 0)
            vm.ImagePath = files[0].Path.LocalPath;
    }
}
