using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using SteganographyApp.ViewModels;

namespace SteganographyApp.Views;

public partial class EncodePageView : UserControl
{
    public EncodePageView()
    {
        InitializeComponent();
    }

    private async void OnPickInputImage(object sender, RoutedEventArgs e)
    {
        if (DataContext is not EncodePageViewModel vm) return;

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Sélectionner une image",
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
            vm.InputImagePath = files[0].Path.LocalPath;
    }

    private async void OnPickOutputFile(object sender, RoutedEventArgs e)
    {
        if (DataContext is not EncodePageViewModel vm) return;

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null) return;

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Enregistrer l'image encodée",
            SuggestedFileName = "image_encoded.png",
            DefaultExtension = "png",
            FileTypeChoices =
            [
                new FilePickerFileType("PNG") { Patterns = ["*.png"] }
            ]
        });

        if (file is not null)
            vm.OutputImagePath = file.Path.LocalPath;
    }
}
