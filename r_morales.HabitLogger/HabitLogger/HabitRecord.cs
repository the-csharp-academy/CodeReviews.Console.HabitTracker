namespace HabitLogger;

internal class HabitRecord
{
    public int RecordId { get; set; }
    public int HabitId { get; set; }
    public int Quantity { get; set; }
    public string DateOfOcurrence { get; set; } = string.Empty;
}
