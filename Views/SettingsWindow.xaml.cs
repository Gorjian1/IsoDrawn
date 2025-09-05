using System.Globalization;
using System.Windows;
using IsoDrawn.Services;

namespace IsoDrawn.Views
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            // Простейшее определение текущей темы: по наличию словаря Dark.xaml
            DarkCheck.IsChecked = System.Windows.Application.Current.Resources.MergedDictionaries.ToString()?.Contains("Dark.xaml") == true;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            ThemeService.SetDarkTheme(DarkCheck.IsChecked == true);
            // Тут можно сохранить значения по умолчанию (Step/Thick) в локальный конфиг
            // Для простоты храним в Properties.Settings не используем — оставим место для вашей реализации
            Close();
        }
    }
}
