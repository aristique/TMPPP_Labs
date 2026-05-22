using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using ShapeCanvas.Patterns.Adapter;
using ShapeCanvas.Patterns.Composite;
using ShapeCanvas.Patterns.Decorator;

namespace ShapeCanvas.Patterns.Facade
{
    // ==========================================================
    //  FACADE PATTERN — Facade (Фасад)
    //
    //  Предоставляет ПРОСТОЙ интерфейс к сложной подсистеме:
    //    - Composite-дерево фигур (ShapeGroup, CircleShape, ...)
    //    - Стек декораторов (Shadow, Border, Opacity)
    //    - Адаптеры экспорта (SvgExporterAdapter, JsonExporterAdapter)
    //
    //  Клиент (ViewModel) вызывает один метод фасада вместо
    //  того, чтобы напрямую работать с 3 подсистемами.
    //
    //  Фасад НЕ запрещает прямой доступ к подсистемам,
    //  но предоставляет удобный упрощённый маршрут.
    // ==========================================================
    public class DrawingFacade
    {
        // === Инкапсулированные подсистемы ===
        private readonly List<IShape>                 _shapes    = new();
        private readonly Dictionary<string, IExporter> _exporters;
        private readonly Canvas                        _canvas;

        public IReadOnlyList<IShape> Shapes => _shapes;

        public DrawingFacade(Canvas canvas)
        {
            _canvas = canvas;

            // Регистрация адаптеров — клиент не знает о них
            _exporters = new Dictionary<string, IExporter>
            {
                ["SVG"]  = new SvgExporterAdapter(),
                ["JSON"] = new JsonExporterAdapter()
            };
        }

        // =========================================================
        //  Простые методы фасада — каждый скрывает сложность внутри
        // =========================================================

        /// <summary>Добавить круг на холст</summary>
        public IShape AddCircle(double x, double y, double radius = 40)
        {
            var shape = new CircleShape(x, y, radius);
            _shapes.Add(shape);
            shape.Draw(_canvas);
            return shape;
        }

        /// <summary>Добавить прямоугольник на холст</summary>
        public IShape AddRectangle(double x, double y,
                                   double w = 120, double h = 70)
        {
            var shape = new RectangleShape(x, y, w, h);
            _shapes.Add(shape);
            shape.Draw(_canvas);
            return shape;
        }

        // --- Методы применения декораторов ---

        /// <summary>Обернуть фигуру в ShadowDecorator</summary>
        public IShape ApplyShadow(IShape target)
            => ReplaceWith(target, new ShadowDecorator(target));

        /// <summary>Обернуть фигуру в BorderDecorator</summary>
        public IShape ApplyBorder(IShape target, Brush? color = null)
            => ReplaceWith(target, new BorderDecorator(target, color));

        /// <summary>Обернуть фигуру в OpacityDecorator</summary>
        public IShape ApplyOpacity(IShape target, double opacity = 0.45)
            => ReplaceWith(target, new OpacityDecorator(target, opacity));

        // --- Composite ---

        /// <summary>Сгруппировать переданные фигуры в ShapeGroup</summary>
        public ShapeGroup GroupShapes(IList<IShape> toGroup,
                                      string groupName = "Group")
        {
            var group = new ShapeGroup(groupName);
            foreach (var shape in toGroup)
            {
                shape.Erase(_canvas);
                _shapes.Remove(shape);
                group.Add(shape);
            }
            _shapes.Add(group);
            group.Draw(_canvas);
            return group;
        }

        // --- Adapter ---

        /// <summary>Экспортировать фигуры в заданном формате (SVG или JSON)</summary>
        public void ExportAs(string format, string outputPath)
        {
            if (_exporters.TryGetValue(format.ToUpper(), out var exporter))
                exporter.Export(_shapes, outputPath);
        }

        /// <summary>Очистить холст</summary>
        public void Clear()
        {
            _canvas.Children.Clear();
            _shapes.Clear();
        }

        // === Вспомогательный метод ===

        private IShape ReplaceWith(IShape old, IShape decorated)
        {
            old.Erase(_canvas);
            int idx = _shapes.IndexOf(old);
            if (idx >= 0) _shapes[idx] = decorated;
            else          _shapes.Add(decorated);
            decorated.Draw(_canvas);
            return decorated;
        }
    }
}
