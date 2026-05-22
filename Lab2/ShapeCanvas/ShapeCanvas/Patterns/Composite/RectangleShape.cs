using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ShapeCanvas.Patterns.Composite
{
    // ==========================================================
    //  COMPOSITE PATTERN — Leaf (Лист)
    //
    //  Конечный узел дерева. Рисует прямоугольник на Canvas.
    // ==========================================================
    public class RectangleShape : IShape
    {
        private readonly Rectangle _rect;

        public string Name { get; }

        public RectangleShape(double x, double y,
                              double width = 120, double height = 70,
                              Brush? fill = null, string name = "Rectangle")
        {
            Name = name;
            fill ??= new SolidColorBrush(Color.FromRgb(255, 99, 71)); // Tomato

            _rect = new Rectangle
            {
                Width  = width,
                Height = height,
                Fill   = fill,
                Stroke = Brushes.DarkRed,
                StrokeThickness = 1.5
            };

            Canvas.SetLeft(_rect, x);
            Canvas.SetTop(_rect,  y);
        }

        public void Draw(Canvas canvas)
        {
            if (!canvas.Children.Contains(_rect))
                canvas.Children.Add(_rect);
        }

        public void Erase(Canvas canvas) =>
            canvas.Children.Remove(_rect);

        public FrameworkElement? GetElement() => _rect;
    }
}
