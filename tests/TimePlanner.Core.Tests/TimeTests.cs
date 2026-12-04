using TimePlanner.Core.Domain;
using TimePlanner.Core.Services;

namespace TimePlanner.Core.Tests;

public class TimeTests
{
    private static TaskItem _tasksTrue() => new() { Id = 1, PlannedMinutes = 60, Date = DateOnly.FromDateTime(DateTime.Now) } ;
    private static TaskItem _tasksFalse() => new() {Id = 12, PlannedMinutes = 60, Date = (new DateOnly(2026, 1, 10))};

    [Fact]
    private void TestFalseDate()
    {
        Assert.False(TimeProcess.IsDayFinished(_tasksTrue().Date));
    }

    [Fact]
    private void TestTrueDate()
    {
        Assert.True(TimeProcess.IsDayFinished(_tasksFalse().Date));
    }
}