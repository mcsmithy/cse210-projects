public class Random
{
    public static int RandomRange(int first, int last)
    {
        return System.Random.Shared.Next(first, last + 1);
    }

    public static int RandomLast(int last)
    {
        return System.Random.Shared.Next(last) + 1;
    }

    public static int LuckyRange(int first, int last)
    {
        int x = RandomRange(first, last);
        int y = RandomRange(first, last);
        if (x < y)
        {
            x = y;
        }
        return x;
    }

    public static int LuckyLast(int last)
    {
        int x = RandomLast(last);
        int y = RandomLast(last);
        if (x < y)
        {
            x = y;
        }
        return x;
    }
}