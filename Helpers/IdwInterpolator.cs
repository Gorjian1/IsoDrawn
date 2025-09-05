using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using IsoDrawn.Models;

namespace IsoDrawn.Helpers
{
    public static class IdwInterpolator
    {
        // Возвращает матрицу grid[ny, nx] значений в прямоугольнике rect (origin = rect.TopLeft)
        // узлы на шаге cellSize. power=2 — стандартный IDW.
        public static double[,] ToGrid(Rect rect, Size cellSize, IReadOnlyList<PointSample> samples, double power = 2.0)
        {
            if (samples == null || samples.Count == 0) throw new ArgumentException("Нет входных точек");
            int nx = Math.Max(2, (int)Math.Ceiling(rect.Width / cellSize.Width) + 1);
            int ny = Math.Max(2, (int)Math.Ceiling(rect.Height / cellSize.Height) + 1);
            var grid = new double[ny, nx];

            double eps = 1e-8;
            for (int j = 0; j < ny; j++)
            {
                double y = rect.Top + j * cellSize.Height;
                for (int i = 0; i < nx; i++)
                {
                    double x = rect.Left + i * cellSize.Width;

                    double num = 0.0, den = 0.0;
                    foreach (var s in samples)
                    {
                        double dx = x - s.X;
                        double dy = y - s.Y;
                        double d2 = dx * dx + dy * dy;
                        if (d2 < eps) { num = s.Value; den = 1.0; break; }
                        double w = 1.0 / Math.Pow(d2, power * 0.5);
                        num += w * s.Value;
                        den += w;
                    }

                    grid[j, i] = den > 0 ? num / den : samples[0].Value;
                }
            }
            return grid;
        }
    }
}
