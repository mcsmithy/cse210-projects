class Club : Card
{
    public Club(int rank)
    {
        _rank = rank;
    }
    
    protected override string GetSuit()
    {
        return "♣";
    }
}