using HabitTracker.Dtos;
using HabitTracker.Repositories;
using Spectre.Console;

namespace HabitTracker.Helpers;

public static class HabitLogChooseHelper
{
    private static HabitLogRepository _habitLogRepository = new();

    public static HabitLogDto ChooseHabitLog()
    {
        var habitLogDtos = _habitLogRepository.ReadFull();

        return AnsiConsole.Prompt(new SelectionPrompt<HabitLogDto>()
            .Title("Select habit log to update")
            .PageSize(10)
            .UseConverter(h => $"{h.Id}. {h.Name} ({h.Unit}) {h.Occurrences} {h.OccurrenceDate}")
            .AddChoices(habitLogDtos));
    }
}