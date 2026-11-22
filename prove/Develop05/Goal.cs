using System.Reflection.Metadata.Ecma335;

public abstract class Goal
{
    protected string _goalName = "";
    protected string _description = "";
    protected int _points = 0;
    protected bool _status = false;

    public Goal(string name, string description, int points)
    {
        _goalName = name;
        _description = description;
        _points = points;
    }

    public virtual bool IsComplete()
    {
        return _status;
    }

    public virtual void DisplayGoal()
    {
        string x = " ";
        if (IsComplete())
        {
            x = "X";
        }
        Console.WriteLine($"[{x}] {_goalName} ({_description})");  
    }

    public abstract string OneLine();
    
    public abstract int RecordCompletion();
}