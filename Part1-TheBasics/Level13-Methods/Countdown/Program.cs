Count(10);

/// <summary>
/// It counts backward from the given number to 1 and prints each number to the console. It works recursively; it stops when it reaches 0.
/// </summary>
/// <param name="number"> The number from which the countdown will begin. </param>
void Count(int number) {
    if (number == 0)
        return;

    Console.WriteLine(number);
    Count(number - 1);
}
