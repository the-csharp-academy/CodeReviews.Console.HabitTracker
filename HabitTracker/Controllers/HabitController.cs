using HabitTracker.Helpers;
using HabitTracker.Models;
using HabitTracker.Repositories;
using Spectre.Console;

namespace HabitTracker.Controllers;

public class HabitController
{
    private readonly HabitRepository _habitRepository = new();
    public void AddHabit()
    {
        var habit = new Habit
        {
            Name = AnsiConsole.Ask<string>("Enter the [green]habit name[/]:"),
            Unit = AnsiConsole.Ask<string>("Enter the [green]habit unit of measurement[/]:")
        };

        _habitRepository.Create(habit);
    }

    public void UpdateHabit()
    {
        var habit = HabitChooseHelper.ChooseHabit();
        
        habit.Name = AnsiConsole.Ask<string>("Enter the new [green]habit name[/]:");
        habit.Unit = AnsiConsole.Ask<string>("Enter the new [green]habit unit of measurement[/]:");
        
        _habitRepository.Update(habit);
    }

    public void DeleteHabit()
    {
        var habit = HabitChooseHelper.ChooseHabit();
        
        _habitRepository.Delete(habit.Id);
    }

    public void ListHabits()
    {
        var habits = _habitRepository.Read();

        var table = new Table();
        table.AddColumn("ID");
        table.AddColumn("Name");
        table.AddColumn("Unit");

        foreach (var habit in habits)
        {
            table.AddRow(habit.Id.ToString(), habit.Name, habit.Unit);
        }
        
        AnsiConsole.Write(table);
    }
}