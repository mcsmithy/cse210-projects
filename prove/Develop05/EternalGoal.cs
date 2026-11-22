class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points) : base(name, description, points)
    {
        
    }

    public static EternalGoal FromString(string line)
    {
        string[] parts = line.Split("|");
        string name = parts[1];
        string description = parts[2];
        int points = int.Parse(parts[3]);

        EternalGoal goal = new EternalGoal(name, description, points);
        
        return goal;
    }

    public override int RecordCompletion()
    {
        return _points;
    }

    override public string OneLine()
    {
        string line =$"e|{_goalName}|{_description}|{_points}";
        return line;
    }
}