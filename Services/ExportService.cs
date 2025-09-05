using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IsoDrawn.Services
{
    public static class ExportService
    {
        public static void ExportToPng(FrameworkElement element, string path, double dpi = 96)
        {
            var size = new Size(element.ActualWidth, element.ActualHeight);
            if (size.Width < 1 || size.Height < 1) return;

            var rtb = new RenderTargetBitmap((int)(size.Width * dpi / 96.0),
                                             (int)(size.Height * dpi / 96.0),
                                             dpi, dpi, PixelFormats.Pbgra32);

            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                var vb = new VisualBrush(element);
                dc.DrawRectangle(vb, null, new Rect(new Point(), size));
            }
            rtb.Render(dv);

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            using var fs = File.Create(path);
            encoder.Save(fs);
        }
    }
}
