using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ShapeCanvas.Patterns.Composite;

namespace ShapeCanvas.Patterns.Decorator
{
    public abstract class ShapeDecorator : IShape
    {
        protected readonly IShape _wrappee;

        protected ShapeDecorator(IShape shape) { _wrappee = shape; }

        public virtual string Name => _wrappee.Name;
        public virtual void Draw(Canvas c) => _wrappee.Draw(c);
        public virtual void Erase(Canvas c) => _wrappee.Erase(c);
        public virtual FrameworkElement? GetElement() => _wrappee.GetElement();

        // ← НОВЫЙ метод: рекурсивно собирает ВСЕ FrameworkElement из дерева
        protected IEnumerable<FrameworkElement> GetAllElements(IShape shape)
        {
            if (shape is ShapeGroup group)
            {
                // Группа — рекурсивно обходим всех детей
                foreach (var child in group.Children)
                    foreach (var el in GetAllElements(child))
                        yield return el;
            }
            else if (shape is ShapeDecorator decorator)
            {
                // Декоратор — спускаемся к обёрнутому объекту
                foreach (var el in GetAllElements(decorator._wrappee))
                    yield return el;
            }
            else
            {
                // Лист — возвращаем его элемент
                var el = shape.GetElement();
                if (el != null) yield return el;
            }
        }
    }
}