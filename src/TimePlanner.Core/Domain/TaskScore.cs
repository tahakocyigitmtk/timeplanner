namespace TimePlanner.Core.Domain;

public readonly record struct TaskScore(int TaskId, int PlannedSeconds, int ActualSeconds)
{
    public int CreditedSeconds => Math.Min(PlannedSeconds, ActualSeconds);
    public int OvertimeSeconds => Math.Max(0,ActualSeconds - PlannedSeconds);
}