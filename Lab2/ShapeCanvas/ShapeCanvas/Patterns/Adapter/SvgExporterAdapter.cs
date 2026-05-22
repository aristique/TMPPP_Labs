using System.Collections.Generic;
using System.Linq;
using System.Text;
using ShapeCanvas.Patterns.Composite;

namespace ShapeCanvas.Patterns.Adapter
{
    // ==========================================================
    //  ADAPTER PATTERN — Adapter для SVG
    //
    //  РЕАЛИЗУЕТ целевой интерфейс IExporter (нужен клиенту).
    //  СОДЕРЖИТ ссылку на Adaptee — SvgLibrary (несовместимый класс).
    //
    //  В методе Export():
    //    1. Преобразует List<IShape> → SVG-строку  (адаптация данных)
    //    2. Вызывает несовместимый SvgLibrary.RenderSvgToFile()
    //
    //  Клиент видит только IExporter и не знает о SvgLibrary.
    // ==========================================================
    public class SvgExporterAdapter : IExporter
    {
        private readonly SvgLibrary _svgLibrary; // Adaptee

        public string FormatName => "SVG";

        public SvgExporterAdapter()
        {
            _svgLibrary = new SvgLibrary();
        }

        // Целевой метод IExporter — адаптирует вызов к SvgLibrary
        public void Export(IReadOnlyList<IShape> shapes, string outputPath)
        {
            var sb = new StringBuilder();

            // 1. Адаптируем: строим SVG-XML из наших IShape-объектов
            sb.Append(_svgLibrary.BuildSvgHeader(800, 600));
            foreach (var shape in shapes)
                sb.AppendLine(ToSvgElement(shape));
            sb.Append(_svgLibrary.BuildSvgFooter());

            // 2. Вызываем несовместимый метод Adaptee
            _svgLibrary.RenderSvgToFile(sb.ToString(), outputPath);
        }

        private string ToSvgElement(IShape shape)
        {
            return shape switch
            {
                CircleShape    _ => "  <circle cx=\"100\" cy=\"100\" r=\"40\" fill=\"cornflowerblue\"/>",
                RectangleShape _ => "  <rect x=\"200\" y=\"80\" width=\"120\" height=\"70\" fill=\"tomato\"/>",
                ShapeGroup     g => string.Join("\n", g.Children.Select(ToSvgElement)),
                _              =>  $"  <!-- {shape.Name} -->"
            };
        }
    }
}
