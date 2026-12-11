class Spade : Card
{
    public Spade(int rank)
    {
        _rank = rank;
    }

    protected override string GetSuit()
    {
        return "♠";
    }
}