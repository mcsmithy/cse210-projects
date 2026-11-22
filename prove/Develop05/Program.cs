// For this assignment I was creative by showing a dinosaur to the screen that rewards the user when they pass 10000 points. I also learned about raw strings in my implementation.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        bool dino = true;
        const string dinoString =
"""                                                               
  ___                                      .-~. /_"-._       ________________
`-._~-.                                  / /_ "~o\  :Y      |                |
      \  \                                / : \~x.  ` ')    |  Congrats on   |
      ]  Y                              /  |  Y< ~-.__j    /  10000+ points! |
     /   !                        _.--~T : l  l<  /.-~    /__________________/
    /   /                 ____.--~ .   ` l /~\ \<|Y
   /   /             .-~~"        /| .    ',-~\ \L|
  /   /             /     .^   \ Y~Y \.^>/l_   "--'
 /   Y           .-"(  .  l__  j_j l_/ /~_.-~    .
Y    l          /    \  )    ~~~." / `/"~ / \.__/l_^
|     \     _.-"      ~-{__     l  :  l._Z~-.___.--~^
|      ~---~           /   ~~"---\_  ' __[>
l  .                _.^   ___     _>-y~
 \  \     .      .-~   .-~   ~>--"  /
  \  ~---"            /     ./  _.-'
   "-.,_____.,_  _.--~\     _.-~
               ~~     (   _}
                      `. ~(
                        )  \
                  /,`--'~\--'~\
            ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
""";
        Console.Clear();
        while (true)
        {
            Console.WriteLine();
            manager.DisplayPoints();
            Console.Write("\nMenu options:\n  1. Create New Goal\n  2. List Goals\n  3. Record Event\n  4. Load Goals\n  5. Save Goals\n  6. Quit\nSelect a choice from the menu: ");
            int choice = int.Parse(Console.ReadLine());
            Console.WriteLine();

            if (choice == 1)
            {
                manager.CreateGoal();
            }

            else if (choice == 2)
            {
                manager.ListGoals();
            }

            else if (choice == 3)
            {
                manager.RecordGoal();
                if (dino && manager.GetPoints() >= 10000)
                {
                    dino = false;
                    Console.WriteLine(dinoString);
                }
            }

            else if (choice == 4)
            {
                manager.LoadGoals();
            }

            else if (choice == 5)
            {
                manager.SaveGoals();
            }
            else
            {
                break;
            }
        }
    }
}