namespace PickRandomCardsMAUI
{
    internal class CardPicker
    {

        /// <summary>
        /// This method will pick a number of random cards from a standard deck of 52 cards
        /// </summary>
        /// <param name="numberOfCards">It is the usr input to the method</param>
        /// <returns></returns>
        public static string[] PickSomeCards(int numberOfCards)  //It will return a string array
        {
            string[] pickedCards = new string[numberOfCards];
            for (int i = 0; i < numberOfCards; i++)
            {
                pickedCards[i] = RandomValue() + " of " + RandomSuit();

            }
            return pickedCards;

        }
        /// <summary>
        /// Selects a random playing card suit from Spades, Hearts, Clubs, or Diamonds.
        /// </summary>
        /// <returns>A string representing the randomly selected suit. The value will be "Spades", "Hearts", "Clubs", or
        /// "Diamonds".</returns>
        private static string RandomSuit()
        {
            int value = Random.Shared.Next(1, 5);
            if (value == 1) return "Spades";
            if (value == 2) return "Hearts";
            if (value == 3) return "Clubs";
            return "Diamonds";

        }
        private static string RandomValue()
        {
            int value = Random.Shared.Next(1, 14);
            if (value == 1) return "Ace";
            if (value == 11) return "Jack";
            if (value == 12) return "Queen";
            if (value == 13) return "King";
            return value.ToString();


        }

    }
}
