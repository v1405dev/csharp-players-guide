// Ask the user for five numbers
int[] firstArray = new int[5];

for (int i = 0; i < firstArray.Length; i++)
{
    Console.Write($"Enter the number {i + 1}: ");
    firstArray[i] = Convert.ToInt32(Console.ReadLine());
}

// Copy the first array to the second array
int[] secondArray = new int[5];

for (int i = 0; i < firstArray.Length; i++)
{
    secondArray[i] = firstArray[i];
}

// Convert arrays to strings
string firstArrayString = "Original Numbers: ";
string secondArrayString = "Copy Numbers: ";

for (int i = 0; i < firstArray.Length; i++)
{
    firstArrayString += $"{firstArray[i]} ";
    secondArrayString += $"{secondArray[i]} ";
}

// Display the result
Console.WriteLine(firstArrayString);
Console.WriteLine(secondArrayString);
