using TimePlanner.Core.Domain;

namespace TimePlanner.Core.Tests;

public class InMemoryTest
{
    // xUnit her test için sınıfın yeni bir örneğini oluşturur,
    // bu yüzden her test boş bir repo ile başlar.
    private readonly InMemoryTaskRepository _repo = new();

    private static TaskItem CreateTask(int id) => new() { Id = id, PlannedMinutes = 120, Date = new DateOnly(2026, 12,4) };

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

    [Fact]
    public void UpdateTask_ChangesPlannedMinutesAndTitle_KeepsId()
    {
        _repo.AddTask(CreateTask(1));
        var changes = CreateTask(3);
        changes.PlannedMinutes = 60;
        changes.Title = "New title";

        _repo.UpdateTask(1, changes);

        var updated = _repo.GetById(1);
        Assert.NotNull(updated);
        Assert.Equal(60, updated.PlannedMinutes);
        Assert.Equal("New title", updated.Title);
        Assert.Equal(1, updated.Id);   // Id dışarıdan gelen nesneden kopyalanmaz
    }

    [Fact]
    public void UpdateTask_MissingId_DoesNothing()
    {
        _repo.AddTask(CreateTask(1));

        _repo.UpdateTask(99, CreateTask(99));

        Assert.Null(_repo.GetById(99));
        Assert.Equal(120, _repo.GetById(1)?.PlannedMinutes);
    }

    [Fact]
    public void GetDate_ExistingId_ReturnsTaskDate()
    {
        _repo.AddTask(CreateTask(1));

        Assert.Equal(new DateOnly(2026, 12, 4), _repo.GetDate(1));
    }

    [Fact]
    public void GetDate_MissingId_ReturnsNull()
    {
        Assert.Null(_repo.GetDate(99));
    }
}
