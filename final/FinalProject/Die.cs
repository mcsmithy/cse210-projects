class Die
{
    private int _sides;
    private bool _lucky = false;

    private List<string> _animations = new List<string> { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

    public Die(int sides, bool lucky)
    {
        _sides = sides;
        _lucky = lucky;
    }

    public int Roll()
    {
        int x = Random.RandomLast(_sides);
        if (_lucky)
        {
            x = Random.LuckyLast(_sides);
        }

        for (int i = 0; i <= 30; i++)
        {
            Console.Write(_animations[i % _animations.Count()]);
            Thread.Sleep(50);
            Console.Write("\b \b");
        }
        Console.WriteLine(x);
        return x;
    }
}