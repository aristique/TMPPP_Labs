using System.Collections.Generic;
using System.Linq;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Strategy
{
    // STRATEGY PATTERN — Concrete Strategy #2
    public class SortByPriority : ISortStrategy
    {
        public string Name => "По приоритету (High → Low)";
        public List<TaskItem> Sort(IEnumerable<TaskItem> tasks)
            => tasks.OrderByDescending(t => (int)t.Priority).ToList();
    }
}
