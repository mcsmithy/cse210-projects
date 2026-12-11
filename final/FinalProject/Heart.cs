class Heart : Card
{
    public Heart(int rank)
    {
        _rank = rank;
    }

    protected override string GetSuit()
    {
        return "♥";
    }
}