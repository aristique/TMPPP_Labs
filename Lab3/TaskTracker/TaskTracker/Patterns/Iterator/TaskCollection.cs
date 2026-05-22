using System;
using System.Collections.Generic;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Iterator
{
    // ==========================================================
    //  ITERATOR PATTERN — Concrete Aggregate (конкретная коллекция)
    //
    //  Фабричные методы CreateIterator / CreateFilteredIterator
    //  создают итераторы над собой.
    // ==========================================================
    public class TaskCollection : ITaskCollection<TaskItem>
    {
        private readonly List<TaskItem> _items;

        public TaskCollection(IEnumerable<TaskItem> items)
            => _items = new List<TaskItem>(items);

        // Итератор без фильтра — обходит все элементы
        public ITaskIterator<TaskItem> CreateIterator()
            => new FilteredTaskIterator(_items, _ => true);

        // Итератор с фильтром — обходит только подходящие
        public ITaskIterator<TaskItem> CreateFilteredIterator(Func<TaskItem, bool> filter)
            => new FilteredTaskIterator(_items, filter);
    }
}
