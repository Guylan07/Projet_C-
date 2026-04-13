using System;
using System.IO;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SteganographyApp.Models;

namespace SteganographyApp.ViewModels;

public partial class DecodePageViewModel : ViewModelBase
{
    private readonly SteganographyService _service = new();
    private Bitmap? _previewBitmap;

    [ObservableProperty]
    private string? _imagePath;

    [ObservableProperty]
    private string _decodedMessage = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isSuccess;

    [ObservableProperty]
    private bool _hasStatus;

    public Bitmap? PreviewImage => _previewBitmap;

    partial void OnImagePathChanged(string? value)
    {
        _previewBitmap?.Dispose();
        _previewBitmap = null;

        if (!string.IsNullOrEmpty(value) && File.Exists(value))
        {
            try { _previewBitmap = new Bitmap(value); }
            catch { /* image non valide */ }
        }

        OnPropertyChanged(nameof(PreviewImage));
        DecodedMessage = string.Empty;
        HasStatus = false;
    }

    [RelayCommand]
    private void Decode()
    {
        HasStatus = false;
        DecodedMessage = string.Empty;

        if (string.IsNullOrEmpty(ImagePath) || !File.Exists(ImagePath))
        {
            StatusMessage = "Veuillez sélectionner une image valide.";
            IsSuccess = false;
            HasStatus = true;
            return;
        }

        try
        {
            DecodedMessage = _service.Decode(ImagePath);
            StatusMessage = "Message décodé avec succès !";
            IsSuccess = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur : {ex.Message}";
            IsSuccess = false;
        }

        HasStatus = true;
    }
}
