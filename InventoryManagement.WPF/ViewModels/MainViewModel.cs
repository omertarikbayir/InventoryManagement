using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventoryManagement.Core.Models;
using System.Collections.ObjectModel;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing;

namespace InventoryManagement.WPF.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Product> products = new();

    [ObservableProperty]
    private string searchTerm = string.Empty;

    public MainViewModel()
    {
        // Seed data simulation for demo
        Products.Add(new Product { Id = 1, NameTr = "Laptop", NameEn = "Laptop", Barcode = "123456", StockQuantity = 15, ReorderLevel = 5 });
    }

    [RelayCommand]
    private void ScanBarcode()
    {
        try
        {
            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (videoDevices.Count == 0) return;

            var videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
            videoSource.NewFrame += (s, e) =>
            {
                var reader = new BarcodeReader();
                var result = reader.Decode(e.Frame);
                if (result != null)
                {
                    // Process barcode result
                    videoSource.SignalToStop();
                }
            };
            videoSource.Start();
        }
        catch (Exception ex)
        {
            // Log and notify
        }
    }

    [RelayCommand]
    private void CheckStockAlerts()
    {
        // Filter low stock with bilingual messaging
    }
}
