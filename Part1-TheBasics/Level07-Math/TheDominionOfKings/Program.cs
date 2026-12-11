// Variable declarations and initialization
int numberOfEstate;
int numberOfDuchy;
int numberOfProvince;

int totalScore = 0;

int estatePoint = 1;
int duchyPoint = 3;
int provincePoint = 6;

// Ask for the number of estates and calculate the score
Console.WriteLine("Enter the number of estates.");
numberOfEstate = Convert.ToInt32(Console.ReadLine());
totalScore += numberOfEstate * estatePoint;

// Ask for the number of duchies and calculate the score
Console.WriteLine("Enter the number of duchies.");
numberOfDuchy = Convert.ToInt32(Console.ReadLine());
totalScore += numberOfDuchy * duchyPoint;

// Ask for the number of provinces and calculate the score
Console.WriteLine("Enter the number of provinces.");
numberOfProvince = Convert.ToInt32(Console.ReadLine());
totalScore += numberOfProvince * provincePoint;

// Display the total score
Console.WriteLine("Your total score is " + totalScore + ".");
