namespace TaskTracker.Patterns.Command
{
    // ==========================================================
    //  COMMAND PATTERN — Command (интерфейс команды)
    //
    //  Каждая команда инкапсулирует действие и его отмену.
    //  Execute() — выполнить, Undo() — отменить.
    //  Description — для отображения в логе.
    //
    //  Назван IAppCommand чтобы не путать с WPF ICommand.
    // ==========================================================
    public interface IAppCommand
    {
        string Description { get; }
        void Execute();
        void Undo();
    }
}
