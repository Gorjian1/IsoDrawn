using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace IsoDrawn.Controls
{
    // Контейнер: колесо зум к курсору, ПКМ — панорама, двойной ЛКМ — сброс.
    public sealed class ZoomBorder : Border
    {
        private UIElement? _child;
        private Point _panStartScreen;
        private Vector _panStartTranslate;
        private readonly ScaleTransform _scale = new(1.0, 1.0);
        private readonly TranslateTransform _translate = new(0.0, 0.0);
        private readonly TransformGroup _group = new();

        public ZoomBorder()
        {
            SnapsToDevicePixels = true;
            Background = Brushes.Transparent;     // важно для получения событий
            _group.Children.Add(_scale);
            _group.Children.Add(_translate);
            UpdateBindings();
        }

        // --- Параметры поведения ---
        public double MinZoom { get; set; } = 0.1;
        public double MaxZoom { get; set; } = 10.0;
        public double ZoomStep { get; set; } = 1.1; // ~10% на тик

        // --- Свойства для привязки (статус-бар) ---
        public double Zoom
        {
            get => (double)GetValue(ZoomProperty);
            private set => SetValue(ZoomPropertyKey, value);
        }
        private static readonly DependencyPropertyKey ZoomPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(Zoom), typeof(double), typeof(ZoomBorder),
                new PropertyMetadata(1.0));
        public static readonly DependencyProperty ZoomProperty = ZoomPropertyKey.DependencyProperty;

        public double TranslateX
        {
            get => (double)GetValue(TranslateXProperty);
            private set => SetValue(TranslateXPropertyKey, value);
        }
        private static readonly DependencyPropertyKey TranslateXPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(TranslateX), typeof(double), typeof(ZoomBorder),
                new PropertyMetadata(0.0));
        public static readonly DependencyProperty TranslateXProperty = TranslateXPropertyKey.DependencyProperty;

        public double TranslateY
        {
            get => (double)GetValue(TranslateYProperty);
            private set => SetValue(TranslateYPropertyKey, value);
        }
        private static readonly DependencyPropertyKey TranslateYPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(TranslateY), typeof(double), typeof(ZoomBorder),
                new PropertyMetadata(0.0));
        public static readonly DependencyProperty TranslateYProperty = TranslateYPropertyKey.DependencyProperty;

        private void UpdateBindings()
        {
            Zoom = _scale.ScaleX;
            TranslateX = _translate.X;
            TranslateY = _translate.Y;
        }

        // Обёртка над Child, чтобы навесить трансформации
        public new UIElement? Child
        {
            get => base.Child;
            set
            {
                base.Child = value;
                _child = value;
                if (_child != null)
                {
                    _child.RenderTransformOrigin = new Point(0, 0);
                    _child.RenderTransform = _group;
                }
            }
        }

        // Зум к курсору
        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_child == null) return;

            var p = e.GetPosition(_child);   // точка под курсором в координатах контента
            var oldS = _scale.ScaleX;
            var k = e.Delta > 0 ? ZoomStep : 1.0 / ZoomStep;
            var newS = Clamp(oldS * k, MinZoom, MaxZoom);
            if (Math.Abs(newS - oldS) < 1e-6) return;

            // Сохраняем фокус и корректируем трансляцию: T' = T + (S - S') * p
            _translate.X += (oldS - newS) * p.X;
            _translate.Y += (oldS - newS) * p.Y;
            _scale.ScaleX = newS;
            _scale.ScaleY = newS;

            UpdateBindings();
            e.Handled = true;
            Focus();
        }

        // Панорама ПКМ
        protected override void OnMouseRightButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseRightButtonDown(e);
            if (_child == null) return;

            _panStartScreen = e.GetPosition(this);
            _panStartTranslate = new Vector(_translate.X, _translate.Y);

            Cursor = Cursors.Hand;
            CaptureMouse();
            e.Handled = true;
        }
        protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseRightButtonUp(e);
            if (!IsMouseCaptured) return;

            ReleaseMouseCapture();
            Cursor = Cursors.Arrow;
            e.Handled = true;
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!IsMouseCaptured) return;

            var p = e.GetPosition(this);
            var delta = p - _panStartScreen;
            _translate.X = _panStartTranslate.X + delta.X;
            _translate.Y = _panStartTranslate.Y + delta.Y;
            UpdateBindings();
            e.Handled = true;
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            Focus();
        }
        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (e.ClickCount == 2)
            {
                ResetView();
                e.Handled = true;
            }
        }

        public void ResetView()
        {
            _scale.ScaleX = 1.0; _scale.ScaleY = 1.0;
            _translate.X = 0.0; _translate.Y = 0.0;
            UpdateBindings();
        }
        public System.Windows.Point ViewToContent(System.Windows.Point pInThis)
        {
            // pInThis — координаты в системе ZoomBorder
            double x = (pInThis.X - _translate.X) / _scale.ScaleX;
            double y = (pInThis.Y - _translate.Y) / _scale.ScaleY;
            return new System.Windows.Point(x, y);
        }

        private static double Clamp(double v, double min, double max) => v < min ? min : (v > max ? max : v);
    }
}
