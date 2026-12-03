# Habit Logger

Habit Logger is a console-based application for recording and managing habits. It provides a terminal menu for creating habits, viewing saved entries, updating existing entries, and deleting entries.

## Features

- Create a habit entry with a name, daily quantity, and date
- View all saved habit entries
- Update a habit name, quantity, or date
- Delete an existing habit entry with confirmation
- Validate positive quantities and dates in `dd-MM` format
- Store habit data locally using SQLite

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Setup

1. Clone or download the repository:

```bash
git clone <repository-url>
cd HabitTracker
```

2. Run the application:

```bash
dotnet run HabitLogger/HabitLogger.csproj
```

You can also open `HabitLogger.slnx` in Visual Studio and run the project using the start button.

## How It Works

When the application starts, it opens `habit.db` and creates a `habit` table if it does not already exist.

The main menu allows the user to:

1. Create a new habit
2. View existing habits
3. Update an existing habit
4. Delete an existing habit
5. Exit the application

A habit entry contains:

- `HabitName`: the name of the habit
- `QuantityPerDay`: the number of times the habit was completed
- `Date`: the occurrence date in `dd-MM` format

The application uses `Microsoft.Data.Sqlite` to create, retrieve, update, and delete habit records directly in SQLite.
