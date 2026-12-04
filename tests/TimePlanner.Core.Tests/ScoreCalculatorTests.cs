using TimePlanner.Core.Domain;
using TimePlanner.Core.Services;

namespace TimePlanner.Core.Tests;

public class ScoreCalculatorTests
{
    // Yardımcı: dakika cinsinden planlı görev üretir
    private static TaskItem Task(int id, int plannedMinutes, bool isLateAdded = false)
        => new() { Id = id, PlannedMinutes = plannedMinutes, IsLateAdded = isLateAdded };

    // Yardımcı: saniye cinsinden blok üretir
    private static Block Block(int taskId, int seconds)
        => new() { TaskId = taskId, DurationSeconds = seconds };

    [Fact]
    public void Calculate_MultipleTasksAndBlocks_SumsPlannedAndCredited()
    {
        var tasks = new[] { Task(1, 120), Task(2, 120) };
        var blocks = new[] { Block(1, 1800), Block(2, 1800), Block(2, 2400) };

        var result = ScoreCalculator.Calculate(tasks, blocks);

        Assert.Equal(14400, result.PlannedSeconds);
        Assert.Equal(6000, result.CreditedSeconds);
    }

    [Fact]
    public void Calculate_ThreeDoneOneNotStarted_ReturnsThreeQuarters()
    {
        var tasks = new[] { Task(1, 120), Task(2, 120), Task(3, 120), Task(4, 120) };
        var blocks = new[] { Block(1, 7200), Block(2, 7200), Block(3, 7200) };

        var result = ScoreCalculator.Calculate(tasks, blocks);

        Assert.Equal(0.75, result.Ratio);
    }

    [Fact]
    public void Calculate_TwoBlocksOnSameTask_SumsThem()
    {
        var tasks = new[] { Task(1, 60) };
        var blocks = new[] { Block(1, 1800), Block(1, 1800) };

        var result = ScoreCalculator.Calculate(tasks, blocks);

        Assert.Equal(1.0, result.Ratio);
    }

    [Fact]
    public void Calculate_Overtime_DoesNotRaiseScoreAboveOne()
    {
        var tasks = new[] { Task(1, 120) };
        var blocks = new[] { Block(1, 10800) };

        var result = ScoreCalculator.Calculate(tasks, blocks);

        Assert.Equal(1.0, result.Ratio);
    }

    [Fact]
    public void Calculate_OvertimeDoesNotCoverOtherTaskShortfall()
    {
        var tasks = new[] { Task(1, 120), Task(2, 120) };
        var blocks = new[] { Block(1, 10800) };

        var result = ScoreCalculator.Calculate(tasks, blocks);

        Assert.Equal(0.5, result.Ratio);
    }

    [Fact]
    public void Calculate_LongerTaskHasMoreWeight()
    {
        var tasks = new[] { Task(1, 60), Task(2, 180) };
        var blocks = new[] { Block(1, 3600) };

        var result = ScoreCalculator.Calculate(tasks, blocks);

        Assert.Equal(0.25, result.Ratio);
    }

    [Fact]
    public void Calculate_LateAddedTask_IsExcluded()
    {
        var tasks = new[] { Task(1, 120), Task(2, 120, isLateAdded: true) };
        var blocks = new[] { Block(1, 3600), Block(2, 7200) };

        var result = ScoreCalculator.Calculate(tasks, blocks);

        Assert.Equal(7200, result.PlannedSeconds);
        Assert.Equal(0.5, result.Ratio);
    }

    [Fact]
    public void Calculate_NoTasks_RatioIsNull()
    {
        var result = ScoreCalculator.Calculate(new List<TaskItem>(), new List<Block>());

        Assert.Null(result.Ratio);
    }

    [Fact]
    public void CalculateTasks_OvertimeIsReportedPerTask()
    {
        var tasks = new[] { Task(1, 60) };
        var blocks = new[] { Block(1, 5400) };

        var scores = ScoreCalculator.CalculateTasks(tasks, blocks);

        Assert.Single(scores);
        Assert.Equal(3600, scores[0].CreditedSeconds);
        Assert.Equal(1800, scores[0].OvertimeSeconds);
    }
}
