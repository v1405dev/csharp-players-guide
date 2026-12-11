int[] array = new int[] { 4, 51, -7, 13, -99, 15, -8, 45, 90 };

// Assign the largest value that can be assigned to an `int` variable to the `currentSmallest` variable,
// so that it does not conflict with the other numbers in the array.
int currentSmallest = int.MaxValue;
// Compare each number in the array with the current smallest number.
// If a smaller number is found, assign it to `currentSmallest`.
// At the end of the process, the number in `currentSmallest` is the smallest number in the array.
foreach (int number in array)
{
    if (number < currentSmallest)
    {
        currentSmallest = number;
    }
}
Console.WriteLine($"The smallest number in the array: {currentSmallest}");

// Add up all the numbers in the array, divide the sum by the number of elements, and calculate the average.
int total = 0;
foreach (int number in array)
    total += number;
float average = (float)total / array.Length;
Console.WriteLine($"Average of the array: {average}");
