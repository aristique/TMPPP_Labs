using System.Collections.Generic;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Observer
{
    // ==========================================================
    //  OBSERVER PATTERN — Subject (издатель / наблюдаемый)
    //
    //  Хранит список наблюдателей и уведомляет их при изменениях.
    //  Attach/Detach — управление подпиской.
    //  Notify — рассылка уведомлений всем подписчикам.
    // ==========================================================
    public class TaskListSubject
    {
        // Список подписанных наблюдателей
        private readonly List<ITaskObserver> _observers = new();
        private readonly List<TaskItem>      _tasks     = new();

        public IReadOnlyList<TaskItem> Tasks => _tasks;

        // === Управление подпиской ===
        public void Attach(ITaskObserver observer) => _observers.Add(observer);
        public void Detach(ITaskObserver observer) => _observers.Remove(observer);

        // === Уведомление всех подписчиков ===
        private void Notify(string eventType, object? data = null)
        {
            foreach (var observer in _observers)
                observer.Update(eventType, data);
        }

        // === Методы изменения состояния — каждый вызывает Notify ===

        public void AddTask(TaskItem task)
        {
            _tasks.Add(task);
            Notify("TaskAdded", task);      // ← уведомляем всех наблюдателей
        }

        public void RemoveTask(TaskItem task)
        {
            _tasks.Remove(task);
            Notify("TaskRemoved", task);    // ← уведомляем всех наблюдателей
        }

        public void CompleteTask(TaskItem task)
        {
            task.Status = WorkStatus.Completed;
            Notify("TaskCompleted", task);  // ← уведомляем всех наблюдателей
        }

        public void UncompleteTask(TaskItem task)
        {
            task.Status = WorkStatus.Pending;
            Notify("TaskUncompleted", task);
        }
    }
}
