using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PickRandomCards
{
    class CardPicker
    {
        static Random random = new Random();
        public static string[] PickSomeCards(int numberOfCards)
        {
            string[] pickedCards = new string[numberOfCards];

            for (int i = 0; i < numberOfCards; i++)
            {
                pickedCards[i] = RandomValue() + " of " + RandomSuit();
            }
            return pickedCards;
        }

        private static string RandomSuit()
        {
            //Получить случайное число от 1 до 4
            int value = random.Next(1, 5);

            // Если это 1, вернуть строку Spades
            if (value == 1) return "Spades";
            // Если это 2, вернуть строку Hearts
            if (value == 2) return "Hearts";
            // Если это 3, вернуть строку Clubs
            if (value == 3) return "Clubs";
            // Если выполнение продолжается, вернуть строку Diamonds
            return "Diamonds";
        }

        private static string RandomValue()
        {
            // Получить случайное число от 1 до 13
            int value = random.Next(1, 14);

            //Если это 1, вернуть строку Ace
            if (value == 1) return "Ace";
            // Если это 11, вернуть строку Jack
            if (value == 11) return "Jack";
            // Если это 12, вернуть строку Queen
            if (value == 12) return "Queen";
            // Если это 13, вернуть строку King
            if (value == 13) return "King";

            // Если выполнение продолжается, вернуть введённое число приведённое в строку
            return value.ToString();
        }
    }
}
