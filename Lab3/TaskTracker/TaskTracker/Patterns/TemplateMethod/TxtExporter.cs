using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns.TemplateMethod
{
    // TEMPLATE METHOD — Concrete Class #1
    // Реализует шаги алгоритма для формата TXT
    public class TxtExporter : TaskExporter
    {
        public override string FormatName    => "TXT";
        public override string FileExtension => ".txt";

        protected override void WriteHeader(StringBuilder sb)
            => sb.AppendLine("========== TASK REPORT ==========\n");

        protected override void WriteTask(StringBuilder sb, TaskItem task)
            => sb.AppendLine($"  [{(task.Status == WorkStatus.Completed ? "✔" : " ")}] " +
                             $"{task.Title,-30} | {task.Priority,-6} | {task.CreatedAt:dd.MM.yyyy}");

        protected override void WriteFooter(StringBuilder sb)
            => sb.AppendLine("\n========== END OF REPORT ==========");
    }
}
