
    Menu();

    void Menu()
    {
    Console.WriteLine("Red Harvest");
    Console.WriteLine("A game about grain recquisitioning");

    Console.WriteLine("1. Start new game");
    Console.WriteLine("2. Load game");
    Console.WriteLine("3. Quit");

    string choice = "";

    while (choice != "1" && choice != "2" && choice != "3")
    {
        choice = Console.ReadLine() ?? "";
         if (choice == "1")
    {
        Console.WriteLine("Starting new game...");
        NewGame();
    }
    else if (choice == "2")
    {
        Console.WriteLine("Loading game...");
        // Add logic to load a game
    }
    else if (choice == "3")
    {
        Console.WriteLine("Quitting game...");
        // Add logic to quit the game
    }
    else
    {
        Console.WriteLine("Factionalism will not be tolerated. Please select 1, 2, or 3.");
    }

    }
}



void NewGame()
{
    Console.WriteLine("Russia. 1918. The revolution requires food.");
    Console.WriteLine("You lead a group of 8 Red Army soldiers to requisition grain from a nearby village.");
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
    BaseCamp();
}

void BaseCamp()
{
    Console.WriteLine("You are at the base camp.");
    Console.WriteLine("Move out? [Y/N]");
    string choice = Console.ReadLine()?.ToUpper() ?? "";
    if (choice == "Y")
    {
        NewVillage();
    }
    else
    {
        Console.WriteLine("You decide to stay at the base camp for now.");
        BaseCamp();
        //add save / quit logic later
    }
}

void NewVillage()
{
    
}

int quotaRemaining = 100;
int collectedFromVillage = 70;
Console.WriteLine("The village provides 70 grain");
Console.WriteLine("The villagers seem nervous.");
Console.WriteLine("It is estimated the village is capable of providing a further 25 - 50 grain.");
System.Threading.Thread.Sleep(3000);

while (quotaRemaining > 0)
{
    Console.Clear();
    Console.WriteLine("Quota Remaining: " + quotaRemaining);
    Console.WriteLine("You collected " + collectedFromVillage + " grain from the village so far.");
    Console.WriteLine("[1] Search Barn");
    Console.WriteLine("[2] Leave with grain");

    string choice1 = Console.ReadLine() ?? "";
    if (choice1 == "1")
    {
        Console.WriteLine("You search the barn...");
        Random rand = new Random();
        int foundGrain = rand.Next(25, 51); // Randomly find between 25 and 50 grain
        Console.WriteLine("You found " + foundGrain + " grain.");
        collectedFromVillage += foundGrain;
        quotaRemaining -= foundGrain;
        if (quotaRemaining < 0)
        {
            quotaRemaining = 0; // Ensure quota doesn't go negative
        }
    }
    else
    {
        Console.WriteLine("You leave the village with " + collectedFromVillage + " grain.");
        if (collectedFromVillage > 70)
        {
            Console.WriteLine("The villagers watch you leave in silence. A child cries somewhere.");
        }

        break; // Exit the loop if the player chooses to leave
    }
}

