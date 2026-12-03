namespace HabitTracker.Dtos;

public class HabitLogDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Unit { get; set; }
    public int Occurrences { get; set; }
    public DateOnly OccurrenceDate { get; set; }
}