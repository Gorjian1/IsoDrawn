using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using IsoDrawn.Algorithms;
using IsoDrawn.ViewModels;

namespace IsoDrawn.Controls
{
    // Визуальный слой изолиний. DataContext = IsolineObjectViewModel
    public sealed class IsolineLayer : FrameworkElement
    {
        public IsolineLayer()
        {
            SnapsToDevicePixels = true;
            Focusable = false;
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            if (DataContext is not IsolineObjectViewModel vm) return;
            if (!vm.IsVisible) return;

            var stroke = new Pen(Brushes.Black, vm.Thickness) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
            var grid = vm.Grid;
            var origin = vm.Origin;
            var cell = vm.CellSize;

            foreach (var level in vm.Levels)
            {
                List<(Point A, Point B)> segs = MarchingSquares.Generate(grid, level, origin, cell);
                if (segs.Count == 0) continue;

                var geo = new StreamGeometry { FillRule = FillRule.EvenOdd };
                using (var g = geo.Open())
                {
                    foreach (var (a, b) in segs)
                    {
                        g.BeginFigure(a, false, false);
                        g.LineTo(b, true, true);
                    }
                }
                geo.Freeze();
                dc.DrawGeometry(null, stroke, geo);
            }

            // Пунктир выделения (рамка логическая по размеру сетки)
            if (IsKeyboardFocusWithin || IsMouseOver)
            {
                var width = (grid.GetLength(1) - 1) * cell.Width;
                var height = (grid.GetLength(0) - 1) * cell.Height;
                var dashPen = new Pen(Brushes.DimGray, 1) { DashStyle = DashStyles.Dash };
                dc.DrawRectangle(null, dashPen, new Rect(origin, new Size(width, height)));
            }
        }
        protected override Size MeasureOverride(Size availableSize)
        {
            // Реальные габариты слоя по размеру сетки
            double width = 1, height = 1; // минимальные, чтобы не получить 0x0
            if (DataContext is IsoDrawn.ViewModels.IsolineObjectViewModel vm)
            {
                var grid = vm.Grid;
                var cell = vm.CellSize;
                width = System.Math.Max(1, (grid.GetLength(1) - 1) * cell.Width);
                height = System.Math.Max(1, (grid.GetLength(0) - 1) * cell.Height);
            }

            // Если сверху пришла бесконечность (ScrollViewer/Canvas),
            // возвращаем собственные конечные габариты.
            double w = double.IsInfinity(availableSize.Width) ? width : System.Math.Min(width, availableSize.Width);
            double h = double.IsInfinity(availableSize.Height) ? height : System.Math.Min(height, availableSize.Height);

            return new Size(w, h);
        }

        protected override Size ArrangeOverride(Size finalSize) => finalSize;

    }
}
