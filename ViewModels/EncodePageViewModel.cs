using System;
using System.IO;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SteganographyApp.Models;

namespace SteganographyApp.ViewModels;

public partial class EncodePageViewModel : ViewModelBase
{
    private readonly SteganographyService _service = new();
    private Bitmap? _previewBitmap;

    [ObservableProperty]
    private string? _inputImagePath;

    [ObservableProperty]
    private string? _outputImagePath;

    [ObservableProperty]
    private string _message = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isSuccess;

    [ObservableProperty]
    private bool _hasStatus;

    [ObservableProperty]
    private int _imageCapacity;

    public Bitmap? PreviewImage => _previewBitmap;

    public string CapacityLabel => $"{ImageCapacity} octets disponibles";

    partial void OnImageCapacityChanged(int value)
    {
        OnPropertyChanged(nameof(CapacityLabel));
    }

    partial void OnInputImagePathChanged(string? value)
    {
        _previewBitmap?.Dispose();
        _previewBitmap = null;
        ImageCapacity = 0;

        if (!string.IsNullOrEmpty(value) && File.Exists(value))
        {
            try
            {
                _previewBitmap = new Bitmap(value);
                ImageCapacity = SteganographyService.GetCapacity(value);
            }
            catch { /* image non valide */ }
        }

        OnPropertyChanged(nameof(PreviewImage));

        if (!string.IsNullOrEmpty(value))
        {
            var dir = Path.GetDirectoryName(value) ?? string.Empty;
            var name = Path.GetFileNameWithoutExtension(value);
            OutputImagePath = Path.Combine(dir, name + "_encoded.png");
        }
    }

    [RelayCommand]
    private void Encode()
    {
        HasStatus = false;

        if (string.IsNullOrEmpty(InputImagePath) || !File.Exists(InputImagePath))
        {
            StatusMessage = "Veuillez sélectionner une image source valide.";
            IsSuccess = false;
            HasStatus = true;
            return;
        }
        if (string.IsNullOrEmpty(Message))
        {
            StatusMessage = "Veuillez entrer un message à cacher.";
            IsSuccess = false;
            HasStatus = true;
            return;
        }
        if (string.IsNullOrEmpty(OutputImagePath))
        {
            StatusMessage = "Veuillez choisir un chemin de sauvegarde.";
            IsSuccess = false;
            HasStatus = true;
            return;
        }

        try
        {
            _service.Encode(InputImagePath, Message, OutputImagePath);
            StatusMessage = $"Message encodé avec succès dans : {Path.GetFileName(OutputImagePath)}";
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