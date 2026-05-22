namespace TaskTracker.Patterns.Observer
{
    // ==========================================================
    //  OBSERVER PATTERN — Observer (интерфейс наблюдателя)
    //
    //  Все конкретные наблюдатели реализуют этот интерфейс.
    //  Subject знает только об ITaskObserver — не о конкретных классах.
    // ==========================================================
    public interface ITaskObserver
    {
        void Update(string eventType, object? data);
    }
}
