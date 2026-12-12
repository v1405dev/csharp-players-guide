// Variable declarations and initialization
ChestState chestState = ChestState.Locked;
string command;

// It continuously asks you about the box's status and what you want to do until you use the “exit” command to leave the loop.
// The command is executed if it apporite the box's state; otherwise, the same question is asked again.
while (true)
{
    Console.Write($"This chest is {chestState}. What do you want to do? ");
    command = Console.ReadLine();

    if (chestState == ChestState.Locked && command == "unlock") chestState = ChestState.Closed;
    if (chestState == ChestState.Closed && command == "open") chestState = ChestState.Open;
    if (chestState == ChestState.Open && command == "close") chestState = ChestState.Closed;
    if (chestState == ChestState.Closed && command == "lock") chestState = ChestState.Locked;
    if (command == "exit") return;
}

// Define the situations in which the box might be found
enum ChestState { Locked, Closed, Open }
