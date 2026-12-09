public class Game
{
    int SquadSize;
    int GrainQuota;
    int quotaRemaining;
    int GrainHeld;
    int Morale;
    int DayNum;
    Village currentVillage;
    public List<Village> Villages { get; set; } = new List<Village>();

    public Game()
    {
        Morale = 100;
        SquadSize = 8;
        DayNum = 1;

        Villages.Add(new Village("Village A", 100, 50, 50));
        Villages.Add(new Village("Village B", 200, 100, 70));
        Villages.Add(new Village("Village C", 150, 75, 60));
        Villages[0].Neighbours.Add(Villages[1]);
        Villages[0].Neighbours.Add(Villages[2]);
        Villages[1].Neighbours.Add(Villages[0]);
        Villages[1].Neighbours.Add(Villages[2]);
        Villages[2].Neighbours.Add(Villages[0]);
        Villages[2].Neighbours.Add(Villages[1]);

        currentVillage = Villages[0];
       
    }


public void NewGame()
{
    Console.WriteLine("Russia. 1918. The revolution requires food.");
    Console.WriteLine("You lead a group of 8 Red Army soldiers to requisition grain from a nearby village.");
    Console.WriteLine("The day's quota is 75 grain");
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
    BaseCamp();
}

public void playGame()
    {
        
    }

    void BaseCamp()
{
    Console.WriteLine("You are at the base camp.");
    Console.WriteLine("Move out? [Y] or send the day's grain to moscow and rest [N]");
    string choice = Console.ReadLine()?.ToUpper() ?? "";
    if (choice == "Y")
    {
        MoveOut();
    }
    else
    {
        Rest();
        //add save / quit logic later
    }
}

void MoveOut()
    {
        GenerateQuota();
        Console.WriteLine("Which village do you want to go to?");
        EnterVillage(Villages[Console.ReadLine() == "1" ? 0 : 1]); // This is a placeholder for village selection logic
    }
void Rest()
    {
        NewDay();
    }

void NewDay()
    {
        DayNum += 1;
        
    }
public void GenerateQuota()
    {
        Random rng = new Random();
        GrainQuota = rng.Next(50,201);
        quotaRemaining = GrainQuota;
    }
public void loadGame()
{
    //add load logic
}

void EnterVillage(Village village)
{
    Console.WriteLine($"You have entered {village.Name}.");
    Console.WriteLine($"Grain available: {village.Grain}");
    Console.WriteLine($"Population: {village.Population}");
    Console.WriteLine($"Trust Level: {village.TrustLevel}");

    Console.WriteLine("It is estimated the village is capable of providing " + village.Grain + " grain.");
    Console.WriteLine("The villagers offer up " + village.Grain / 2 + " grain");


    //the actions of the villagers will change based on how much grain you take, how many soldiers you have,
    //trust level, how much grain you have already taken, and how many days have passed.
    // The villagers will react to your actions and may become hostile if you take too much or if you have too many soldiers.

    // Add more logic for interacting with the village
    

    int collectedFromVillage = village.Grain / 2;

    Console.WriteLine("Quota Remaining: " + quotaRemaining);
    Console.WriteLine("You have collected " + collectedFromVillage + " grain from the village so far.");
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
            Console.WriteLine("Back to base [1] or travel to a neighbouring village [2]?");
        }

    // Exit the loop if the player chooses to leave
    }
}

void DisplayMap()
{
    
}
}


