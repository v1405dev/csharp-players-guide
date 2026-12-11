// Variable declarations
float tBase;
float tHeight;
float tArea;

// Ask for the length of the base of a triangle
Console.WriteLine("Please enter the base length of the triangle.");
tBase = Convert.ToSingle(Console.ReadLine());

// Ask for the length of a triangle's height
Console.WriteLine("Please enter the height of the triangle.");
tHeight = Convert.ToSingle(Console.ReadLine());

// Calculate the area of a triangle and display the result
tArea = tBase * tHeight / 2f;
Console.WriteLine("The area of your triangle is " + tArea + " units.");
