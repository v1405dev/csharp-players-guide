// Ask what time it is
Console.Write("Please enter a time. ");
int input = Convert.ToInt32(Console.ReadLine());

// Check whether the time is even or odd
bool isEven = input % 2 == 0;

// If it's an even number, write “Tick”; otherwise, write “Tock”
if (isEven)
    Console.WriteLine("Tick");
else
    Console.WriteLine("Tock");
