// Variable declarations.
int pilotNumber;
int hunterNumber;

// Ask the first player to think of a number between 0 and 100. If the number is not within that range, ask again.
do
{
    Console.Write("User 1, enter a number between 0 and 100: ");
    pilotNumber = Convert.ToInt32(Console.ReadLine());
}
while (pilotNumber < 0 || pilotNumber > 100);

// Clear the console so the second player doesn't see the number before it's their turn.
Console.Clear();

// Ask the second player to guess. Repeat until they get it right.
Console.WriteLine("User 2, guess the number.");
do
{
    Console.Write("What is your next guess? ");
    hunterNumber = Convert.ToInt32(Console.ReadLine());

    if (hunterNumber > pilotNumber)
        Console.WriteLine($"{hunterNumber} is too high.");
    else if (hunterNumber < pilotNumber)
        Console.WriteLine($"{hunterNumber} is too low.");
    else if (hunterNumber == pilotNumber)
        Console.WriteLine("You guessed the number!");
} while (hunterNumber != pilotNumber);
