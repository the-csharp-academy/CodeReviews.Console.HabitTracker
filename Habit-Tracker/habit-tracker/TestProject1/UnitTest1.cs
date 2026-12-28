namespace TestProject1;
using NUnit.Framework;
using Habit_Logger;
public class Tests
{
    private static readonly object[] validDates =
    {
        new TestCaseData("01-06-23", true),
        new TestCaseData("01-06-23", true),
        new TestCaseData("01-06-24", true),
        new TestCaseData("01-06-24", true),
        new TestCaseData("01-06-25", true),
    };
    private static readonly object[] validNumbers =
    {
        new TestCaseData("5", true),
        new TestCaseData("10", true),
        new TestCaseData("0", true),
        new TestCaseData("-5", false),
        new TestCaseData("abc", false),
    };
    [TestCaseSource(nameof(validDates))]
    public void GetDateInput_ValidDate_ReturnsParsedDate(
        string input,
        bool isValid
    )
    {
        var result = Helper.IsValidDate(input);

        Assert.That(result, Is.EqualTo(isValid));
    }
    [TestCaseSource(nameof(validNumbers))]
    public void GetNumberInput_ValidNumber_ReturnsParsedNumber(
        string input,
        bool isValid
    )
    {
        var result = Helper.IsValidNumber(input);

        Assert.That(result, Is.EqualTo(isValid));
    }
}
