// Variable declarations and initialization
int selectedItemNumber;

float priceModifier = 1f;
int ropePrice = 10;
int torchesPrice = 15;
int climbingEquipmentPrice = 25;
int cleanWaterPrice = 1;
int machetePrice = 20;
int canoePrice = 200;
int foodSuppliesPrice = 1;

// Show the list of items and ask which one to buy
Console.WriteLine("The following items are available:");
Console.WriteLine("1 - Rope");
Console.WriteLine("2 - Torches");
Console.WriteLine("3 - Climbing Equipments");
Console.WriteLine("4 - Clean Water");
Console.WriteLine("5 - Machete");
Console.WriteLine("6 - Canoe");
Console.WriteLine("7 - Food Supplies");
Console.Write("What number do you want to see the price of? ");
selectedItemNumber = Convert.ToInt32(Console.ReadLine());

// Find out the customer's name and update the price modifier accordingly
Console.Write("What is your name? ");
string userName = Console.ReadLine();

if (userName == "v1405dev")
    priceModifier = 0.5f;
else
    priceModifier = 1f;

// Enter the product's price based on the number provided
switch (selectedItemNumber)
{
    case 1:
        Console.WriteLine($"Rope cost {ropePrice * priceModifier} gold.");
        break;
    case 2:
        Console.WriteLine($"Torches cost {torchesPrice * priceModifier} gold.");
        break;
    case 3:
        Console.WriteLine($"Climbing equipmetns cost {climbingEquipmentPrice * priceModifier} gold.");
        break;
    case 4:
        Console.WriteLine($"Clean water cost {cleanWaterPrice * priceModifier} gold.");
        break;
    case 5:
        Console.WriteLine($"Machete cost {machetePrice * priceModifier} gold.");
        break;
    case 6:
        Console.WriteLine($"Canoe cost {canoePrice * priceModifier} gold.");
        break;
    case 7:
        Console.WriteLine($"Food supplies cost {foodSuppliesPrice * priceModifier} gold.");
        break;
    default:
        Console.WriteLine("We don't have this product in stock");
        break;
}
