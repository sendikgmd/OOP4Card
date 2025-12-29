using System;

namespace OOP04
{
        public class Card
        {
            public int Number { get; private set; }
            public string Suit { get; private set; }

            public Card(int number, string suit)
            {
                Number = number;
                Suit = suit;
            }
            public void ShofInfo()
            {
                if(Number == 10)
                Console.WriteLine($"у тебя дама с мастью карты: {Suit}");
                if (Number == 11)
                Console.WriteLine($"у тебя король с мастью карты: {Suit}");
            if (Number == 12)
                Console.WriteLine($"у тебя туз с мастью карты: {Suit}");
            else
                Console.WriteLine($"номер карты: {Number} масть карты: {Suit}");
            }
        }
}