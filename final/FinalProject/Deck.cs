class Deck
{
    private List<Card> _cards = new List<Card>();
    private List<Card> _hand = new List<Card>();
    private int _type = 0;
    private bool _lucky = false;

    public Deck(int type)
    {
        _type = type;
        ResetDeck();
    }
    public void ResetDeck()
    {
        _cards.Clear();
        if (_type == 3)
        {
            for (int i = 1; i <= 10; i++)
            {
                Card h = new Heart(i);
                Card s = new Spade(i);
                Card c = new Club(i);
                Card d = new Diamond(i);
                _cards.AddRange(h, s, c, d);
            }
        }
        else if (_type == 2)
        {
            for (int i = 11; i <= 13; i++)
            {
                Card h = new Heart(i);
                Card s = new Spade(i);
                Card c = new Club(i);
                Card d = new Diamond(i);
                _cards.AddRange(h, s, c, d);
            }
        }
        else if (_type == 1)
        {
            for (int i = 1; i <= 13; i++)
            {
                Card h = new Heart(i);
                Card s = new Spade(i);
                Card c = new Club(i);
                Card d = new Diamond(i);
                _cards.AddRange(h, s, c, d);
            }
        }
    }

    public void Shuffle()
    {
        _cards = _cards.Shuffle().ToList();
    }

    public void PrintDeck()
    {
        foreach (Card card in _cards)
        {
            card.Display();
            Console.WriteLine();
        }
    }

    public int DrawHand(int cardsCount)
    {
        int total = 0;
        Card handCard;
        for (int i = 0; i < cardsCount; i++)
        {
            handCard = _cards[Random.RandomRange(0, _cards.Count())];
            if (_lucky)
            {
                handCard = _cards[Random.LuckyRange(0, _cards.Count())];
            }
            _hand.Add(handCard);
            total += handCard.GetRank();
        }
        foreach (Card card in _hand)
        {
            card.Display();
            Console.WriteLine();
        }
        Console.WriteLine($"Total: {total}");
        return total;
    }
}