abstract class Card
{   
    protected int _rank;

    public int GetRank()
    {
        return _rank;
    }

    protected abstract string GetSuit();

    public void Display()
    {
        if (_rank == 1)
        {
            Console.WriteLine($"|{GetSuit()}  |\n| A |\n|  {GetSuit()}|");
        }
        else if (_rank <= 9 && _rank > 1)
        {
            Console.WriteLine($"|{GetSuit()}  |\n| {_rank} |\n|  {GetSuit()}|");
        }
        else if (_rank == 10)
        {
            Console.WriteLine($"|{GetSuit()}  |\n| ⑩ |\n|  {GetSuit()}|");
        }
        else if (_rank == 11)
        {
            Console.WriteLine($"|{GetSuit()}  |\n| J |\n|  {GetSuit()}|");
        }
        else if (_rank == 12)
        {
            Console.WriteLine($"|{GetSuit()}  |\n| Q |\n|  {GetSuit()}|");
        }
        else if (_rank == 13)
        {
            Console.WriteLine($"|{GetSuit()}  |\n| K |\n|  {GetSuit()}|");
        }
    }
}