using IsoDrawn.Helpers;
using IsoDrawn.Models;
using IsoDrawn.ViewModels;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace IsoDrawn.Views
{
    public partial class MainWindow : Window
    {
        private PropertiesWindow? _propWin;

        // Режимы интерактива
        private enum CreateMode { None, DrawRect, AddPoints }
        private CreateMode _mode = CreateMode.None;

        private Point _rectStartContent;
        private Rectangle? _rectShape;
        private Rect _rectContent; // нормализованный прямоугольник в координатах контента
        private readonly List<PointSample> _samples = new();

        public MainWindow()
        {
            InitializeComponent();

            if (DesignerProperties.GetIsInDesignMode(this)) return;

            var vm = new MainViewModel();
            DataContext = vm;
            vm.ExportRootElement = RootGrid;

            // Хоткеи сброса вида
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => ZoomHost.ResetView()), Key.D0, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => ZoomHost.ResetView()), Key.NumPad0, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => ZoomHost.ResetView()), Key.Home, ModifierKeys.None));

            // Старт создания по команде VM
            vm.CreateIsolineRequested += (_, __) => BeginDrawRect();

            // Открытие/закрытие окна Свойства при выборе
            vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.Selected))
                {
                    if (vm.Selected != null) ShowProperties(vm.Selected);
                    else CloseProperties();
                }
            };

            // События слоя взаимодействия
            InteractionOverlay.MouseLeftButtonDown += Overlay_MouseLeftButtonDown;
            InteractionOverlay.MouseMove += Overlay_MouseMove;
            InteractionOverlay.MouseLeftButtonUp += Overlay_MouseLeftButtonUp;
            PreviewKeyDown += MainWindow_PreviewKeyDown;
        }

        // ---------- Окно свойств ----------
        private void ShowProperties(OverlayObjectViewModel selected)
        {
            if (_propWin == null)
            {
                _propWin = new PropertiesWindow { Owner = this };
                _propWin.Closed += (_, __) => _propWin = null;
            }
            _propWin.DataContext = selected;
            if (_propWin.IsVisible == false) _propWin.Show();
            _propWin.Activate();
        }
        private void CloseProperties() => _propWin?.Close();

        // ---------- Режим «тянуть прямоугольник» ----------
        private void BeginDrawRect()
        {
            _mode = CreateMode.DrawRect;
            _samples.Clear();
            ClearOverlay();
            Cursor = Cursors.Cross;
        }

        private void Overlay_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var vm = DataContext as MainViewModel;
            if (vm == null) return;

            if (_mode == CreateMode.DrawRect)
            {
                var pView = e.GetPosition(ZoomHost);
                _rectStartContent = ZoomHost.ViewToContent(pView);
                _rectShape = new Rectangle
                {
                    Stroke = Brushes.DeepSkyBlue,
                    StrokeDashArray = new DoubleCollection { 4, 4 },
                    StrokeThickness = 1.5
                };
                InteractionOverlay.Children.Add(_rectShape);
                Canvas.SetLeft(_rectShape, _rectStartContent.X);
                Canvas.SetTop(_rectShape, _rectStartContent.Y);
                InteractionOverlay.CaptureMouse();
                e.Handled = true;
            }
            else if (_mode == CreateMode.AddPoints)
            {
                var pView = e.GetPosition(ZoomHost);
                var p = ZoomHost.ViewToContent(pView);

                // Проверим что точка внутри выбранного прямоугольника
                if (!_rectContent.Contains(p)) return;

                var dlg = new ValuePromptWindow { Owner = this };
                if (dlg.ShowDialog() == true && dlg.Result.HasValue)
                {
                    _samples.Add(new PointSample(p.X, p.Y, dlg.Result.Value));
                    // маленький маркер на холсте
                    var el = new Ellipse
                    {
                        Width = 6,
                        Height = 6,
                        Fill = Brushes.Crimson,
                        Stroke = Brushes.White,
                        StrokeThickness = 1,
                        ToolTip = dlg.Result.Value.ToString(CultureInfo.InvariantCulture)
                    };
                    InteractionOverlay.Children.Add(el);
                    Canvas.SetLeft(el, p.X - 3);
                    Canvas.SetTop(el, p.Y - 3);
                }
            }
        }

        private void Overlay_MouseMove(object sender, MouseEventArgs e)
        {
            if (_mode != CreateMode.DrawRect || _rectShape == null || !InteractionOverlay.IsMouseCaptured) return;

            var pView = e.GetPosition(ZoomHost);
            var p = ZoomHost.ViewToContent(pView);

            double x = Math.Min(_rectStartContent.X, p.X);
            double y = Math.Min(_rectStartContent.Y, p.Y);
            double w = Math.Abs(p.X - _rectStartContent.X);
            double h = Math.Abs(p.Y - _rectStartContent.Y);

            Canvas.SetLeft(_rectShape, x);
            Canvas.SetTop(_rectShape, y);
            _rectShape.Width = w;
            _rectShape.Height = h;
        }

        private void Overlay_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_mode != CreateMode.DrawRect || _rectShape == null) return;

            InteractionOverlay.ReleaseMouseCapture();
            Cursor = Cursors.Arrow;

            _rectContent = new Rect(Canvas.GetLeft(_rectShape), Canvas.GetTop(_rectShape), _rectShape.Width, _rectShape.Height);
            if (_rectContent.Width < 2 || _rectContent.Height < 2)
            {
                ClearOverlay();
                _mode = CreateMode.None;
                return;
            }

            // Выбор CSV; отмена => спросим Авто/Ручной
            var ofd = new OpenFileDialog { Filter = "CSV файлы|*.csv|Все файлы|*.*", Title = "Выбор CSV (x;y;value). Отмена — ручной/авто ввод." };
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    var points = LoadCsvPoints(ofd.FileName);
                    BuildIsolinesFromPoints(points);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось прочитать CSV: " + ex.Message, "CSV", MessageBoxButton.OK, MessageBoxImage.Error);
                    _mode = CreateMode.None;
                }
            }
            else
            {
                var ans = MessageBox.Show("Автоматически распределить точки по области?\nДа — авто, Нет — ручной ввод, Отмена — отмена.",
                                          "Создание объекта", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                if (ans == MessageBoxResult.Yes)
                {
                    var pts = AutoDistributePoints(_rectContent);
                    BuildIsolinesFromPoints(pts);
                }
                else if (ans == MessageBoxResult.No)
                {
                    _mode = CreateMode.AddPoints;
                    // оставляем рамку и ждём кликов; Enter — построить
                    MessageBox.Show("Кликайте ЛКМ внутри рамки, чтобы добавить точки.\nНажмите Enter для построения.",
                                    "Ручной ввод", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _mode = CreateMode.None;
                    ClearOverlay();
                }
            }
        }

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (_mode == CreateMode.AddPoints && e.Key == Key.Enter)
            {
                if (_samples.Count < 3)
                {
                    MessageBox.Show("Нужно минимум 3 точки.", "Ручной ввод", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                BuildIsolinesFromPoints(_samples);
                e.Handled = true;
            }
            else if ((_mode == CreateMode.DrawRect || _mode == CreateMode.AddPoints) && e.Key == Key.Escape)
            {
                _mode = CreateMode.None;
                ClearOverlay();
                e.Handled = true;
            }
        }

        // ---------- Построение изолиний из точек ----------
        private void BuildIsolinesFromPoints(IReadOnlyList<PointSample> points)
        {
            var vm = (MainViewModel)DataContext;

            // Параметры сетки — возьмём из «дефолта» первого слоя, либо 16x16.
            var cell = new Size(16, 16);
            if (vm.Overlays.Count > 0 && vm.Overlays[0] is IsolineObjectViewModel baseIso) cell = baseIso.CellSize;

            var grid = IdwInterpolator.ToGrid(_rectContent, cell, points);
            // Оценим min/max
            double min = double.PositiveInfinity, max = double.NegativeInfinity;
            foreach (var v in grid) { if (v < min) min = v; if (v > max) max = v; }

            var iso = new IsolineObjectViewModel
            {
                Name = $"Изолинии {vm.Overlays.Count + 1}",
                Grid = grid,
                CellSize = cell,
                Origin = new Point(_rectContent.Left, _rectContent.Top),
                Min = min,
                Max = max,
                Step = Math.Max(1, (max - min) / 20.0)
            };

            vm.Overlays.Add(iso);
            vm.Selected = iso;

            _mode = CreateMode.None;
            ClearOverlay();
        }

        private static List<PointSample> LoadCsvPoints(string file)
        {
            var list = new List<PointSample>(256);
            foreach (var line in File.ReadAllLines(file))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var sep = line.Replace(',', '.').Split(new[] { ';', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (sep.Length < 3) continue;
                if (double.TryParse(sep[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var x) &&
                    double.TryParse(sep[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var y) &&
                    double.TryParse(sep[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
                {
                    list.Add(new PointSample(x, y, v));
                }
            }
            return list;
        }

        private static List<PointSample> AutoDistributePoints(Rect r)
        {
            // Простая демо-стоимостная функция: концентрические волны + шум
            var rnd = new Random(1);
            var list = new List<PointSample>();
            int nx = 8, ny = 8; // 64 точки для примера
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    double x = r.Left + (i + 0.5) * r.Width / nx;
                    double y = r.Top + (j + 0.5) * r.Height / ny;
                    double dx = (x - r.Left - r.Width / 2.0);
                    double dy = (y - r.Top - r.Height / 2.0);
                    double val = 60 + 40 * Math.Cos(Math.Sqrt(dx * dx + dy * dy) / 12.0) + rnd.NextDouble() * 2.0;
                    list.Add(new PointSample(x, y, val));
                }
            return list;
        }

        private void ClearOverlay()
        {
            InteractionOverlay.Children.Clear();
            _rectShape = null;
        }
    }
}
