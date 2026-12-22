using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fool_game_ID
{
    internal class Card
    {
        public int Suit; //масть карт. 0-пики, 1 - бубни, 2 - черви, 3 - крести
        public int Number; 
        public Card(int suit, int number)
        {
            Suit = suit;   
            Number = number;
        }
    }
}
