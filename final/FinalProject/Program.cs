class Program
{
    static void Main()
    {
        bool lucky = false;
        while (true)
        {
            Console.Clear();
            Console.Write($"Menu Options:\n  1. Use Dice\n  2. Use Cards\n  3. Toggle Lucky\n  4. Quit\nSelect a choice from the menu: ");
            int choice = int.Parse(Console.ReadLine());
            Console.WriteLine();

            if (choice == 1)
            {
                Console.Clear();
                Console.Write("How many dice would you like to roll: ");
                int count = int.Parse(Console.ReadLine());
                List<Die> dice = new List<Die>();
                for (int i = 0; i < count; i++)
                {
                    Console.Write($"How many sides would you like for die {i + 1}: ");
                    int sides = int.Parse(Console.ReadLine());
                    Die die = new Die(sides, lucky);
                    dice.Add(die);
                }
                while (true)
                {
                    Console.Clear();
                    Console.Write("Roll (y/n)? ");
                    string roll = Console.ReadLine();
                    if (roll == "y")
                    {
                        int total = 0;
                        foreach (Die die in dice)
                        {
                            total += die.Roll();
                        }
                        Console.WriteLine($"Dice total: {total}");
                        Console.Write("Press enter to continue.");
                        Console.ReadLine();
                    }
                    else
                    {
                        break;
                    }
                }
            }
            else if (choice == 2)
            {
                Console.Clear();
                Console.Write("1: Standard 52 Card Deck\n2: Face Card Deck\n3: Number Card Deck\nWhat kind of deck would you like to use (1,2,3)? ");
                int deckType = int.Parse(Console.ReadLine());
                Deck deck = new Deck(deckType);
                while (true)
                {
                    Console.Clear();
                    Console.Write("Deck Options:\n  1. Draw Hand\n  2. Shuffle\n  3. Restore\n  4. Display Deck\n  5. Quit\nWhat would you like to do? ");
                    int deckChoice = int.Parse(Console.ReadLine());
                    if (deckChoice == 1)
                    {
                        Console.Write("How many card would you like to draw? ");
                        int handSize = int.Parse(Console.ReadLine());
                        deck.DrawHand(handSize);
                        Console.Write("Press enter to continue.");
                        Console.ReadLine();
                    }
                    else if (deckChoice == 2)
                    {
                        deck.Shuffle();
                    }
                    else if (deckChoice == 3)
                    {
                        deck.ResetDeck();
                    }
                    else if (deckChoice == 4)
                    {
                        deck.PrintDeck();
                        Console.Write("Press enter to continue.");
                        Console.ReadLine();
                    }
                    else
                    {
                        break;
                    }
                }
            }
            else if (choice == 3)
            {
                Console.Write("Lucky mode (y/n)? ");
                string mode = Console.ReadLine();
                if (mode == "y")
                {
                    lucky = true;
                }
                else
                {
                    lucky = false;
                }
            }
            else if (choice == 4)
            {
                break;
            }
            else
            {
                Console.WriteLine("You ain't that good at follown' instructions!");
                Thread.Sleep(3000);
            }
        }
    }
}