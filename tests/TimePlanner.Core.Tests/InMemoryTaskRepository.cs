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
        TaskItem? taskItem = null;
        foreach (var task in _tasks.Where(task => task.Id == id))
        {
            taskItem = task;
        }

        return taskItem;
    }

    public void DeleteTask(int id)
    {
        TaskItem? task = null;
        foreach (var taskItem in _tasks.Where(taskItem => taskItem.Id == id))
        {
            task  = taskItem;
        }

        if (task != null)
        {
            _tasks.Remove(task);
        }
    }
}