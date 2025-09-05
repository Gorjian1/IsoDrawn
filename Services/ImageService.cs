using Microsoft.Win32;
using SkiaSharp;
using System.IO;

namespace IsoDrawn.Services;

public static class ImageService
{
    public static SKBitmap? PickAndLoadBitmap()
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp",
            Title = "Выберите изображение подложки"
        };
        if (dlg.ShowDialog() != true) return null;

        using var fs = File.OpenRead(dlg.FileName);
        var bmp = SKBitmap.Decode(fs);
        return bmp;
    }
}
