using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class TreasureChest
    {
        private int Gold { get; set; } = 0;

        public TreasureChest() { }

        public void AddGold(int amount)
        {
            if (amount >= 0)
            {
                Gold += amount;
                Console.WriteLine($"Gold added: {amount}");
            }
            else
            {
                Console.WriteLine("Cannot add negative gold.");
            }
        }

        public void RemoveGold(int amount)
        {
            if (Gold - amount >= 0)
            {
                Gold -= amount;
                Console.WriteLine($"Gold removed: {amount}");
            }
            else
            {
                Console.WriteLine("Cannot remove more gold than the chest contains.");
            }
        }

        public void ViewGold()
        {
            Console.WriteLine($"Current gold: {Gold}");
        }
    }
}
