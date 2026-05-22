using TaskTracker.Models;
using TaskTracker.Patterns.Observer;

namespace TaskTracker.Patterns.Command
{
    // ==========================================================
    //  COMMAND PATTERN — Concrete Command (выполнить задачу)
    // ==========================================================
    public class CompleteTaskCommand : IAppCommand
    {
        private readonly TaskListSubject _subject;
        private readonly TaskItem        _task;

        public string Description => $"Выполнить \"{_task.Title}\"";

        public CompleteTaskCommand(TaskListSubject subject, TaskItem task)
        {
            _subject = subject;
            _task    = task;
        }

        public void Execute() => _subject.CompleteTask(_task);   // отметить выполненной
        public void Undo()    => _subject.UncompleteTask(_task); // вернуть в Pending
    }
}
