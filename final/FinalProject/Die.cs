class Die
{
    private int _sides;
    private bool _lucky = false;

    public Die(int sides)
    {
        _sides = sides;
    }

    public Die(int sides, string lucky)
    {
        _sides = sides;

        if (lucky == "y")
        {
            _lucky = true;
        }
    }

    public int Roll()
    {
        return 0;
    }
}