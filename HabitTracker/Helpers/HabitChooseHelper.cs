using HabitTracker.Models;
using HabitTracker.Repositories;
using Spectre.Console;

namespace HabitTracker.Helpers;

public static class HabitChooseHelper
{
    private static readonly HabitRepository _habitRepository = new();
    
    public static Habit ChooseHabit()
    {
        var habits = _habitRepository.Read();

        return AnsiConsole.Prompt(new SelectionPrompt<Habit>()
            .Title("Select habit to update")
            .PageSize(10)
            .UseConverter(h => $"{h.Id}. {h.Name} ({h.Unit})")
            .AddChoices(habits));
    }
}