using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ShapeCanvas.Patterns.Composite
{
    // ==========================================================
    //  COMPOSITE PATTERN — Leaf (Лист)
    //
    //  Конечный узел дерева. Не имеет дочерних элементов.
    //  Реализует IShape напрямую — рисует эллипс на Canvas.
    // ==========================================================
    public class CircleShape : IShape
    {
        private readonly Ellipse _ellipse;

        public string Name { get; }

        public CircleShape(double x, double y, double radius = 40,
                           Brush? fill = null, string name = "Circle")
        {
            Name = name;
            fill ??= new SolidColorBrush(Color.FromRgb(100, 149, 237)); // CornflowerBlue

            _ellipse = new Ellipse
            {
                Width  = radius * 2,
                Height = radius * 2,
                Fill   = fill,
                Stroke = Brushes.DarkSlateBlue,
                StrokeThickness = 1.5
            };

            Canvas.SetLeft(_ellipse, x - radius);
            Canvas.SetTop(_ellipse,  y - radius);
        }

        public void Draw(Canvas canvas)
        {
            if (!canvas.Children.Contains(_ellipse))
                canvas.Children.Add(_ellipse);
        }

        public void Erase(Canvas canvas) =>
            canvas.Children.Remove(_ellipse);

        public FrameworkElement? GetElement() => _ellipse;
    }
}
