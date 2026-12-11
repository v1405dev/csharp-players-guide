int result;

result = AskForNumber("What is the airspeed velocity of an unladen swallow?");
Console.WriteLine(result);

/// <summary>
/// Asks the user a question and returns the number they enter.
/// </summary>
/// <param name="text"> The question to be asked. </param>
/// <returns> The number entered by the user. </returns>
int AskForNumber(string text)
{
    Console.Write($"{text} ");
    int number = Convert.ToInt32(Console.ReadLine());
    return number;
}

result = AskForNumberInRange("Enter a number between 1 and 10.", 1, 10);
Console.WriteLine(result);

/// <summary>
/// Asks the user for a number, repeating the prompt until the number
/// falls within the range given by <paramref name="min"/> and <paramref name="max"/>.
/// </summary>
/// <param name="text"> Text used to prompt the user. </param>
/// <param name="min"> The minimum value of the range (inclusive). </param>
/// <param name="max"> The maximum value of the range (inclusive). </param>
/// <returns> A number between <paramref name="min"/> and <paramref name="max"/>, inclusive. </returns>
int AskForNumberInRange(string text, int min, int max)
{
    do
    {
        Console.Write($"{text} ");
        int number = Convert.ToInt32(Console.ReadLine());
        if (number >= min && number <= max)
            return number;
    }
    while (true);
}
