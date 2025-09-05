namespace IsoDrawn.Models
{
    public readonly struct PointSample
    {
        public double X { get; }
        public double Y { get; }
        public double Value { get; }
        public PointSample(double x, double y, double value)
        {
            X = x; Y = y; Value = value;
        }
    }
}
