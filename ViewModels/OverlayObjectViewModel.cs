using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace IsoDrawn.ViewModels
{
    public abstract class OverlayObjectViewModel : INotifyPropertyChanged
    {
        public string Id { get; } = System.Guid.NewGuid().ToString("N");
        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        private string _name = "Слой";

        public bool IsVisible { get => _isVisible; set { _isVisible = value; OnPropertyChanged(); } }
        private bool _isVisible = true;

        public double Opacity { get => _opacity; set { _opacity = value; OnPropertyChanged(); } }
        private double _opacity = 1.0;

        public Point Origin { get => _origin; set { _origin = value; OnPropertyChanged(); } }
        private Point _origin = new(0, 0);

        public double Z { get => _z; set { _z = value; OnPropertyChanged(); } }
        private double _z = 0;

        public abstract string TypeDisplay { get; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
