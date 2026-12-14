using System.Globalization;
using Microsoft.Data.Sqlite;

const string ConnectionString = "Data Source=habit.db;Foreign Keys=True";

try
{
    InitializeDatabase();
}
catch (SqliteException ex)
{
    Console.WriteLine($"Could not initialize the database: {ex.Message}");
    return;
}

RunMenu();

void InitializeDatabase()
{
    using var connection = new SqliteConnection(ConnectionString);
    try
    {
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
        CREATE TABLE IF NOT EXISTS habits (
            HabitId INTEGER PRIMARY KEY AUTOINCREMENT,
            HabitName TEXT NOT NULL COLLATE NOCASE UNIQUE
                CHECK (length(trim(HabitName)) > 0)
        );

        CREATE TABLE IF NOT EXISTS records (
            RecordId INTEGER PRIMARY KEY AUTOINCREMENT,
            HabitId INTEGER NOT NULL,
            Quantity INTEGER NOT NULL CHECK (Quantity > 0),
            OcurrenceDate TEXT NOT NULL,
            FOREIGN KEY (HabitId) REFERENCES habits(HabitId)
        );";
        command.ExecuteNonQuery();
    }
    catch (SqliteException e)
    {
        Console.WriteLine(e.Message);
    }
}

void RunMenu()
{
    while (true)
    {
        ClearConsole();

        Console.WriteLine("Welcome to the Habit Logger App!");
        Console.WriteLine("\nWhat would you like to do?");
        Console.WriteLine("\n\t1 - Create habit");
        Console.WriteLine("\t2 - View habits");
        Console.WriteLine("\t3 - Update habit");
        Console.WriteLine("\t4 - Delete habit");
        Console.WriteLine("\t5 - Add record");
        Console.WriteLine("\t6 - View records");
        Console.WriteLine("\t7 - Update record");
        Console.WriteLine("\t8 - Delete record");
        Console.WriteLine("\t9 - Exit\n");

        var choice = ReadInt("Choose an option: ", 1, 9);
        if (choice == 9)
        {
            Console.WriteLine("\nGoodbye!");
            return;
        }

        ClearConsole();

        switch (choice)
        {
            case 1: CreateHabit(); break;
            case 2: ViewHabits(); break;
            case 3: UpdateHabit(); break;
            case 4: DeleteHabit(); break;
            case 5: AddRecord(); break;
            case 6: ViewRecords(); break;
            case 7: UpdateRecord(); break;
            case 8: DeleteRecord(); break;
        }

        Pause();
    }
}

void CreateHabit()
{
    Console.Write("Habit name: ");
    var name = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Habit name cannot be empty.");
        return;
    }

    try
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO habits (HabitName) VALUES ($name);";
        command.Parameters.AddWithValue("$name", name);
        command.ExecuteNonQuery();

        Console.WriteLine("Habit created.");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Could not create habit: {ex.Message}");
    }
}

bool ViewHabits()
{
    try
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT HabitId, HabitName FROM habits ORDER BY HabitId ASC;";

        using var reader = command.ExecuteReader();
        var found = false;
        while (reader.Read())
        {
            found = true;
            Console.WriteLine($"Habit {reader.GetInt32(0)} | {reader.GetString(1)}");
        }

        if (!found)
            Console.WriteLine("No habits found. Returning to the main menu.");

        return found;
    }
    catch (SqliteException)
    {
        Console.WriteLine("Could not retrieve habits. Returning to the main menu.");
        return false;
    }
}

void UpdateHabit()
{
    if (!ViewHabits()) return;
    var habitId = ReadInt("Habit ID to rename: ", 1, int.MaxValue);

    Console.Write("New habit name: ");
    var newName = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(newName))
    {
        Console.WriteLine("Habit name cannot be empty.");
        return;
    }

    try
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE habits
            SET HabitName = $name
            WHERE HabitId = $habitId;";
        command.Parameters.AddWithValue("$name", newName);
        command.Parameters.AddWithValue("$habitId", habitId);

        Console.WriteLine(command.ExecuteNonQuery() == 0 ? "Habit not found." : "Habit updated.");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Could not update habit: {ex.Message}");
    }
}

void DeleteHabit()
{
    if (!ViewHabits()) return;
    var habitId = ReadInt("Habit ID to delete: ", 1, int.MaxValue);

    Console.Write("Delete this habit and all its records? (y/n): ");
    if (!string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase))
        return;

    try
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();

        using (var deleteRecords = connection.CreateCommand())
        {
            deleteRecords.Transaction = transaction;
            deleteRecords.CommandText = "DELETE FROM records WHERE HabitId = $habitId;";
            deleteRecords.Parameters.AddWithValue("$habitId", habitId);
            deleteRecords.ExecuteNonQuery();
        }

        using (var deleteHabit = connection.CreateCommand())
        {
            deleteHabit.Transaction = transaction;
            deleteHabit.CommandText = "DELETE FROM habits WHERE HabitId = $habitId;";
            deleteHabit.Parameters.AddWithValue("$habitId", habitId);

            if (deleteHabit.ExecuteNonQuery() == 0)
            {
                transaction.Rollback();
                Console.WriteLine("Habit not found.");
                return;
            }
        }

        transaction.Commit();
        Console.WriteLine("Habit and its records deleted.");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Could not delete habit: {ex.Message}");
    }
}

void AddRecord()
{
    if (!ViewHabits()) return;
    var habitId = ReadInt("Habit ID: ", 1, int.MaxValue);
    var date = ReadDate("Occurrence date (dd-MM): ");
    var quantity = ReadInt("Quantity: ", 1, int.MaxValue);

    try
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO records (HabitId, Quantity, OcurrenceDate)
            VALUES ($habitId, $quantity, $date);";

        command.Parameters.AddWithValue("$habitId", habitId);
        command.Parameters.AddWithValue("$quantity", quantity);
        command.Parameters.AddWithValue("$date", date);
        command.ExecuteNonQuery();

        Console.WriteLine("Record added.");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Could not add record: {ex.Message}");
    }
}

bool ViewRecords()
{
    try
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT r.RecordId, h.HabitName, r.Quantity, r.OcurrenceDate
            FROM records r
            JOIN habits h ON h.HabitId = r.HabitId
            ORDER BY r.OcurrenceDate, h.HabitName;";

        using var reader = command.ExecuteReader();
        var found = false;

        while (reader.Read())
        {
            found = true;
            Console.WriteLine(
                $"Record {reader.GetInt32(0)} | {reader.GetString(1)} | " +
                $"{reader.GetInt32(2)} | {reader.GetString(3)}");
        }

        if (!found)
            Console.WriteLine("No records found. Returning to the main menu.");

        return found;
    }
    catch (SqliteException)
    {
        Console.WriteLine("Could not retrieve records. Returning to the main menu.");
        return false;
    }
}

void UpdateRecord()
{
    if (!ViewRecords()) return;
    var recordId = ReadInt("Record ID to update: ", 1, int.MaxValue);
    var quantity = ReadInt("New quantity: ", 1, int.MaxValue);
    var date = ReadDate("New occurrence date (dd-MM): ");

    try
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE records
            SET Quantity = $quantity, OcurrenceDate = $date
            WHERE RecordId = $recordId;";

        command.Parameters.AddWithValue("$quantity", quantity);
        command.Parameters.AddWithValue("$date", date);
        command.Parameters.AddWithValue("$recordId", recordId);

        Console.WriteLine(command.ExecuteNonQuery() == 0 ? "Record not found." : "Record updated.");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Could not update record: {ex.Message}");
    }
}

void DeleteRecord()
{
    if (!ViewRecords()) return;
    var recordId = ReadInt("Record ID to delete: ", 1, int.MaxValue);

    try
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM records WHERE RecordId = $recordId;";
        command.Parameters.AddWithValue("$recordId", recordId);

        Console.WriteLine(command.ExecuteNonQuery() == 0
            ? "Record not found."
            : "Record deleted.");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Could not delete record: {ex.Message}");
    }
}

int ReadInt(string prompt, int minimum, int maximum)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out var value) &&
            value >= minimum && value <= maximum)
            return value;

        Console.WriteLine($"Enter a number from {minimum} to {maximum}.");
    }
}

string ReadDate(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (DateOnly.TryParseExact(
                Console.ReadLine(),
                "dd-MM",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
            return date.ToString("dd-MM", CultureInfo.InvariantCulture);

        Console.WriteLine("Enter a valid date in dd-MM format.");
    }
}

void ClearConsole()
{
    if (!Console.IsOutputRedirected)
        Console.Clear();
}

void Pause()
{
    Console.WriteLine("\nPress any key to return to the menu...");
    if (!Console.IsInputRedirected)
        Console.ReadKey(intercept: true);
}