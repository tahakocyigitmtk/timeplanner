namespace TimePlanner.Core.Domain;

public class ActiveTimer
{
    public int TaskId{get; set;}
    public DateTime StartUtc{ get; set; }
    public DateOnly LocalDate{ get; set; }
}