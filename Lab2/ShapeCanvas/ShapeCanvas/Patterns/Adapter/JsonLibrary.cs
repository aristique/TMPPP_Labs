using System.IO;
using Newtonsoft.Json;

namespace ShapeCanvas.Patterns.Adapter
{
    // ==========================================================
    //  ADAPTER PATTERN — Adaptee #2 (Адаптируемый класс)
    //
    //  Несовместимая "сторонняя" библиотека для JSON-сериализации.
    //  Метод WriteObjectToJson() не совпадает с IExporter.Export().
    // ==========================================================
    public class JsonLibrary
    {
        // Метод с НЕСОВМЕСТИМОЙ сигнатурой — принимает object
        public void WriteObjectToJson(object data, string filePath,
                                      bool prettyPrint = true)
        {
            var settings = new JsonSerializerSettings
            {
                Formatting = prettyPrint ? Formatting.Indented : Formatting.None
            };
            File.WriteAllText(filePath, JsonConvert.SerializeObject(data, settings));
        }
    }
}
