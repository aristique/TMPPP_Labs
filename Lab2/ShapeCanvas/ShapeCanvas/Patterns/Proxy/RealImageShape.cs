using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace ShapeCanvas.Patterns.Proxy
{
    // ==========================================================
    //  PROXY PATTERN — RealSubject (Реальный субъект)
    //
    //  Тяжёлый объект: загружает изображение с диска в конструкторе.
    //  Его создание — дорогостоящая операция (Thread.Sleep имитирует это).
    //  Именно поэтому ImageProxy откладывает создание до первого Display().
    // ==========================================================
    public class RealImageShape : IImageShape
    {
        private BitmapImage? _bitmap;
        public string ImagePath { get; }

        public RealImageShape(string imagePath)
        {
            ImagePath = imagePath;
            LoadFromDisk(); // тяжёлая операция!
        }

        private void LoadFromDisk()
        {
            // Имитируем долгую загрузку с диска
            Thread.Sleep(300);

            try
            {
                _bitmap = new BitmapImage(new Uri(ImagePath, UriKind.Absolute));
            }
            catch
            {
                _bitmap = null; // файл не найден — не критично
            }
        }

        public void Display(Canvas canvas, double x, double y)
        {
            if (_bitmap == null) return;

            var img = new System.Windows.Controls.Image
            {
                Source = _bitmap,
                Width  = 100,
                Height = 100
            };
            Canvas.SetLeft(img, x);
            Canvas.SetTop(img, y);
            canvas.Children.Add(img);
        }
    }
}
