using TimePlanner.Core.Domain;

namespace TimePlanner.Core.Tests;

public class InMemoryTest
{
    // xUnit her test için sınıfın yeni bir örneğini oluşturur,
    // bu yüzden her test boş bir repo ile başlar.
    private readonly InMemoryTaskRepository _repo = new();

    private static TaskItem CreateTask(int id) => new() { Id = id, PlannedMinutes = 120 };

    [Fact]
    public void AddTask_ThenGetById_ReturnsTheSameTask()
    {
        _repo.AddTask(CreateTask(1));
        _repo.AddTask(CreateTask(2));
        _repo.AddTask(CreateTask(3));

        var task = _repo.GetById(2);

        Assert.NotNull(task);
        Assert.Equal(2, task.Id);
    }

    [Fact]
    public void GetById_MissingId_ReturnsNull()
    {
        _repo.AddTask(CreateTask(1));

        var task = _repo.GetById(4);

        Assert.Null(task);
    }

    [Fact]
    public void DeleteTask_ExistingId_RemovesOnlyThatTask()
    {
        _repo.AddTask(CreateTask(1));
        _repo.AddTask(CreateTask(2));

        _repo.DeleteTask(1);

        Assert.Null(_repo.GetById(1));
        Assert.NotNull(_repo.GetById(2));
    }

    [Fact]
    public void DeleteTask_MissingId_DoesNothing()
    {
        _repo.AddTask(CreateTask(1));

        _repo.DeleteTask(99);

        Assert.NotNull(_repo.GetById(1));
    }
}
