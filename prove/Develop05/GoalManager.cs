public class GoalManager
{
    private int _totalPoints = 0;
    private List<Goal> _goals = new List<Goal>();
    public GoalManager()
    {
    }

    public void DisplayPoints()
    {
        Console.WriteLine($"You have {_totalPoints} points.");
    }
    
    public int GetPoints()
    {
        return _totalPoints;
    }

    public void CreateGoal()
    {
        Console.Write($"The types of goals are:\n  1. Simple Goal\n  2. Eternal Goal\n  3. Checklist Goal\nWhat type of goal would you like to create? ");
        int type = int.Parse(Console.ReadLine());
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();
        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());
        if (type == 1)
        {
            Goal goal = new SimpleGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (type == 2)
        {
            Goal goal = new EternalGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (type == 3)
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int times = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus for acomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            Goal goal = new ChecklistGoal(name, description, points, bonus, times);
            _goals.Add(goal);
        }
    }

    public void ListGoals()
    {
        foreach (Goal goal in _goals)
        {
            Console.Write($"{_goals.IndexOf(goal) + 1}. ");
            goal.DisplayGoal();
        }
    }

    public void RecordGoal()
    {
        foreach (Goal goal in _goals)
        {
            if (!goal.IsComplete())
            {
                Console.Write($"{_goals.IndexOf(goal) + 1}. ");
                goal.DisplayGoal();                
            }
        }
        Console.Write("What goal would you like to record? ");
        int rgoal = int.Parse(Console.ReadLine());
        _totalPoints += _goals[rgoal - 1].RecordCompletion();
    }

    public void LoadGoals()
    {
        _goals.Clear();
        Console.Write("What is the name of the file that you would like to load? ");
        string filename = Console.ReadLine();
        bool firstTime = true;
        foreach (string line in System.IO.File.ReadAllLines(filename))
        {
            if (firstTime)
            {
                _totalPoints = int.Parse(line);
                firstTime = false;
            }
            string goalType = line.Split("|")[0];
            if (goalType == "s")
            {
                _goals.Add(SimpleGoal.FromString(line));
            }
            else if (goalType == "e")
            {
                _goals.Add(EternalGoal.FromString(line));
            }
            else if (goalType == "c")
            {
                _goals.Add(ChecklistGoal.FromString(line));
            }
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the name of the file that you would like to save to? ");
        string filename = Console.ReadLine();
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_totalPoints);
            foreach (var g in _goals)
            {
                outputFile.WriteLine(g.OneLine());
            }
        }
    }
}