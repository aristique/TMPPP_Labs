using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns.TemplateMethod
{
    // TEMPLATE METHOD — Concrete Class #2
    // Реализует шаги алгоритма для формата CSV
    public class CsvExporter : TaskExporter
    {
        public override string FormatName    => "CSV";
        public override string FileExtension => ".csv";

        protected override void WriteHeader(StringBuilder sb)
            => sb.AppendLine("Title,Priority,Status,CreatedAt");

        protected override void WriteTask(StringBuilder sb, TaskItem task)
            => sb.AppendLine($"\"{task.Title}\",{task.Priority},{task.Status},{task.CreatedAt:yyyy-MM-dd}");

        protected override void WriteFooter(StringBuilder sb) { } // CSV не нужен футер
    }
}
