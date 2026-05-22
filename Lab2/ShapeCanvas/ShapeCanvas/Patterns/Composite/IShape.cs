using System.Windows;
using System.Windows.Controls;

namespace ShapeCanvas.Patterns.Composite
{
    // ==========================================================
    //  COMPOSITE PATTERN — Component (Компонент)
    //
    //  Единый интерфейс для ВСЕХ объектов дерева:
    //    - Leaf (лист):      Circle, RectangleShape
    //    - Composite (узел): ShapeGroup
    //
    //  Ключевая идея: клиент работает с IShape, не зная,
    //  лист это или группа. Оба реализуют один интерфейс.
    // ==========================================================
    public interface IShape
    {
        /// <summary>Отображаемое имя фигуры (включает стек декораторов)</summary>
        string Name { get; }

        /// <summary>Нарисовать фигуру на холсте</summary>
        void Draw(Canvas canvas);

        /// <summary>Удалить фигуру с холста</summary>
        void Erase(Canvas canvas);

        /// <summary>
        /// Возвращает WPF-элемент для применения визуальных эффектов.
        /// Листья возвращают свой FrameworkElement.
        /// ShapeGroup возвращает null (нет единого элемента).
        /// </summary>
        FrameworkElement? GetElement();
    }
}
