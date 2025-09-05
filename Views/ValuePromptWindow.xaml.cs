using System.Globalization;
using System.Windows;

namespace IsoDrawn.Views
{
    public partial class ValuePromptWindow : Window
    {
        public double? Result { get; private set; }
        public ValuePromptWindow(double? preset = null)
        {
            InitializeComponent();
            if (preset.HasValue) ValueBox.Text = preset.Value.ToString(CultureInfo.InvariantCulture);
            Loaded += (_, __) => ValueBox.Focus();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(ValueBox.Text, System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
            {
                Result = v;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Введите число.", "Значение точки", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
