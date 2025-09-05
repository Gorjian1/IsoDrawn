using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using IsoDrawn.Helpers;
using IsoDrawn.Services;

namespace IsoDrawn.ViewModels
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private bool _isEditMode;
        public bool IsEditMode { get => _isEditMode; set { _isEditMode = value; OnPropertyChanged(); } }

        private string _currentTool = "Select"; // "Select" | дальше добавите свои
        public string CurrentTool { get => _currentTool; set { _currentTool = value; OnPropertyChanged(); } }
        public ObservableCollection<OverlayObjectViewModel> Overlays { get; } = new();

        private OverlayObjectViewModel? _selected;
        public OverlayObjectViewModel? Selected { get => _selected; set { _selected = value; OnPropertyChanged(); } }

        private BitmapImage? _underlay;
        public BitmapImage? Underlay { get => _underlay; set { _underlay = value; OnPropertyChanged(); } }

        public event EventHandler? CreateIsolineRequested;
        public RelayCommand StartCreateObjectCommand { get; }

        public RelayCommand NewProjectCommand { get; }
        public RelayCommand OpenProjectCommand { get; }
        public RelayCommand SaveProjectCommand { get; }
        public RelayCommand ToggleEditModeCommand { get; }
        public RelayCommand SelectToolCommand { get; }
        public RelayCommand ExportAsCommand { get; }
        public RelayCommand HelpCommand { get; }
        public RelayCommand AddIsolinesCommand { get; }
        public RelayCommand RemoveSelectedCommand { get; }
        public RelayCommand OpenUnderlayCommand { get; }
        public RelayCommand ExportPngCommand { get; }
        public RelayCommand OpenSettingsCommand { get; }

        public MainViewModel()
        {
            AddIsolinesCommand = new RelayCommand(_ => AddIsolines());
            RemoveSelectedCommand = new RelayCommand(_ => RemoveSelected(), _ => Selected != null);
            OpenUnderlayCommand = new RelayCommand(_ => OpenUnderlay());
            ExportPngCommand = new RelayCommand(_ => Export());
            OpenSettingsCommand = new RelayCommand(_ => OpenSettings());
            NewProjectCommand = new RelayCommand(_ => NewProject());
            OpenProjectCommand = new RelayCommand(_ => OpenProject());
            SaveProjectCommand = new RelayCommand(_ => SaveProject());
            ToggleEditModeCommand = new RelayCommand(_ => IsEditMode = !IsEditMode);
            SelectToolCommand = new RelayCommand(p => CurrentTool = p?.ToString() ?? "Select");
            ExportAsCommand = new RelayCommand(_ => Export());   // пока PNG
            HelpCommand = new RelayCommand(_ => ShowHelp());
            StartCreateObjectCommand = new RelayCommand(_ => CreateIsolineRequested?.Invoke(this, EventArgs.Empty));

            AddIsolines();
        }

        private void AddIsolines()
        {
            var iso = new IsolineObjectViewModel { Name = $"Изолинии {Overlays.Count + 1}", Origin = new Point(40, 40) };
            Overlays.Add(iso);
            Selected = iso;
        }

        private void RemoveSelected()
        {
            if (Selected != null) Overlays.Remove(Selected);
            Selected = null;
        }

        private void OpenUnderlay()
        {
            var dlg = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.tif|Все файлы|*.*" };
            if (dlg.ShowDialog() == true)
            {
                var img = new BitmapImage();
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.UriSource = new Uri(dlg.FileName);
                img.EndInit();
                Underlay = img;
            }
        }
        private void NewProject()
        {
            if (MessageBox.Show("Очистить текущий проект?", "Новый проект", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Overlays.Clear();
                Underlay = null;
                AddIsolines();
            }
        }

        private void OpenProject()
        {
            // Заглушка без падений: позже подключите свой формат
            MessageBox.Show("Открытие проекта пока не реализовано.\nПредлагаю формат JSON с путём подложки и параметрами слоёв.",
                            "Открыть", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SaveProject()
        {
            MessageBox.Show("Сохранение проекта пока не реализовано.\nМогу подготовить сериализацию в JSON по вашему ТЗ.",
                            "Сохранить", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ShowHelp()
        {
            MessageBox.Show("Клавиши:\n- + Добавить слой изолиний\n- Del Удалить выбранный\n- Экспорт: PNG\n- Режим редактирования: переключатель на тулбаре",
                            "Справка", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        public FrameworkElement? ExportRootElement { get; set; }

        private void Export()
        {
            if (ExportRootElement == null) return;
            var dlg = new SaveFileDialog { Filter = "PNG|*.png", FileName = $"export_{DateTime.Now:yyyyMMdd_HHmmss}.png" };
            if (dlg.ShowDialog() == true)
            {
                ExportService.ExportToPng(ExportRootElement, dlg.FileName, 192);
            }
        }

        private void OpenSettings()
        {
            var win = new Views.SettingsWindow { Owner = Application.Current.MainWindow };
            win.ShowDialog();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
