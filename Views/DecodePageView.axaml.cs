using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using SteganographyApp.ViewModels;
using System;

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

    private async void CopyToClipboard_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not DecodePageViewModel vm || string.IsNullOrEmpty(vm.DecodedMessage)) 
            return;

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel?.Clipboard is IClipboard clipboard)
        {
            await clipboard.SetTextAsync(vm.DecodedMessage);
        }
    }
}