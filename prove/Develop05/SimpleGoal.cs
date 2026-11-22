using System.Security.Cryptography;

class SimpleGoal : Goal
{
    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {

    }

    public static SimpleGoal FromString(string line)
    {
        string[] parts = line.Split("|");
        string name = parts[1];
        string description = parts[2];
        int points = int.Parse(parts[3]);
        bool status = bool.Parse(parts[4]);

        SimpleGoal goal = new SimpleGoal(name, description, points);
        goal._status = status;
        
        return goal;
    }

    public override int RecordCompletion()
    {
        _status = true;
        return _points;
    }

    override public string OneLine()
    {
        string line = $"s|{_goalName}|{_description}|{_points}|{_status}";
        return line;
    }
}