using System.Collections.Generic;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Strategy
{
    // ==========================================================
    //  STRATEGY PATTERN — Context (контекст)
    //
    //  Хранит ссылку на текущую стратегию (_strategy).
    //  SetStrategy() — меняет алгоритм в runtime без изменения кода.
    //  Sort() — делегирует выполнение текущей стратегии.
    //
    //  Context не знает ЧТО именно делает стратегия — только вызывает Sort().
    // ==========================================================
    public class TaskSorter
    {
        private ISortStrategy _strategy; // текущая стратегия

        public TaskSorter(ISortStrategy strategy) => _strategy = strategy;

        /// <summary>Сменить алгоритм сортировки в runtime</summary>
        public void SetStrategy(ISortStrategy strategy) => _strategy = strategy;

        public string CurrentStrategyName => _strategy.Name;

        /// <summary>Делегирует сортировку текущей стратегии</summary>
        public List<TaskItem> Sort(IEnumerable<TaskItem> tasks)
            => _strategy.Sort(tasks); // ← делегирование стратегии
    }
}
