// Ask for the enemy's coordinates
Console.Write("Enter the enemy's x-coordinate: ");
int enemyX = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the enemy's y-coordinate: ");
int enemyY = Convert.ToInt32(Console.ReadLine());

// Write down the enemy's position
if (enemyX < 0)
{
    if (enemyY < 0)
        Console.WriteLine("The enemy is to the southwest!");
    else if (enemyY == 0)
        Console.WriteLine("The enemy is to the west!");
    else if (enemyY > 0)
        Console.WriteLine("The enemy is to the northwest!");
}
else if (enemyX == 0)
{
    if (enemyY < 0)
        Console.WriteLine("The enemy is to the south!");
    else if (enemyY == 0)
        Console.WriteLine("The enemy is here!");
    else if (enemyY > 0)
        Console.WriteLine("The enemy is to the north!");
}
else if (enemyX > 0)
{
    if (enemyY < 0)
        Console.WriteLine("The enemy is to the southeast!");
    else if (enemyY == 0)
        Console.WriteLine("The enemy is to the east!");
    else if (enemyY > 0)
        Console.WriteLine("The enemy is to the northeast!");
}
