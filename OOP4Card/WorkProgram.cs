using List;
using System;
using System.Collections.Generic;

namespace OOP04
{
    public class WorkProgram
    {
        public List.List<Deck> _deck = new List.List<Deck>();
        private List.List<Card> _cardPlayer = new List.List<Card>();
        public void Work()
        {

            CreateCard();
            AddCard();
            ShowCard();

            Console.ReadKey();
        }
        private void CreateCard()
        {
                for (int i = 2; i <= 52; i++)
                {
                    if (i <= 12)
                    {
                        Deck newCard = new Deck(i, "черви");
                        _deck.Add(newCard);
                    }
                    if (i > 12 && i <= 24)
                    {
                        Deck newCard = new Deck(i - 12, "бубны");
                        _deck.Add(newCard);
                    }
                    if (i > 24 && i <= 36)
                    {
                        Deck newCard = new Deck(i - 24, "трефы");
                        _deck.Add(newCard);
                    }
                    if (i > 36 && i == 52)
                    {
                        Deck newCard = new Deck(i - 36, "пики");
                        _deck.Add(newCard);
                    }
                }
        ShuffleCards();
        }

        private void ShuffleCards()
        {
            Random random = new Random();

            for (int i = _deck.Count - 1; i > 0; i--)
            {
                int randomIndex = random.Next(i + 1);

                Deck temp = _deck[i];
                _deck[i] = _deck[randomIndex];
                _deck[randomIndex] = temp;
            }
        }

        private void AddCard()
        {

            Console.WriteLine("какое количество карт тебе нужно");
            int UserInput = Convert.ToInt32(Console.ReadLine());
            if (UserInput > 37)
            {
                Console.WriteLine("в колоде всего 36 карт поэтому я покажу всю колоду:");
            }

            for (int i = 0; i < UserInput; i++)
            {
                if (_deck.Count > 0)
                {
                    Deck distributedCard = _deck[0];
                    _deck.RemoveAt(0);

                    Card cardPlayer = new Card(distributedCard.Number, distributedCard.Suit);
                    _cardPlayer.Add(cardPlayer);

                }
            }
        }

        private void ShowCard()
        {
            int Numbering = 1;

            foreach (var cardPlayer in _cardPlayer)
            {
                Console.Write($"{Numbering++}.");
                cardPlayer.ShofInfo();
            }
        }
}
}