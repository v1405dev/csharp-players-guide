//Thing type.
Console.WriteLine("What kind of thing are we talking about?");
string thing = Console.ReadLine();
//Description.
Console.WriteLine("How would you describe it? Big? Azure? Tattered?");
string describe = Console.ReadLine();
/* "Doom" text. */
string doomText = "Doom";
/* The number. */
string number = "3000";
//Result.
Console.WriteLine("The " + describe + " " + thing + " of " + doomText + " " + number + "!");
