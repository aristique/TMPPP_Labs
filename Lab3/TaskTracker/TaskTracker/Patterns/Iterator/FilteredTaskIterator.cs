using System;
using System.Collections.Generic;
using System.Linq;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Iterator
{
    // ==========================================================
    //  ITERATOR PATTERN — Concrete Iterator
    //
    //  Обходит только те элементы, которые удовлетворяют фильтру.
    //  Позиция _position — внутреннее состояние итератора.
    //
    //  Клиент использует HasNext()/Next() и не знает:
    //    - сколько элементов в коллекции
    //    - как они хранятся
    //    - каков критерий фильтрации
    // ==========================================================
    public class FilteredTaskIterator : ITaskIterator<TaskItem>
    {
        private readonly List<TaskItem> _filtered;
        private int _position = -1; // текущая позиция (-1 = до начала)

        public FilteredTaskIterator(IEnumerable<TaskItem> tasks,
                                    Func<TaskItem, bool>   filter)
        {
            // Фильтруем один раз при создании
            _filtered = tasks.Where(filter).ToList();
        }

        public bool HasNext() => _position < _filtered.Count - 1;

        public TaskItem Next()
        {
            _position++;
            return _filtered[_position]; // возвращаем текущий и сдвигаем позицию
        }

        public void Reset() => _position = -1;

        public int Count => _filtered.Count;
    }
}
