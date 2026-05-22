using System.Windows.Controls;

namespace ShapeCanvas.Patterns.Proxy
{
    // ==========================================================
    //  PROXY PATTERN — Subject (Интерфейс субъекта)
    //
    //  Общий интерфейс для RealImageShape и ImageProxy.
    //  Клиент работает ТОЛЬКО с этим интерфейсом,
    //  не зная — перед ним прокси или реальный объект.
    // ==========================================================
    public interface IImageShape
    {
        string ImagePath { get; }
        void Display(Canvas canvas, double x, double y);
    }
}
