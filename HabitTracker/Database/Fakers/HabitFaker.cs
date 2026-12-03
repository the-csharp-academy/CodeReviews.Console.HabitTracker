using Bogus;
using HabitTracker.Models;

namespace HabitTracker.Database.Fakers;

public sealed class HabitFaker : Faker<Habit>
{
    public HabitFaker()
    {
        RuleFor(h => h.Name, f => f.PickRandom(Habits).Name);
        RuleFor(h => h.Unit, (f, h) =>
            Habits.First(x => x.Name == h.Name).Unit);
    }
    
    private static readonly (string Name, string Unit)[] Habits =
    [
        ("Drink water", "glasses"),
        ("Read books", "pages"),
        ("Exercise", "minutes"),
        ("Walk", "steps"),
        ("Meditate", "minutes"),
        ("Practice programming", "minutes"),
        ("Study English", "minutes"),
        ("Sleep", "hours"),
        ("Practice piano", "minutes"),
        ("Journal", "entries"),
        ("Stretch", "minutes"),
        ("Eat fruit", "servings"),
        ("Learn vocabulary", "words"),
        ("Do push-ups", "repetitions"),
        ("Practice Czech", "minutes")
    ];
}