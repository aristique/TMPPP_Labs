using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskTracker.Models;
using TaskTracker.Patterns.Command;
using TaskTracker.Patterns.Iterator;
using TaskTracker.Patterns.Observer;
using TaskTracker.Patterns.Strategy;
using TaskTracker.Patterns.TemplateMethod;

namespace TaskTracker.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // === OBSERVER ===
        private readonly TaskListSubject    _subject        = new();
        private readonly StatsPanelObserver _statsObserver  = new();
        private readonly LogObserver        _logObserver    = new();

        // === COMMAND ===
        private readonly CommandHistory _history = new();

        // === STRATEGY ===
        private readonly TaskSorter          _sorter;
        private readonly List<ISortStrategy> _strategies;

        // === TEMPLATE METHOD ===
        private readonly List<TaskExporter> _exporters;

        // === UI-привязки ===
        [ObservableProperty] private ObservableCollection<TaskItem> tasks = new();
        [ObservableProperty] private TaskItem?  selectedTask;
        [ObservableProperty] private string     newTaskTitle    = "";
        [ObservableProperty] private Priority   newTaskPriority = Priority.Medium;
        [ObservableProperty] private int        totalCount;
        [ObservableProperty] private int        completedCount;
        [ObservableProperty] private int        pendingCount;
        [ObservableProperty] private string     iteratorResult  = "";
        [ObservableProperty] private string     selectedStrategyName = "";

        // Лог — напрямую из LogObserver
        public ObservableCollection<string> EventLog => _logObserver.Entries;

        // Списки для ComboBox
        public List<Priority>   Priorities     { get; } = Enum.GetValues<Priority>().ToList();
        public List<string>     StrategyNames  { get; private set; } = new();

        public MainViewModel()
        {
            // === Подключаем наблюдателей к Subject ===
            _subject.Attach(_statsObserver);  // Observer #1
            _subject.Attach(_logObserver);    // Observer #2
            _statsObserver.StatsChanged += RefreshStats;

            // === Стратегии сортировки ===
            _strategies = new List<ISortStrategy>
            {
                new SortByName(),
                new SortByPriority(),
                new SortByDate()
            };
            _sorter = new TaskSorter(_strategies[0]);
            StrategyNames = _strategies.Select(s => s.Name).ToList();
            SelectedStrategyName = _strategies[0].Name;

            // === Экспортёры (Template Method) ===
            _exporters = new List<TaskExporter>
            {
                new TxtExporter(),
                new CsvExporter(),
                new HtmlExporter()
            };

            // Начальные данные
            SilentAdd("Изучить паттерн Observer",        Priority.High);
            SilentAdd("Реализовать Command + Undo/Redo",  Priority.High);
            SilentAdd("Написать стратегии сортировки",    Priority.Medium);
            SilentAdd("Сделать кастомный Iterator",       Priority.Medium);
            SilentAdd("Реализовать Template Method",      Priority.Low);
        }

        // ====================================================
        //  COMMAND PATTERN — добавление задачи
        // ====================================================
        [RelayCommand]
        private void AddTask()
        {
            if (string.IsNullOrWhiteSpace(NewTaskTitle)) return;
            var task = new TaskItem(NewTaskTitle.Trim(), NewTaskPriority);
            var cmd  = new AddTaskCommand(_subject, task);
            _history.Execute(cmd);
            AddLog($"[Command] Execute → {cmd.Description}");
            NewTaskTitle = "";
            RefreshList();
        }

        [RelayCommand]
        private void DeleteTask()
        {
            if (SelectedTask == null) return;
            var cmd = new DeleteTaskCommand(_subject, SelectedTask);
            _history.Execute(cmd);
            AddLog($"[Command] Execute → {cmd.Description}");
            RefreshList();
        }

        [RelayCommand]
        private void CompleteTask()
        {
            if (SelectedTask == null || SelectedTask.Status == WorkStatus.Completed) return;
            var cmd = new CompleteTaskCommand(_subject, SelectedTask);
            _history.Execute(cmd);
            AddLog($"[Command] Execute → {cmd.Description}");
            RefreshList();
        }

        [RelayCommand]
        private void UndoCommand()
        {
            var msg = _history.Undo();
            if (msg != null) AddLog(msg);
            RefreshStats();
            RefreshList();
        }

        [RelayCommand]
        private void RedoCommand()
        {
            var msg = _history.Redo();
            if (msg != null) AddLog(msg);
            RefreshStats();
            RefreshList();
        }

        // ====================================================
        //  STRATEGY PATTERN — выбор алгоритма сортировки
        // ====================================================
        [RelayCommand]
        private void SetStrategy(string name)
        {
            var s = _strategies.FirstOrDefault(x => x.Name == name);
            if (s == null) return;
            _sorter.SetStrategy(s);
            SelectedStrategyName = name;
            AddLog($"[Strategy] Алгоритм изменён → {name}");
            RefreshList();
        }

        // ====================================================
        //  ITERATOR PATTERN — обход с фильтром
        // ====================================================
        [RelayCommand]
        private void IteratePending()
        {
            var col      = new TaskCollection(_subject.Tasks);
            var iterator = col.CreateFilteredIterator(t => t.Status == WorkStatus.Pending);
            var sb       = new StringBuilder("[Iterator] Незавершённые задачи:\n");
            int i        = 1;
            while (iterator.HasNext())
            {
                var t = iterator.Next();
                sb.AppendLine($"  {i++}. {t.Title} [{t.Priority}]");
            }
            IteratorResult = sb.ToString();
            AddLog($"[Iterator] FilteredIterator(Pending) → найдено: {i - 1}");
        }

        [RelayCommand]
        private void IterateHighPriority()
        {
            var col      = new TaskCollection(_subject.Tasks);
            var iterator = col.CreateFilteredIterator(t => t.Priority == Priority.High);
            var sb       = new StringBuilder("[Iterator] High Priority задачи:\n");
            int i        = 1;
            while (iterator.HasNext())
            {
                var t = iterator.Next();
                sb.AppendLine($"  {i++}. {t.Title} [{t.Status}]");
            }
            IteratorResult = sb.ToString();
            AddLog($"[Iterator] FilteredIterator(High) → найдено: {i - 1}");
        }

        // ====================================================
        //  TEMPLATE METHOD PATTERN — экспорт
        // ====================================================
        [RelayCommand]
        private void ExportTxt()  => DoExport("TXT");
        [RelayCommand]
        private void ExportCsv()  => DoExport("CSV");
        [RelayCommand]
        private void ExportHtml() => DoExport("HTML");

        private void DoExport(string format)
        {
            var exporter = _exporters.FirstOrDefault(e => e.FormatName == format);
            if (exporter == null) return;

            // Template Method вызывается здесь — один метод, три разные реализации шагов
            var content = exporter.Export(_subject.Tasks);
            var path    = $"tasks{exporter.FileExtension}";
            System.IO.File.WriteAllText(path, content);

            AddLog($"[Template Method] {exporter.GetType().Name}.Export() →");
            AddLog($"  WriteHeader() + WriteTask()×{_subject.Tasks.Count} + WriteFooter()");
            AddLog($"  Файл сохранён: {path}");
        }

        // ====================================================
        //  Вспомогательные
        // ====================================================
        private void SilentAdd(string title, Priority priority)
        {
            var cmd = new AddTaskCommand(_subject, new TaskItem(title, priority));
            _history.Execute(cmd);
            RefreshList();
        }

        private void RefreshList()
        {
            var sorted = _sorter.Sort(_subject.Tasks);
            Tasks = new ObservableCollection<TaskItem>(sorted);
        }

        private void RefreshStats()
        {
            TotalCount     = _statsObserver.TotalCount;
            CompletedCount = _statsObserver.CompletedCount;
            PendingCount   = _statsObserver.PendingCount;
        }

        private void AddLog(string msg) =>
            _logObserver.AddEntry(msg);
    }
}
