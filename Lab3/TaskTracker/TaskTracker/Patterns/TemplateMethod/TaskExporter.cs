using System.Collections.Generic;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Patterns.TemplateMethod
{
    // ==========================================================
    //  TEMPLATE METHOD PATTERN — Abstract Class
    //
    //  Export() — это и есть Template Method.
    //  Он определяет СКЕЛЕТ алгоритма экспорта:
    //    1. WriteHeader  — написать заголовок
    //    2. WriteTask    — написать каждую задачу (в цикле)
    //    3. WriteFooter  — написать подвал
    //
    //  Порядок шагов ФИКСИРОВАН и не переопределяется.
    //  Конкретные подклассы реализуют только сами шаги.
    // ==========================================================
    public abstract class TaskExporter
    {
        /// <summary>
        /// TEMPLATE METHOD — скелет алгоритма.
        /// Не переопределяется в подклассах (логически final).
        /// </summary>
        public string Export(IEnumerable<TaskItem> tasks)
        {
            var sb = new StringBuilder();
            WriteHeader(sb);                    // шаг 1
            foreach (var task in tasks)
                WriteTask(sb, task);            // шаг 2 (повторяется)
            WriteFooter(sb);                    // шаг 3
            return sb.ToString();
        }

        // === Абстрактные шаги — переопределяются в каждом подклассе ===
        protected abstract void WriteHeader(StringBuilder sb);
        protected abstract void WriteTask(StringBuilder sb, TaskItem task);
        protected abstract void WriteFooter(StringBuilder sb);

        public abstract string FormatName     { get; }
        public abstract string FileExtension  { get; }
    }
}
