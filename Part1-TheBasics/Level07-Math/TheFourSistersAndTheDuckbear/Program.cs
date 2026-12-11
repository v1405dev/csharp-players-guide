// Variable declarations
int totalEggs;
int eggsPerSister;
int eggsForDuckBear;

// Ask for the total number of eggs
Console.WriteLine("Enter the total number of eggs.");
totalEggs = Convert.ToInt32(Console.ReadLine());

// Performing calculations and displaying the results
eggsPerSister = totalEggs / 4;
eggsForDuckBear = totalEggs % 4;
Console.WriteLine("Each sisters gets " + eggsPerSister + " eggs, while the duck gets " + eggsForDuckBear + " eggs.");
