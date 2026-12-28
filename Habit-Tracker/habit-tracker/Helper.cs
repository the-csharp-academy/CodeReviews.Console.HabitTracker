namespace Habit_Logger;
public static class Helper
{
    public static bool IsValidDate(string input)
    {
        return DateTime.TryParseExact(input, "dd-MM-yy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _);
    }

    public static bool IsValidNumber(string input)
    {
        return int.TryParse(input, out int number) && number >= 0;
    }
}