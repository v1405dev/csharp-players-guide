// Examine whether all numbers from 1 to 100 are divisible by 3 and 5, and based on that, determine and write down the type of blast.
for (int i = 1; i <= 100; i++)
{
    bool isDivisibleThree = i % 3 == 0;
    bool isDivisibleFive = i % 5 == 0;

    string blastType;

    if (isDivisibleThree && isDivisibleFive)
    {
        blastType = "Electric and Fire";
        Console.ForegroundColor = ConsoleColor.Blue;
    }
    else if (!isDivisibleThree && isDivisibleFive)
    {
        blastType = "Electric";
        Console.ForegroundColor = ConsoleColor.Yellow;
    }
    else if (isDivisibleThree && !isDivisibleFive)
    {
        blastType = "Fire";
        Console.ForegroundColor = ConsoleColor.Red;
    }
    else
    {
        blastType = "Normal";
        Console.ForegroundColor = ConsoleColor.White;
    }

    Console.WriteLine($"{i}: {blastType}");
}
