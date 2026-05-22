using System;
using System.Windows.Controls;

namespace ShapeCanvas.Patterns.Proxy
{
    // ==========================================================
    //  PROXY PATTERN — Proxy (Заместитель / Virtual Proxy)
    //
    //  Реализует ТОТ ЖЕ интерфейс IImageShape.
    //  RealImageShape создаётся ЛЕНИВО — только при первом Display().
    //
    //  Добавленное поведение (сверх делегирования):
    //    1. Ленивая инициализация (Lazy Initialization)
    //    2. Кэширование (повторные вызовы используют _realImage)
    //    3. Логирование всех обращений (OnAccess event)
    //
    //  Клиент получает IImageShape и не знает: прокси это или нет.
    // ==========================================================
    public class ImageProxy : IImageShape
    {
        // Реальный объект — создаётся лениво (null до первого вызова)
        private RealImageShape? _realImage;

        public string ImagePath { get; }

        // Событие для отправки лог-сообщений в UI
        public event Action<string>? OnAccess;

        public ImageProxy(string imagePath)
        {
            ImagePath = imagePath;
            // RealImageShape НЕ создаётся здесь — только при Display()
            OnAccess?.Invoke($"Proxy создан для: {System.IO.Path.GetFileName(imagePath)}");
        }

        public void Display(Canvas canvas, double x, double y)
        {
            if (_realImage == null)
            {
                // Первый вызов — создаём RealSubject (ленивая инициализация)
                OnAccess?.Invoke($"[Proxy] 1й вызов → создаём RealImageShape ({ImagePath})");
                _realImage = new RealImageShape(ImagePath);
                OnAccess?.Invoke($"[Proxy] RealImageShape загружен и закэширован");
            }
            else
            {
                // Повторный вызов — используем кэш без повторной загрузки
                OnAccess?.Invoke($"[Proxy] Повторный вызов → кэш, загрузка пропущена");
            }

            // Делегируем реальному объекту
            _realImage.Display(canvas, x, y);
        }
    }
}
