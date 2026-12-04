namespace TimePlanner.Core.Services;

public static class TimeProcess
{
    public static bool IsDayFinished(DateOnly time)
    {
        if (time < DateOnly.FromDateTime(DateTime.Now))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}