// Create a new dish and display it in the console.
(Type type, Ingredient ingredient, Seasoning seasoning) soup = GetSoup();
Console.WriteLine($"{soup.seasoning} {soup.ingredient} {soup.type}");

/// <summary>
/// Creates a new dish and returns the dish's contents.
/// </summary>
/// <returns> It changes the type of dish, its main ingredient, and the seasoning. </returns>
(Type, Ingredient, Seasoning) GetSoup()
{
    Type type = GetType();
    Ingredient ingredient = GetIngredient();
    Seasoning seasoning = GetSeasoning();
    return (type, ingredient, seasoning);
}

/// <summary>
/// It asks the user for the type of dish and returns the answer provided.
/// </summary>
/// <returns> Returns the type of dish selected by the user. </returns>
Type GetType()
{
    Console.Write("Select a type. (Soup, Stew, Gumbo): ");
    string input = Console.ReadLine();
    return input switch
    {
        "Soup" => Type.Soup,
        "Stew" => Type.Stew,
        "Gumbo" => Type.Gumbo
    };
}

/// <summary>
/// It asks the user for the main ingredient in the dish and returns the answer provided.
/// </summary>
/// <returns> Returns the ingredients of the dish selected by the user. </returns>
Ingredient GetIngredient()
{
    Console.Write("Select a ingredient. (Mushrooms, Chicken, Carrots, Potatoes): ");
    string input = Console.ReadLine();
    return input switch
    {
        "Mushrooms" => Ingredient.Mushrooms,
        "Chicken" => Ingredient.Chicken,
        "Carrots" => Ingredient.Carrots,
        "Potatoes" => Ingredient.Potatoes
    };
}

/// <summary>
/// It asks the user about the seasoning of the dish and returns the answer provided.
/// </summary>
/// <returns> Returns the seasoning of the dish selected by the user. </returns>
Seasoning GetSeasoning() {
    Console.Write("Select a seasoning. (Spicy, Salty, Sweet): ");
    string input = Console.ReadLine();
    return input switch
    {
        "Spicy" => Seasoning.Spicy,
        "Salty" => Seasoning.Salty,
        "Sweet" => Seasoning.Sweet
    };
}

// Describe the type of dish, its main ingredient, and its seasoning
enum Type { Soup, Stew, Gumbo }
enum Ingredient { Mushrooms, Chicken, Carrots, Potatoes }
enum Seasoning { Spicy, Salty, Sweet }
