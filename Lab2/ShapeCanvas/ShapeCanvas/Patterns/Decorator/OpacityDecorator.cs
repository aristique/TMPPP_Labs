using ShapeCanvas.Patterns.Composite;
using ShapeCanvas.Patterns.Decorator;
using System.Windows.Controls;

public class OpacityDecorator : ShapeDecorator
{
    private readonly double _opacity;

    public override string Name => $"Opacity({_wrappee.Name})";

    public OpacityDecorator(IShape shape, double opacity = 0.45) : base(shape)
    {
        _opacity = opacity;
    }

    public override void Draw(Canvas canvas)
    {
        base.Draw(canvas);

        // Применяем прозрачность ко ВСЕМ элементам группы
        foreach (var element in GetAllElements(_wrappee))
        {
            element.Opacity = _opacity;
        }
    }
}