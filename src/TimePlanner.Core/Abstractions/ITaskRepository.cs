using TimePlanner.Core.Domain;

namespace TimePlanner.Core.Abstractions;

public interface ITaskRepository
{
    public void AddTask(TaskItem item);
    public TaskItem? GetById (int id);
    public void DeleteTask(int id);
    public void UpdateTask(int id, TaskItem item);
    public DateOnly? GetDate(int id);
}