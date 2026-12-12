// Create a new arrow and display its cost on the console.
Arrow arrow = new (AskArrowheadType(), AskFletchingType(), AskShaftLength());
Console.WriteLine($"The cost of the arrow: {arrow.GetCost()} gold");

/// <summary>
/// It asks the user for the arrowhead type and returns the arrowhead type based on the answer.
/// </summary>
/// <returns> Returns the arrowhead type selected by the user. </returns>
ArrowheadType AskArrowheadType()
{
    Console.Write("Select the arrowhead type. (Steel, Wood, Obsidian): ");
    string input = Console.ReadLine();
    return input switch
    {
        "Steel" => ArrowheadType.Steel,
        "Wood" => ArrowheadType.Wood,
        "Obsidian" => ArrowheadType.Obsidian
    };
}

/// <summary>
/// It asks the user for the fletching type and returns the fletching type based on the answer.
/// </summary>
/// <returns> Returns the fletching type selected by the user. </returns>
FletchingType AskFletchingType()
{
    Console.Write("Select the fletching type. (Plastic, Turkey Feathers, Goose Feathers): ");
    string input = Console.ReadLine();
    return input switch
    {
        "Plastic" => FletchingType.Plastic,
        "Turkey Feathers" => FletchingType.TurkeyFeathers,
        "Goose Feathers" => FletchingType.GooseFeathers
    };
}

/// <summary>
/// It asks the user for the arrow shaft length, and if the answer is between 60 and 100, it returns the arrow shaft.
/// </summary>
/// <returns> Returns the arrow shaft lenght selected by the user. </returns>
int AskShaftLength()
{
    do
    {
        Console.Write("Select the shaft length. (A length between 60 and 100 cm long): ");
        int input = Convert.ToInt32(Console.ReadLine());
        if (input >= 60 && input <= 100) return input;
    } while (true);
}

/// <summary>
/// Represents an arrow made of an arrowhead, fletching, and a shaft.
/// It is used to calculate the cost of the arrow based on its parts.
/// </summary>
class Arrow
{
    /// <summary> The type of the arrowhead (Steel, Wood, or Obsidian). </summary>
    private ArrowheadType _arrowheadType;

    /// <summary> The type of the fletching (Plastic, Turkey Feathers, or Goose Feathers). </summary>
    private FletchingType _fletchingType;

    /// <summary> The length of the arrow shaft in centimeters (between 60 and 100). </summary>
    private int _shaftLength;

    /// <summary> It returns the arrowhead type. </summary>
    /// <returns> Arrowhead type. </returns>
    public ArrowheadType GetArrowheadType() => _arrowheadType;

    /// <summary> It returns the fletching type. </summary>
    /// <returns> Fletching type. </returns>
    public FletchingType GetFletchingType() => _fletchingType;

    /// <summary> It returns the arrow shaft lenght. </summary>
    /// <returns> Arrow shaft lenght. </returns>
    public int GetShaftLength() => _shaftLength;

    /// <summary>
    /// Initializes a new instance of the <see cref="Arrow"/> class.
    /// </summary>
    /// <param name="arrowheadType"> The type of the arrowhead. </param>
    /// <param name="fletchingType"> The type of the fletching. </param>
    /// <param name="shaftLength"> The length of the shaft in centimeters. </param>
    public Arrow(ArrowheadType arrowheadType, FletchingType fletchingType, int shaftLength)
    {
        _arrowheadType = arrowheadType;
        _fletchingType = fletchingType;
        _shaftLength = shaftLength;
    }

    /// <summary>
    /// It calculates the cost based on the materials and length of the arrow.
    /// </summary>
    /// <returns> Returns the cost of the arrow. </returns>
    public float GetCost()
    {
        float cost = 0;

        cost += _arrowheadType switch
        {
            ArrowheadType.Steel => 10,
            ArrowheadType.Wood => 3,
            ArrowheadType.Obsidian => 5
        };

        cost += _fletchingType switch
        {
            FletchingType.Plastic => 10,
            FletchingType.TurkeyFeathers => 5,
            FletchingType.GooseFeathers => 3
        };

        cost += _shaftLength * 0.05f;
        return cost;
    }
}

// Describe the types of arrowheads and the types of fletching.
enum ArrowheadType { Steel, Wood, Obsidian }
enum FletchingType { Plastic, TurkeyFeathers, GooseFeathers }
