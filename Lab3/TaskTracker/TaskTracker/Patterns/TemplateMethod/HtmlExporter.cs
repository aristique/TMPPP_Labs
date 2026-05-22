using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns.TemplateMethod
{
    // TEMPLATE METHOD — Concrete Class #3
    // Реализует шаги алгоритма для формата HTML
    public class HtmlExporter : TaskExporter
    {
        public override string FormatName    => "HTML";
        public override string FileExtension => ".html";

        protected override void WriteHeader(StringBuilder sb) => sb.AppendLine(
            "<!DOCTYPE html><html><head><meta charset='utf-8'>" +
            "<style>body{font-family:sans-serif}table{border-collapse:collapse;width:100%}" +
            "td,th{border:1px solid #ccc;padding:8px}th{background:#4a90d9;color:white}" +
            ".completed{color:green}.pending{color:orange}</style></head><body>" +
            "<h2>Task Report</h2><table><tr><th>Title</th><th>Priority</th><th>Status</th><th>Date</th></tr>");

        protected override void WriteTask(StringBuilder sb, TaskItem task) =>
            sb.AppendLine($"<tr><td>{task.Title}</td><td>{task.Priority}</td>" +
                         $"<td class='{task.Status.ToString().ToLower()}'>{task.Status}</td>" +
                         $"<td>{task.CreatedAt:dd.MM.yyyy}</td></tr>");

        protected override void WriteFooter(StringBuilder sb)
            => sb.AppendLine("</table></body></html>");
    }
}
