using TimePlanner.Core.Abstractions;
using TimePlanner.Core.Domain;

namespace TimePlanner.Core.Tests;

// Sadece testlerde kullanılan sahte kayıt sınıfı: veriyi bellekte (listede) tutar.
public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new();

    public void AddTask(TaskItem item)
    {
        _tasks.Add(item);
    }

    public TaskItem? GetById(int id)
    {
        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    public void DeleteTask(int id)
    {
        var task = GetById(id);
        if (task != null)
        {
            _tasks.Remove(task);
        }
    }

    // Id ve CreatedAtUtc kopyalanmaz: değişmemeleri gerekir.
    public void UpdateTask(int id, TaskItem item)
    {
        var task = GetById(id);
        if (task == null) return;

        task.Title = item.Title;
        task.Date = item.Date;
        task.CategoryId = item.CategoryId;
        task.PlannedMinutes = item.PlannedMinutes;
    }

    public DateOnly? GetDate(int id)
    {
        return GetById(id)?.Date;
    }
}
