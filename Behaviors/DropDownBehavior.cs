using System.Windows;
using System.Windows.Controls;

namespace IsoDrawn
{
    /// <summary>
    /// Открывает Button.ContextMenu по левому клику (выпадающая кнопка без код-бихайнда).
    /// </summary>
    public static class DropDownBehavior
    {
        public static readonly DependencyProperty OpenOnClickProperty =
            DependencyProperty.RegisterAttached(
                "OpenOnClick",
                typeof(bool),
                typeof(DropDownBehavior),
                new PropertyMetadata(false, OnOpenOnClickChanged));

        public static void SetOpenOnClick(DependencyObject element, bool value) =>
            element.SetValue(OpenOnClickProperty, value);

        public static bool GetOpenOnClick(DependencyObject element) =>
            (bool)element.GetValue(OpenOnClickProperty);

        private static void OnOpenOnClickChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Button btn)
            {
                if ((bool)e.NewValue)
                    btn.Click += Button_Click;
                else
                    btn.Click -= Button_Click;
            }
        }

        private static void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button b || b.ContextMenu is null) return;
            b.ContextMenu.PlacementTarget = b;
            b.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            b.ContextMenu.IsOpen = true;
            b.ContextMenu.Closed += (_, __) => b.Focus();
        }
    }
}
