using TaskTracker.Models;
using TaskTracker.Patterns.Observer;

namespace TaskTracker.Patterns.Command
{
    // ==========================================================
    //  COMMAND PATTERN — Concrete Command (удалить задачу)
    // ==========================================================
    public class DeleteTaskCommand : IAppCommand
    {
        private readonly TaskListSubject _subject;
        private readonly TaskItem        _task;

        public string Description => $"Удалить \"{_task.Title}\"";

        public DeleteTaskCommand(TaskListSubject subject, TaskItem task)
        {
            _subject = subject;
            _task    = task;
        }

        public void Execute() => _subject.RemoveTask(_task); // удалить
        public void Undo()    => _subject.AddTask(_task);    // вернуть обратно
    }
}
