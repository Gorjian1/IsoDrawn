using Microsoft.Win32;
using IsoDrawn.Models;
using System.Globalization;
using System.IO;

namespace IsoDrawn.Services;

public static class PointFileService
{
    // CSV формат: X,Y,Value (заголовок можно, разделитель , или ; )
    public static (List<PointData> points, string fileName)? PickAndLoadCsv()
    {
        var dlg = new OpenFileDialog
        {
            Filter = "CSV|*.csv;*.txt",
            Title = "Выберите файл точек (CSV)"
        };
        if (dlg.ShowDialog() != true) return null;

        var points = new List<PointData>();
        var lines = File.ReadAllLines(dlg.FileName);
        var ci = CultureInfo.InvariantCulture;

        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (line.StartsWith("#")) continue;
            // пропускаем заголовок
            if (line.ToLower().Contains("x") && line.ToLower().Contains("y") && line.ToLower().Contains("value"))
                continue;

            var parts = line.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3) continue;

            if (double.TryParse(parts[0], NumberStyles.Any, ci, out var x) &&
                double.TryParse(parts[1], NumberStyles.Any, ci, out var y) &&
                double.TryParse(parts[2], NumberStyles.Any, ci, out var v))
            {
                points.Add(new PointData { X = x, Y = y, Value = v });
            }
        }

        return (points, Path.GetFileName(dlg.FileName));
    }
}
