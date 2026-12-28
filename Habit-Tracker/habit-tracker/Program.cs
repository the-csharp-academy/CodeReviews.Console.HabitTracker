using System;
using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
namespace Habit_Logger;
    public class Program
    {
        
        static string connectionString = @"Data Source = habit-Tracker.db";
        public static void Main(string[] args)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var tableCmd = connection.CreateCommand();

                tableCmd.CommandText =
                    @"CREATE TABLE IF NOT EXISTS Habits (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Date TEXT,
                        Name TEXT,
                        Description TEXT
                        )";
                tableCmd.ExecuteNonQuery();

                connection.Close();
            }
            GetUserInput();
        }
        static void GetUserInput()
        {
            Console.Clear();
            bool closeApp = false;
            while (!closeApp)
            {
                Console.WriteLine("\n\nMAIN MENU");
                Console.WriteLine("\nWhat would you like to do?");
                Console.WriteLine("\nType 0 to Close Application");
                Console.WriteLine("Type 1 to View All Records.");
                Console.WriteLine("Type 2 to Insert Record.");
                Console.WriteLine("Type 3 to Delete Record.");
                Console.WriteLine("Type 4 to Update Record.");
                Console.WriteLine("--------------------------------------------\n");
                
                string commandInput = Console.ReadLine();
                switch (commandInput)
                {
                    case "0":
                        Console.WriteLine("Goodbye!");
                        closeApp = true;
                        Environment.Exit(0);
                        break;
                    case "1":
                        GetAllRecords();
                        break;
                    case "2":
                        Insert();
                        break;
                    case "3":
                        Delete();
                        break;
                    case "4":
                        Update();
                        break;
                    default:
                        Console.WriteLine("Invalid Input. Please try again.\n");
                        break;
                }
            }
        }
        private static void GetAllRecords()
        {
            Console.Clear();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var tableCmd = connection.CreateCommand();
                tableCmd.CommandText =
                    "SELECT Id, Date, Name, Description FROM Habits";
                List<Habit> tableData = new();
                SqliteDataReader reader = tableCmd.ExecuteReader();


                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        tableData.Add(new Habit
                        {
                            Id = reader.GetInt32(0),
                            Date = reader.IsDBNull(1)
                                ? null
                                : DateTime.ParseExact(reader.GetString(1), "dd-MM-yy", new CultureInfo("en-US")),
                            Name = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Description = reader.IsDBNull(3) ? "" : reader.GetString(3)
                        });
                    }
                }
            else
            {
                Console.WriteLine("No rows found");
            }
                
                
            connection.Close();
            
            Console.WriteLine("--------------------------------------------\n");
            foreach (var record in tableData)
            {
                Console.WriteLine($"Id: {record.Id} | Date: {record.Date?.ToString("dd-MM-yy") ?? "N/A"} | Name: {record.Name} | Description: {record.Description}");
            }
            Console.WriteLine("--------------------------------------------\n");
        }
    }
        private static void Insert()
        {
            Console.WriteLine("\n\nPlease insert the name of the habit:\n");
            string Name = Console.ReadLine();
            Console.WriteLine("\n\nPlease insert the description of the habit:\n");
            string Description = Console.ReadLine();
            string Date = GetDateInput();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var tableCmd = connection.CreateCommand();
                tableCmd.CommandText =
                    "INSERT INTO Habits(name, description, date) VALUES($name, $description, $date)";
                tableCmd.Parameters.AddWithValue("$name", Name);
                tableCmd.Parameters.AddWithValue("$description", Description);
                tableCmd.Parameters.AddWithValue("$date", Date);

                tableCmd.ExecuteNonQuery();

                connection.Close();
            }
        }
        private static void Delete()
        {
            Console.Clear();
            GetAllRecords();

            var recordId = GetNumberInput("\n\nPlease insert the Id of the record you want to delete or type 0 to go to menu: \n\n");
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var tableCmd = connection.CreateCommand();
                tableCmd.CommandText =
                    "DELETE FROM Habits WHERE Id = $id";
                tableCmd.Parameters.AddWithValue("$id", recordId);
                
                int rowCount = tableCmd.ExecuteNonQuery();

                if (rowCount == 0)
                {
                    Console.WriteLine("No record found with the given Id.");
                    Delete();
                }
                else
                {
                    Console.WriteLine($"Record with Id {recordId} deleted successfully.");
                }

                connection.Close();
            }
            
        }
        internal static void Update()
        {
            GetAllRecords();

            var recordId = GetNumberInput("\n\nPlease insert the Id of the record you want to update or type 0 to go to menu: \n\n");
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var checkCmd = connection.CreateCommand();
                checkCmd.CommandText = "SELECT COUNT(*) FROM Habits WHERE Id = $id";
                checkCmd.Parameters.AddWithValue("$id", recordId);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count == 0)
                {
                    Console.WriteLine("No record found with the given Id.");
                    Update();
                }

                string date = GetDateInput();

                string description = GetTextInput("\n\nPlease Describe what you did today:\n\n");

                var tableCmd = connection.CreateCommand();
                tableCmd.CommandText = "UPDATE Habits SET date = $date, description = $description WHERE Id = $id";
                tableCmd.Parameters.AddWithValue("$date", date);
                tableCmd.Parameters.AddWithValue("$description", description);
                tableCmd.Parameters.AddWithValue("$id", recordId);

                tableCmd.ExecuteNonQuery();

                connection.Close();
            }
        }
        
        internal static string GetDateInput()
        {
            Console.WriteLine("\n\nPlease insert the date: (Format: dd-mm-yy). Type 0 to return to main menu.");
            string? dateInput = Console.ReadLine();

            while (!Helper.IsValidDate(dateInput))
            {
                if (dateInput == "0") GetUserInput();

                Console.WriteLine("\n\nInvalid date format. Please try again (Format: dd-mm-yy). Type 0 to return to main menu or try again:\n\n");
                dateInput = Console.ReadLine();
            }
            return dateInput!;
        }
        
        internal static int GetNumberInput(string message)
        {
            Console.WriteLine(message);
            string numberInput = Console.ReadLine();
            if (numberInput == "0") GetUserInput();
            while (!int.TryParse(numberInput, out _) || Convert.ToInt32(numberInput) < 0)
            {
                Console.WriteLine("\n\nInvalid input. Please insert a valid number (no decimals allowed). Type 0 to return to main menu or try again:\n\n");
                numberInput = Console.ReadLine();
                if (numberInput == "0") GetUserInput();
            }


            return Convert.ToInt32(numberInput);
        }

        internal static string GetTextInput(string message)
        {
            Console.WriteLine(message);
            string textInput = Console.ReadLine();
            if (textInput == "0") GetUserInput();
            while (string.IsNullOrWhiteSpace(textInput))
            {
                Console.WriteLine("\n\nInvalid input. Please insert a valid text. Type 0 to return to main menu or try again:\n\n");
                textInput = Console.ReadLine();
                if (textInput == "0") GetUserInput();
            }
            return textInput;
        }
        
    }
    public class Habit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? EndDate { get; set; }
    }
