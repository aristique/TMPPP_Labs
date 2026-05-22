using System.Collections.Generic;
using System.Linq;
using TaskTracker.Models;

namespace TaskTracker.Patterns.Strategy
{
    // STRATEGY PATTERN — Concrete Strategy #1
    public class SortByName : ISortStrategy
    {
        public string Name => "По названию (A → Z)";
        public List<TaskItem> Sort(IEnumerable<TaskItem> tasks)
            => tasks.OrderBy(t => t.Title).ToList();
    }
}
