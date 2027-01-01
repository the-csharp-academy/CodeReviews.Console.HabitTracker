using HabitLoggerLibrary;

class Program
{
    /*
       What to do:
       1. Get sqlite nuget (Look into ADO.NET)
       2. Initialize db
       3. Give user menu with options to
           - view habits
           - log new habit (insert)
           - delete habit
           - update habit
       
       Do one menu item at a time. Start with logging new habits

       */

    static void Main(string[] args)
    {
        HabitLogger.CreateTable();

        HabitLogger.GetUserInput();
    }
}
