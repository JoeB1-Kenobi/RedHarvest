
    

    Menu();

    void Menu()
    {
    Console.WriteLine("Red Harvest");
    Console.WriteLine("A game about grain recquisitioning.");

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
        CreateGame();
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

void CreateGame()
{
    Game game;
    game = new Game();
    game.NewGame();
}


