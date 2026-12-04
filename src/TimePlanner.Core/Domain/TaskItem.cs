namespace TimePlanner.Core.Domain;

public class TaskItem
{
    public int Id{get; set;}
    public DateOnly Date{ get; set; }
    public string Title { get; set; } = "";
    public int PlannedMinutes{ get; set; }
    public int? CategoryId{ get; set; }
    public DateTime CreatedAtUtc{ get; private set; } = DateTime.UtcNow;
    public int PostponeCount{ get; set; }
    public bool IsLateAdded { get; set; }
}