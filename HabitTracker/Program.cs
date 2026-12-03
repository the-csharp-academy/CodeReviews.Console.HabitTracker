using HabitTracker;
using HabitTracker.Database;

var dbInit = new DatabaseInitialization();
dbInit.CreateDatabase();

var userInterface = new UserInterface();
userInterface.MainMenu();
