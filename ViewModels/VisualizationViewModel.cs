using Microsoft.Win32;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IsoDrawn.ViewModels
{
    public class VisualizationViewModel : INotifyPropertyChanged
    {
        private ImageSource _backdropSource;
        public ImageSource BackdropSource
        {
            get => _backdropSource;
            private set { _backdropSource = value; OnPropertyChanged(); }
        }

        public string BackdropPath { get; private set; }

        public ICommand ImportBaseImageCommand { get; }

        public VisualizationViewModel()
        {
            ImportBaseImageCommand = new RelayCommand(_ => ImportBackdrop());
        }

        private void ImportBackdrop()
        {
            var dlg = new OpenFileDialog
            {
                Title = "Выберите изображение подложки",
                Filter = "Изображение|*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.tiff|Все файлы|*.*"
            };
            if (dlg.ShowDialog() != true || !File.Exists(dlg.FileName)) return;

            using (var fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = fs;
                bmp.EndInit();
                bmp.Freeze();
                BackdropSource = bmp;
                BackdropPath = dlg.FileName;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
