using ShapeCanvas.Patterns.Composite;
using ShapeCanvas.Patterns.Decorator;
using System.Windows.Controls;

public class ShadowDecorator : ShapeDecorator
{
    public override string Name => $"Shadow({_wrappee.Name})";

    public ShadowDecorator(IShape shape) : base(shape) { }

    public override void Draw(Canvas canvas)
    {
        base.Draw(canvas);

        // Применяем тень ко ВСЕМ элементам (работает и для группы)
        foreach (var element in GetAllElements(_wrappee))
        {
            element.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                BlurRadius = 14,
                ShadowDepth = 6,
                Opacity = 0.7
            };
        }
    }
}