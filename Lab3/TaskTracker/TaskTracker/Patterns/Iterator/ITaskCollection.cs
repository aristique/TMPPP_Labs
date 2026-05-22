using System;

namespace TaskTracker.Patterns.Iterator
{
    // ==========================================================
    //  ITERATOR PATTERN — Aggregate (интерфейс коллекции)
    //
    //  Коллекция умеет создавать итераторы над собой.
    // ==========================================================
    public interface ITaskCollection<T>
    {
        ITaskIterator<T> CreateIterator();
        ITaskIterator<T> CreateFilteredIterator(Func<T, bool> filter);
    }
}
