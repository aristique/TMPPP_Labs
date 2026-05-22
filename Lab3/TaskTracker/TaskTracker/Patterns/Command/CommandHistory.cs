using System.Collections.Generic;

namespace TaskTracker.Patterns.Command
{
    // ==========================================================
    //  COMMAND PATTERN — Invoker (инициатор / история команд)
    //
    //  Хранит стек выполненных команд.
    //  Execute() — выполняет команду и кладёт в стек.
    //  Undo()    — извлекает последнюю команду и отменяет её.
    //  Redo()    — повторяет отменённую команду.
    //
    //  Invoker не знает о конкретных командах — только IAppCommand.
    // ==========================================================
    public class CommandHistory
    {
        private readonly Stack<IAppCommand> _history   = new(); // выполненные
        private readonly Stack<IAppCommand> _redoStack = new(); // отменённые

        public bool CanUndo => _history.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public void Execute(IAppCommand command)
        {
            command.Execute();
            _history.Push(command);
            _redoStack.Clear(); // новое действие сбрасывает redo-стек
        }

        public string? Undo()
        {
            if (!CanUndo) return null;
            var cmd = _history.Pop();
            cmd.Undo();                  // ← отменяем действие
            _redoStack.Push(cmd);
            return $"[Command] Undo: {cmd.Description}";
        }

        public string? Redo()
        {
            if (!CanRedo) return null;
            var cmd = _redoStack.Pop();
            cmd.Execute();               // ← повторяем действие
            _history.Push(cmd);
            return $"[Command] Redo: {cmd.Description}";
        }
    }
}
