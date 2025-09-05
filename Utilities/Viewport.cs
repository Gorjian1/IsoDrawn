using SkiaSharp;

namespace IsoDrawn.Utilities
{
    /// Мировые координаты — пиксели подложки.
    public sealed class Viewport
    {
        public float Scale { get; private set; } = 1f;               // screen = world*Scale + Translation
        public SKPoint Translation { get; private set; } = new(0, 0); // в пикселях экрана

        public void Reset()
        {
            Scale = 1f;
            Translation = new SKPoint(0, 0);
        }

        public void Set(float scale, SKPoint translation)
        {
            Scale = scale;
            Translation = translation;
        }

        public void ZoomAt(float factor, SKPoint screenPivot)
        {
            // Сохраняем под курсором ту же "мировую" точку
            var world = ScreenToWorld(screenPivot);

            Scale *= factor;
            if (Scale < 0.05f) Scale = 0.05f;
            if (Scale > 64f) Scale = 64f;

            Translation = new SKPoint(
                screenPivot.X - world.X * Scale,
                screenPivot.Y - world.Y * Scale
            );
        }

        public void Pan(SKPoint deltaScreen)
        {
            Translation = new SKPoint(
                Translation.X + deltaScreen.X,
                Translation.Y + deltaScreen.Y
            );
        }

        public SKPoint ScreenToWorld(SKPoint screen)
        {
            return new SKPoint(
                (screen.X - Translation.X) / Scale,
                (screen.Y - Translation.Y) / Scale
            );
        }

        public SKPoint WorldToScreen(SKPoint world)
        {
            return new SKPoint(
                world.X * Scale + Translation.X,
                world.Y * Scale + Translation.Y
            );
        }

        public SKMatrix GetCanvasMatrix()
        {
            var m = SKMatrix.CreateScale(Scale, Scale);
            m = m.PostConcat(SKMatrix.CreateTranslation(Translation.X, Translation.Y));
            return m;
        }
    }
}
