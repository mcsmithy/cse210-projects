class Card
{
    protected string _suit;
    protected int _rank;

    public int GetRank()
    {
        return _rank;
    }
    
    public void Display()
    {
        Console.WriteLine($"|---|\n|{_suit}  |\n| {_rank} |\n|  {_suit}|\n|---|");
    }
}