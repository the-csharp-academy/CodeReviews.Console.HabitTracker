using HabitTracker.Exceptions;
using HabitTracker.Helpers;
using HabitTracker.Models;
using HabitTracker.Repositories;
using Spectre.Console;

namespace HabitTracker.Controllers;

public class HabitLogController
{
    private readonly HabitLogRepository _habitLogRepository = new();
    private readonly HabitRepository _habitRepository = new();

    public void AddHabitLog()
    {
        var habits = _habitRepository.Read();

        var habit = AnsiConsole.Prompt(new SelectionPrompt<Habit>()
            .Title("Select habit to log")
            .PageSize(10)
            .UseConverter(h => $"{h.Id}. {h.Name} ({h.Unit})")
            .AddChoices(habits));
        
        var habitLog = new HabitLog
        {
            HabitId = habit.Id,
            Occurrences = AnsiConsole.Ask<int>("Enter [green]occurence count[/]: "),
            OccurrenceDate = AnsiConsole.Ask<DateOnly>("Enter [green]date[/] int format 'yyyy-mm-dd': ")
        };

        if(habitLog.OccurrenceDate.Year != DateTime.Now.Year)
            throw new ArgumentOutOfRangeException(
                nameof(habitLog.OccurrenceDate), 
                habitLog.OccurrenceDate, 
                $"The date must be in the current year ({DateTime.Now.Year}).");

        _habitLogRepository.Create(habitLog);
    }

    public void UpdateHabitLog()
    {
        var habitLogDto = HabitLogChooseHelper.ChooseHabitLog();

        var habitLog = _habitLogRepository.Read(habitLogDto.Id);
        
        if (habitLog is null)
            throw new NotFoundException(nameof(HabitLog), habitLogDto.Id);
        
        habitLog.Occurrences = AnsiConsole.Ask<int>("Enter [green]occurence count[/]: ");
        
        var date = habitLog.OccurrenceDate = AnsiConsole.Ask<DateOnly>("Enter [green]date[/] int format 'yyyy-mm-dd': ");
        var now = DateTime.Now;
        if(date.Year != now.Year)
            throw new ArgumentOutOfRangeException(
                nameof(habitLog.OccurrenceDate), 
                habitLog.OccurrenceDate, 
                $"The date must be in the current year ({now.Year}).");

        _habitLogRepository.Update(habitLog);
    }

    public void DeleteHabitLog()
    {
        var habitLogDto = HabitLogChooseHelper.ChooseHabitLog();

        _habitLogRepository.Delete(habitLogDto.Id);
    }

    public void ListHabitLogs()
    {
        var habitLogs = _habitLogRepository.ReadFull();
        
        var table = new Table();
        table.AddColumn("ID");
        table.AddColumn("Name");
        table.AddColumn("Unit");
        table.AddColumn("Occurrences");
        table.AddColumn("OccurenceDate");

        foreach (var habitLog in habitLogs)
        {
            table.AddRow(habitLog.Id.ToString(), habitLog.Name, habitLog.Unit, habitLog.Occurrences.ToString(),
                habitLog.OccurrenceDate.ToString());
        }
        
        AnsiConsole.Write(table);
    }
}