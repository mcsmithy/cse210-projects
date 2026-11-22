class ChecklistGoal : Goal
{
    private int _extraPoints;
    private int _progressRequired;
    private int _progressCompleted = 0;
    public ChecklistGoal(string name, string description, int points, int extraPoints, int progressRequired) : base(name, description, points)
    {
        _extraPoints = extraPoints;
        _progressRequired = progressRequired;
    }
    
    public static ChecklistGoal FromString(string line)
    {
        string[] parts = line.Split("|");
        string name = parts[1];
        string description = parts[2];
        int points = int.Parse(parts[3]);
        bool status = bool.Parse(parts[4]);
        int extraPoints = int.Parse(parts[5]);
        int progressRequired = int.Parse(parts[6]);
        int progressCompleted = int.Parse(parts[7]);

        ChecklistGoal goal = new ChecklistGoal(name, description, points, extraPoints, progressRequired);
        goal._status = status;
        goal._progressCompleted = progressCompleted;
        
        return goal;
    }

    public override int RecordCompletion()
    {
        _progressCompleted += 1;
        if (_progressCompleted == _progressRequired)
        {
            _status = true;
            return _points + _extraPoints;
        }
        else
        {
            return _points;
        }
    }

    public override void DisplayGoal()
    {
        string x = " ";
        if (IsComplete())
        {
            x = "X";
        }
        Console.WriteLine($"[{x}] {_goalName} ({_description}) --- Currently completed: {_progressCompleted}/{_progressRequired}");            
    }

    override public string OneLine()
    {
        string line =$"c|{_goalName}|{_description}|{_points}|{_status}|{_extraPoints}|{_progressRequired}|{_progressCompleted}";
        return line;
    }
}