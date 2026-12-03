using HabitTracker.Dtos;
using HabitTracker.Models;

namespace HabitTracker.Repositories;

public class HabitLogRepository : RepositoryBase
{
    public void Create(HabitLog habitLog)
    {
        const string insertHabitLogSql = """
                                         INSERT INTO HabitLogs (HabitId, Occurrences, OccurrenceDate)
                                         VALUES (@habitId, @occurrences, @date);
                                         """;

        (string Name, object Value)[] parameters =
        [
            ("@habitId", habitLog.HabitId),
            ("@occurrences", habitLog.Occurrences),
            ("@date", habitLog.OccurrenceDate),
        ];

        ExecuteCommand(insertHabitLogSql, parameters);
    }
    
    public void BulkCreate(List<HabitLog> habitLogs)
    {
        const string insertHabitSql = """
                                      INSERT INTO HabitLogs (HabitId, Occurrences, OccurrenceDate)
                                      VALUES (@habitId, @occurrences, @date);
                                      """;

        var parameterSets = habitLogs.Select(habitLog =>
            new (string Name, object Value)[]
            {
                ("@habitId", habitLog.HabitId),
                ("@occurrences", habitLog.Occurrences),
                ("@date", habitLog.OccurrenceDate)
            }).ToArray();

        ExecuteBulkCommand(insertHabitSql, parameterSets);
    }

    public List<HabitLog> Read()
    {
        const string selectHabitLogsSql = """
                                          SELECT * FROM HabitLogs;
                                          """;

        var habitLogs = ExecuteQuery<HabitLog>(selectHabitLogsSql, reader => new HabitLog
        {
            Id = Convert.ToInt32(reader.GetString(0)),
            HabitId = Convert.ToInt32(reader.GetString(1)),
            Occurrences = Convert.ToInt32(reader.GetString(2)),
            OccurrenceDate = DateOnly.FromDateTime(Convert.ToDateTime(reader.GetString(3))),
        });

        return habitLogs;
    }

    public List<HabitLogDto> ReadFull()
    {
        const string selectHabitLogsSql = """
                                          SELECT hl.Id, h.Name, h.Unit, hl.Occurrences, hl.OccurrenceDate FROM HabitLogs hl
                                          JOIN Habits h on h.Id = hl.HabitId;
                                          """;
        var habitLogDtos = ExecuteQuery<HabitLogDto>(selectHabitLogsSql, reader => new HabitLogDto
        {
            Id = Convert.ToInt32(reader.GetString(0)),
            Name = reader.GetString(1),
            Unit = reader.GetString(2),
            Occurrences = Convert.ToInt32(reader.GetString(3)),
            OccurrenceDate = DateOnly.FromDateTime(Convert.ToDateTime(reader.GetString(4))),
        });

        return habitLogDtos;
    }
    
    public HabitLog? Read(int id)
    {
        const string selectHabitLogsSql = """
                                          SELECT * FROM HabitLogs
                                          WHERE Id = @Id;
                                          """;
        
        (string Name, object Value)[] parameters =
        [
            ("@Id", id)
        ];
        
        var habitLog = ExecuteQueryReturnSingle<HabitLog>(selectHabitLogsSql, reader => new HabitLog
        {
            Id = Convert.ToInt32(reader.GetString(0)),
            HabitId = Convert.ToInt32(reader.GetString(1)),
            Occurrences = Convert.ToInt32(reader.GetString(2)),
            OccurrenceDate = DateOnly.FromDateTime(Convert.ToDateTime(reader.GetString(3))),
        }, parameters);

        return habitLog;
    }

    public void Update(HabitLog habitLog)
    {
        const string updateHabitLogSql = """
                                         UPDATE HabitLogs
                                         SET HabitId = @habitId, Occurrences = @occurrences, OccurrenceDate = @date
                                         WHERE Id = @id;
                                         """;
        (string Name, object Value)[] parameters =
        [
            ("@id", habitLog.Id),
            ("@habitId", habitLog.HabitId),
            ("@occurrences", habitLog.Occurrences),
            ("@date", habitLog.OccurrenceDate),
        ];

        ExecuteCommand(updateHabitLogSql, parameters);
    }

    public void Delete(int id)
    {
        const string deleteHabitLogSql = """
                                         DELETE FROM HabitLogs
                                         WHERE Id = @Id;
                                         """;
        
        (string Name, object Value)[] parameters =
        [
            ("@Id", id)
        ];

        ExecuteCommand(deleteHabitLogSql, parameters);
    }
}