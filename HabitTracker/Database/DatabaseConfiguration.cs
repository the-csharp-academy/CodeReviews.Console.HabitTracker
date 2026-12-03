namespace HabitTracker.Database;

public class DatabaseConfiguration
{
    protected readonly string _connectionString;

    protected DatabaseConfiguration()
    {
        _connectionString = "Data Source=HabitTracker.db; Foreign Keys=True";
    }
}