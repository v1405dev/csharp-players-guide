// Change the console title
Console.Title = "Defense of Consolas";

// Variable declarations
int tRow;
int tColumn;

// Change the foreground color to green
Console.ForegroundColor = ConsoleColor.Green;

// Ask for the target row and target column
Console.Write("What is a target row? ");
tRow = Convert.ToInt32(Console.ReadLine());

Console.Write("What is a target column? ");
tColumn = Convert.ToInt32(Console.ReadLine());

// Change the foreground color to blue
Console.ForegroundColor = ConsoleColor.Blue;

// Display target coordinates
Console.WriteLine("Deploy to:");
Console.WriteLine($"({tRow}, {tColumn - 1})");
Console.WriteLine($"({tRow}, {tColumn + 1})");
Console.WriteLine($"({tRow - 1}, {tColumn})");
Console.WriteLine($"({tRow + 1}, {tColumn})");

// Play the beep sound
Console.Beep();
