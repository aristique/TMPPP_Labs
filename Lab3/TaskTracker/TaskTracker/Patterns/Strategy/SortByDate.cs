using System.Collections.Generic;
using System.Linq;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Strategy
{
    // STRATEGY PATTERN — Concrete Strategy #3
    public class SortByDate : ISortStrategy
    {
        public string Name => "По дате (новые → старые)";
        public List<TaskItem> Sort(IEnumerable<TaskItem> tasks)
            => tasks.OrderByDescending(t => t.CreatedAt).ToList();
    }
}
