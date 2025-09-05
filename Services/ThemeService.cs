using System.Linq;
using System.Windows;

namespace IsoDrawn.Services
{
    public static class ThemeService
    {
        private const string LightPack = "pack://application:,,,/Themes/Light.xaml";
        private const string DarkPack = "pack://application:,,,/Themes/Dark.xaml";

        public static void SetDarkTheme(bool dark)
        {
            var app = Application.Current;
            var dicts = app.Resources.MergedDictionaries;

            // ищем по окончанию пути — так работает с любыми pack/relative
            var existingDark = dicts.FirstOrDefault(d => d.Source?.OriginalString.EndsWith("/Themes/Dark.xaml") == true);
            var existingLight = dicts.FirstOrDefault(d => d.Source?.OriginalString.EndsWith("/Themes/Light.xaml") == true);

            if (dark)
            {
                if (existingLight != null) dicts.Remove(existingLight);
                if (existingDark == null) dicts.Add(new ResourceDictionary { Source = new System.Uri(DarkPack) });
            }
            else
            {
                if (existingDark != null) dicts.Remove(existingDark);
                if (existingLight == null) dicts.Add(new ResourceDictionary { Source = new System.Uri(LightPack) });
            }
        }
    }
}
