using System;
using System.Collections.Generic;
using System.Windows;

namespace IsoDrawn.Algorithms
{
    // Классический Marching Squares: возвращает список отрезков для каждого уровня
    public static class MarchingSquares
    {
        // grid[y, x]; origin в координатах холста; cellSize - размер ячейки в пикселях
        public static List<(Point A, Point B)> Generate(double[,] grid, double level, Point origin, Size cellSize)
        {
            int ny = grid.GetLength(0) - 1;
            int nx = grid.GetLength(1) - 1;
            var segments = new List<(Point, Point)>(nx * ny);

            for (int y = 0; y < ny; y++)
            {
                for (int x = 0; x < nx; x++)
                {
                    double v0 = grid[y, x];
                    double v1 = grid[y, x + 1];
                    double v2 = grid[y + 1, x + 1];
                    double v3 = grid[y + 1, x];

                    int idx = 0;
                    if (v0 > level) idx |= 1;
                    if (v1 > level) idx |= 2;
                    if (v2 > level) idx |= 4;
                    if (v3 > level) idx |= 8;
                    if (idx == 0 || idx == 15) continue;

                    // Линейная интерполяция точки пересечения на ребре
                    Point lerp(Point p0, Point p1, double a, double b)
                    {
                        double t = (level - a) / (b - a);
                        return new Point(p0.X + (p1.X - p0.X) * t, p0.Y + (p1.Y - p0.Y) * t);
                    }

                    // локальные координаты ячейки
                    var p0 = new Point(origin.X + x * cellSize.Width, origin.Y + y * cellSize.Height);
                    var p1 = new Point(origin.X + (x + 1) * cellSize.Width, origin.Y + y * cellSize.Height);
                    var p2 = new Point(origin.X + (x + 1) * cellSize.Width, origin.Y + (y + 1) * cellSize.Height);
                    var p3 = new Point(origin.X + x * cellSize.Width, origin.Y + (y + 1) * cellSize.Height);

                    // Варианты (с учётом симметрий)
                    switch (idx)
                    {
                        case 1:
                        case 14:
                            {
                                var a = lerp(p0, p1, v0, v1);
                                var b = lerp(p0, p3, v0, v3);
                                if (idx == 1) segments.Add((a, b)); else segments.Add((b, a));
                                break;
                            }
                        case 2:
                        case 13:
                            {
                                var a = lerp(p0, p1, v0, v1);
                                var b = lerp(p1, p2, v1, v2);
                                if (idx == 2) segments.Add((a, b)); else segments.Add((b, a));
                                break;
                            }
                        case 3:
                        case 12:
                            {
                                var a = lerp(p1, p2, v1, v2);
                                var b = lerp(p0, p3, v0, v3);
                                if (idx == 3) segments.Add((a, b)); else segments.Add((b, a));
                                break;
                            }
                        case 4:
                        case 11:
                            {
                                var a = lerp(p1, p2, v1, v2);
                                var b = lerp(p2, p3, v2, v3);
                                if (idx == 4) segments.Add((a, b)); else segments.Add((b, a));
                                break;
                            }
                        case 5:
                        case 10:
                            {
                                var a = lerp(p0, p1, v0, v1);
                                var b = lerp(p1, p2, v1, v2);
                                var c = lerp(p0, p3, v0, v3);
                                var d = lerp(p2, p3, v2, v3);
                                if (idx == 5) { segments.Add((a, c)); segments.Add((b, d)); }
                                else { segments.Add((c, a)); segments.Add((d, b)); }
                                break;
                            }
                        case 6:
                        case 9:
                            {
                                var a = lerp(p0, p1, v0, v1);
                                var b = lerp(p2, p3, v2, v3);
                                if (idx == 6) segments.Add((a, b)); else segments.Add((b, a));
                                break;
                            }
                        case 7:
                        case 8:
                            {
                                var a = lerp(p2, p3, v2, v3);
                                var b = lerp(p0, p3, v0, v3);
                                if (idx == 7) segments.Add((a, b)); else segments.Add((b, a));
                                break;
                            }
                    }
                }
            }
            return segments;
        }
    }
}
