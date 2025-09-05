using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Xml.Linq;

namespace IsoDrawn.ViewModels
{
    public sealed class IsolineObjectViewModel : OverlayObjectViewModel
    {
        public override string TypeDisplay => "Изолинии";

        // Матрица значений (grid[y,x])
        private double[,] _grid = new double[32, 32];
        public double[,] Grid { get => _grid; set { _grid = value; OnPropertyChanged(); } }

        // Размер ячейки в пикселях
        private Size _cellSize = new Size(16, 16);
        public Size CellSize { get => _cellSize; set { _cellSize = value; OnPropertyChanged(); } }

        // Уровни
        private double _min = 0, _max = 100;
        public double Min { get => _min; set { _min = value; OnPropertyChanged(); } }
        public double Max { get => _max; set { _max = value; OnPropertyChanged(); } }

        private double _step = 10;
        public double Step { get => _step; set { _step = Math.Max(0.0001, value); OnPropertyChanged(); } }

        private double _thickness = 1.5;
        public double Thickness { get => _thickness; set { _thickness = Math.Max(0.25, value); OnPropertyChanged(); } }

        public IEnumerable<double> Levels
        {
            get
            {
                for (double v = Min; v <= Max + 1e-9; v += Step) yield return v;
            }
        }

        public IsolineObjectViewModel()
        {
            Name = "Изолинии 1";
            InitDemoData();
        }

        // Демо-данные (для запуска без Excel)
        private void InitDemoData()
        {
            int ny = Grid.GetLength(0);
            int nx = Grid.GetLength(1);
            var rnd = new Random(1);
            for (int y = 0; y < ny; y++)
                for (int x = 0; x < nx; x++)
                {
                    double dx = x - nx / 2.0;
                    double dy = y - ny / 2.0;
                    double r = Math.Sqrt(dx * dx + dy * dy);
                    Grid[y, x] = 60 + 40 * Math.Cos(r / 3.5) + rnd.NextDouble() * 2.0;
                }
            Min = 20; Max = 100; Step = 5;
        }
    }
}
