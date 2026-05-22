using System.Collections.Generic;
using ShapeCanvas.Patterns.Composite;

namespace ShapeCanvas.Patterns.Adapter
{
    // ==========================================================
    //  ADAPTER PATTERN — Target (Целевой интерфейс)
    //
    //  Этот интерфейс ожидает НАШЕ приложение.
    //  Клиент (Facade, ViewModel) знает только об IExporter.
    //  О существовании SvgLibrary и JsonLibrary он не знает.
    // ==========================================================
    public interface IExporter
    {
        string FormatName { get; }
        void Export(IReadOnlyList<IShape> shapes, string outputPath);
    }
}
