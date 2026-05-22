using System;
using System.Collections.ObjectModel;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Observer
{
    // ==========================================================
    //  OBSERVER PATTERN — Concrete Observer #2
    //
    //  Реагирует на события Subject и ведёт лог всех изменений.
    //  Независим от StatsPanelObserver — каждый наблюдатель
    //  реагирует по-своему на одно и то же событие.
    // ==========================================================
    public class LogObserver : ITaskObserver
    {
        public ObservableCollection<string> Entries { get; } = new();

        public void Update(string eventType, object? data)
        {
            var name = data is TaskItem t ? $"\"{t.Title}\"" : "";
            var msg = eventType switch
            {
                "TaskAdded"       => $"[Observer] ✚ Задача {name} добавлена",
                "TaskRemoved"     => $"[Observer] ✖ Задача {name} удалена",
                "TaskCompleted"   => $"[Observer] ✔ Задача {name} выполнена",
                "TaskUncompleted" => $"[Observer] ↩ Задача {name} возвращена в Pending",
                _                 => $"[Observer] Событие: {eventType}"
            };
            Entries.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {msg}");
        }

        public void AddEntry(string msg) =>
            Entries.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {msg}");
    }
}
