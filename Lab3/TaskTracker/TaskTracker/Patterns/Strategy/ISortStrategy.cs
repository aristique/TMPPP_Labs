using System.Collections.Generic;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Strategy
{
    // ==========================================================
    //  STRATEGY PATTERN — Strategy (интерфейс стратегии)
    //
    //  Общий интерфейс для всех алгоритмов сортировки.
    //  Context (TaskSorter) работает только через этот интерфейс.
    // ==========================================================
    public interface ISortStrategy
    {
        string Name { get; }
        List<TaskItem> Sort(IEnumerable<TaskItem> tasks);
    }
}
