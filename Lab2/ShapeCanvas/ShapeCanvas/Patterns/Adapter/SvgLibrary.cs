using System.IO;

namespace ShapeCanvas.Patterns.Adapter
{
    // ==========================================================
    //  ADAPTER PATTERN — Adaptee #1 (Адаптируемый класс)
    //
    //  Несовместимая "сторонняя" библиотека для рендеринга SVG.
    //  Её методы НЕ совпадают с сигнатурой IExporter.Export().
    //  Мы не можем изменить этот класс — нужен адаптер.
    // ==========================================================
    public class SvgLibrary
    {
        // Метод с НЕСОВМЕСТИМОЙ сигнатурой — принимает SVG-строку
        public void RenderSvgToFile(string svgXmlContent, string filePath)
        {
            File.WriteAllText(filePath, svgXmlContent);
        }

        public string BuildSvgHeader(int width, int height) =>
            $"<svg width=\"{width}\" height=\"{height}\" " +
            $"xmlns=\"http://www.w3.org/2000/svg\">\n";

        public string BuildSvgFooter() => "</svg>";
    }
}
