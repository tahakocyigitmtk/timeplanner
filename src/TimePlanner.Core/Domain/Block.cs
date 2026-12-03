namespace TimePlanner.Core.Domain;

public class Block
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public DateTime StartUtc { get; set; }
    public int DurationSeconds { get; set; }
    public DateOnly LocalDate { get; set; }
}