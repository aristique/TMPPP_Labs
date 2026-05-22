using ShapeCanvas.Patterns.Composite;
using ShapeCanvas.Patterns.Decorator;
using System.Windows.Controls;
using System.Windows.Media;

public class BorderDecorator : ShapeDecorator
{
    private readonly Brush _borderBrush;
    private readonly double _thickness;

    public override string Name => $"Border({_wrappee.Name})";

    public BorderDecorator(IShape shape, Brush? borderBrush = null, double thickness = 4)
        : base(shape)
    {
        _borderBrush = borderBrush ?? Brushes.Gold;
        _thickness = thickness;
    }

    public override void Draw(Canvas canvas)
    {
        base.Draw(canvas);

        // Применяем рамку ко ВСЕМ фигурам в группе
        foreach (var element in GetAllElements(_wrappee))
        {
            if (element is System.Windows.Shapes.Shape shape)
            {
                shape.Stroke = _borderBrush;
                shape.StrokeThickness = _thickness;
            }
        }
    }
}