using TaskTracker.Models;
using TaskTracker.Patterns.Observer;

namespace TaskTracker.Patterns.Command
{
    // ==========================================================
    //  COMMAND PATTERN — Concrete Command (добавить задачу)
    //
    //  Execute: добавляет задачу в Subject
    //  Undo:    удаляет её обратно
    //
    //  Хранит все данные, нужные для выполнения и отмены.
    // ==========================================================
    public class AddTaskCommand : IAppCommand
    {
        private readonly TaskListSubject _subject; // Receiver
        private readonly TaskItem        _task;

        public string Description => $"Добавить \"{_task.Title}\"";

        public AddTaskCommand(TaskListSubject subject, TaskItem task)
        {
            _subject = subject;
            _task    = task;
        }

        public void Execute() => _subject.AddTask(_task);    // ← Receiver выполняет
        public void Undo()    => _subject.RemoveTask(_task); // ← Receiver отменяет
    }
}
