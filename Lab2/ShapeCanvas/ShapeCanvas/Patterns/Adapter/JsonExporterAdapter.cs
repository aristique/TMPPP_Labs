using System.Collections.Generic;
using System.Linq;
using ShapeCanvas.Patterns.Composite;

namespace ShapeCanvas.Patterns.Adapter
{
    // ==========================================================
    //  ADAPTER PATTERN — Adapter для JSON
    //
    //  Адаптирует JsonLibrary под интерфейс IExporter.
    // ==========================================================
    public class JsonExporterAdapter : IExporter
    {
        private readonly JsonLibrary _jsonLibrary; // Adaptee

        public string FormatName => "JSON";

        public JsonExporterAdapter()
        {
            _jsonLibrary = new JsonLibrary();
        }

        public void Export(IReadOnlyList<IShape> shapes, string outputPath)
        {
            // 1. Адаптируем: преобразуем IShape-объекты в анонимный DTO
            var data = shapes.Select(s => new
            {
                name = s.Name,
                type = s.GetType().Name
            }).ToList();

            // 2. Вызываем несовместимый метод Adaptee
            _jsonLibrary.WriteObjectToJson(data, outputPath);
        }
    }
}
