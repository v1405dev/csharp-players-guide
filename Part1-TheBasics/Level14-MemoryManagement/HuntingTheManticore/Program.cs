// Variable declarations and initialization
int manticoreHealth = 10;
int cityHealth = 15;
int round = 1;
int cannonDamage;
int cannonRange;
int damageCaused;

// Ask the first player where the manticore is, and then store this information in a variable for later use.
int manticoreDistance = AskManticoreDistance();

// Clean the console before it's the second player's turn. Then start the game loop.
Console.Clear();
Console.WriteLine("Player 2, it is your turn.");
GameLoop();

/// <summary>
/// Starts the game loop.
/// </summary>
void GameLoop()
{
    do
    {
        cannonDamage = CalculateDamage(round);

        ShowStatus(round, cityHealth, manticoreHealth, cannonDamage);

        cannonRange = AskCannonRange();

        damageCaused = CalculateShot(manticoreDistance, cannonRange, cannonDamage);

        manticoreHealth -= damageCaused;

        if (manticoreHealth <= 0 || cityHealth <= 0)
        {
            GameOver(cityHealth, manticoreHealth);
            return;
        }

        cityHealth--;
        round++;
    }
    while (true);
}

/// <summary>
/// It determines the winner based on the city's health and the manticore's health, and writes the result to the console
/// </summary>
/// <param name="cityHealth"> The city's health value. </param>
/// <param name="manticoreHealth"> The manticore's health value. </param>
void GameOver(int cityHealth, int manticoreHealth)
{
    if (manticoreHealth <= 0)
    {
        Console.WriteLine("-----------------------------------------------------------");
        Console.WriteLine("The Manticore has been destroyed! The city of Consolas has been saved!");
    }
    else if (cityHealth <= 0)
    {
        Console.WriteLine("-----------------------------------------------------------");
        Console.WriteLine("The city was destroyed! Manticore won!");
    }
}

/// <summary>
/// This method asks the first player how far away the Manticore is from the city and returns the value entered by the player.
/// </summary>
/// <returns> Returns the distance value of the manticore entered by the first player. </returns>
int AskManticoreDistance()
{
    Console.Write("Player 1, how far away from the city do you want to station the Manticore? ");
    int distance = Convert.ToInt32(Console.ReadLine());
    return distance;
}

/// <summary>
/// The method asks the second player how far to throw the ball and returns the answer.
/// </summary>
/// <returns> Returns the shooting distance entered by the player. </returns>
int AskCannonRange()
{
    Console.Write("Enter desired cannon range: ");
    int range = Convert.ToInt32(Console.ReadLine());
    return range;
}

/// <summary>
/// It calculates the type of shot to be fired based on the number of rounds and returns the damage the shot will deal.
/// </summary>
/// <param name="round"> The current round number of the game. </param>
/// <returns> It returns the damage dealt by the shot. </returns>
int CalculateDamage(int round)
{
    if (round % 3 == 0 && round % 5 == 0) return 10;
    else if (round % 3 == 0 && round % 5 != 0) return 3;
    else if (round % 3 != 0 && round % 5 == 0) return 5;
    else return 1;
}

/// <summary>
/// Shows the current status of the game.
/// </summary>
/// <param name="round"> The current number of rounds in the game. </param>
/// <param name="cityHealth"> The city's current health value. </param>
/// <param name="manticoreHealth"> The manticore's current health value. </param>
/// <param name="cannonDamage"> The damage value the shot will deal. </param>
void ShowStatus(int round, int cityHealth, int manticoreHealth, int cannonDamage)
{
    Console.WriteLine("-----------------------------------------------------------");
    Console.WriteLine($"STATUS: Round: {round} City: {cityHealth}/15 Manticore: {manticoreHealth}/10");
    Console.WriteLine($"The cannon is expected to deal {cannonDamage} damage this round.");
}

/// <summary>
/// It calculates the distance between the second player's shot and the manticore and returns the damage accordingly.
/// </summary>
/// <param name="manticoreDistance"> The distance to Manticore. </param>
/// <param name="cannonRange"> Range of the shot. </param>
/// <param name="cannonDamage"> The damage value dealt by the shot. </param>
/// <returns> If it's a direct hit, it returns the amount of damage the shot will deal; if it misses, it returns 0. </returns>
int CalculateShot(int manticoreDistance, int cannonRange, int cannonDamage)
{
    if (cannonRange == manticoreDistance)
    {
        Console.WriteLine("That round was a DIRECT HIT!");
        return cannonDamage;
    }
    else if (cannonRange > manticoreDistance)
    {
        Console.WriteLine("That round OVERSHOT the target.");
        return 0;
    }
    else
    {
        Console.WriteLine("That round FELL SHORT of the target.");
        return 0;
    }
}
