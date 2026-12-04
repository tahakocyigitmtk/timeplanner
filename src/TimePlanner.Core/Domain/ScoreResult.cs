namespace TimePlanner.Core.Domain;

public readonly record struct ScoreResult(int PlannedSeconds, int CreditedSeconds)
{
    public double? Ratio => PlannedSeconds == 0
        ? null
        : (double)CreditedSeconds / PlannedSeconds;
    
    public static ScoreResult operator +(ScoreResult a, ScoreResult b)
        => new(a.PlannedSeconds + b.PlannedSeconds, a.CreditedSeconds + b.CreditedSeconds);
}
