class Diamond : Card
{
    public Diamond(int rank)
    {
        _rank = rank;
    }
    
    protected override string GetSuit()
    {
        return "♦";
    }
}