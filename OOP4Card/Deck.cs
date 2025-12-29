using System;

namespace OOP04
{
    public class Deck
    {
        public int Number { get; private set; }
        public string Suit { get; private set; }
        public Deck(int number, string suit)
        {
            Number = number;
            Suit = suit;
        }
    }
}