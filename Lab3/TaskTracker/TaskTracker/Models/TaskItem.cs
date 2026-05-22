using System;

namespace TaskTracker.Models
{
    public enum Priority   { Low, Medium, High }
    public enum WorkStatus { Pending, Completed }

    public class TaskItem
    {
        public string     Title     { get; set; }
        public Priority   Priority  { get; set; }
        public WorkStatus Status { get; set; }
        public DateTime   CreatedAt { get; init; }

        public TaskItem(string title, Priority priority = Priority.Medium)
        {
            Title     = title;
            Priority  = priority;
            Status    = WorkStatus.Pending;
            CreatedAt = DateTime.Now;
        }

        public override string ToString() =>
            $"[{Status}] {Title} | {Priority} | {CreatedAt:dd.MM HH:mm}";
    }
}
