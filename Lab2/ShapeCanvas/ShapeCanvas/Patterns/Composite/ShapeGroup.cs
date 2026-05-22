using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ShapeCanvas.Patterns.Composite
{
    // ==========================================================
    //  COMPOSITE PATTERN — Composite (Составной объект)
    //
    //  Хранит коллекцию дочерних IShape (листья или другие группы).
    //  Реализует ТОТ ЖЕ интерфейс IShape — клиент не различает
    //  лист и группу. Это и есть суть паттерна Composite.
    //
    //  Методы Add/RemoveChild управляют деревом.
    //  Draw()/Erase() рекурсивно вызываются на всех детях.
    // ==========================================================
    public class ShapeGroup : IShape
    {
        // Дочерние компоненты (могут быть листьями или группами)
        private readonly List<IShape> _children = new();

        public string Name { get; }

        // Только для TreeView — позволяет просматривать детей
        public IReadOnlyList<IShape> Children => _children;

        public ShapeGroup(string name = "Group")
        {
            Name = name;
        }

        // === Методы управления деревом ===

        /// <summary>Добавить дочерний компонент в группу</summary>
        public void Add(IShape shape) => _children.Add(shape);

        /// <summary>Удалить дочерний компонент из группы</summary>
        public void RemoveChild(IShape shape) => _children.Remove(shape);

        // === Реализация IShape — рекурсивный обход ===

        /// <summary>
        /// Рекурсивно вызывает Draw() на каждом потомке.
        /// Клиент вызывает group.Draw(canvas) и не знает о вложенности.
        /// </summary>
        public void Draw(Canvas canvas)
        {
            foreach (var child in _children)
                child.Draw(canvas);  // рекурсия
        }

        /// <summary>Рекурсивно удаляет всех потомков с холста</summary>
        public void Erase(Canvas canvas)
        {
            foreach (var child in _children)
                child.Erase(canvas);  // рекурсия
        }

        /// <summary>
        /// У группы нет единого WPF-элемента — возвращаем null.
        /// Декораторы, получив null, просто пропускают применение эффекта.
        /// </summary>
        public FrameworkElement? GetElement() => null;
    }
}
