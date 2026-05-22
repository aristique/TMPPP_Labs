using System;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Observer
{
    // ==========================================================
    //  OBSERVER PATTERN — Concrete Observer #1
    //
    //  Реагирует на события Subject и обновляет счётчики статистики.
    //  Не знает об источнике — только получает Update().
    // ==========================================================
    public class StatsPanelObserver : ITaskObserver
    {
        public int TotalCount     { get; private set; }
        public int CompletedCount { get; private set; }
        public int PendingCount   => TotalCount - CompletedCount;

        // Событие для обновления UI (Observer уведомляет ViewModel)
        public event Action? StatsChanged;

        public void Update(string eventType, object? data)
        {
            switch (eventType)
            {
                case "TaskAdded":
                    TotalCount++;
                    break;
                case "TaskRemoved":
                    TotalCount--;
                    if (data is TaskItem t && t.Status == WorkStatus.Completed)
                        CompletedCount--;
                    break;
                case "TaskCompleted":
                    CompletedCount++;
                    break;
                case "TaskUncompleted":
                    CompletedCount--;
                    break;
            }
            StatsChanged?.Invoke(); // ← уведомляем UI об изменении статистики
        }
    }
}
