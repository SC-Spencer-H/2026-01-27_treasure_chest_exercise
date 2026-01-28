using System;
using System.Collections.Generic;
using System.Text;

namespace App.Tools
{
    static internal class Menu
    {
        static public void PrintMenu()
        {
            Console.WriteLine("----- TREASURE CHEST -----");
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("1 => Add gold");
            Console.WriteLine("2 => Remove gold");
            Console.WriteLine("3 => View gold");
            Console.WriteLine("4 => Leave");
        }

        static public int PromptAmount()
        {
            Console.WriteLine("How much?");

            int amount;
            bool invalidAmount = false;
            do
            {
                if (invalidAmount) ClearLine();
                Console.Write("> ");

                invalidAmount = !int.TryParse(Console.ReadLine(), out amount);
            }
            while (invalidAmount);

            return amount;
        }

        static public int SelectOption()
        {
            int input;
            bool invalidKey;
            do
            {
                invalidKey = !int.TryParse(Console.ReadKey(true).KeyChar.ToString(), out input);
            }
            while (invalidKey || !Menu.IsValidOption(input));

            Console.WriteLine("> " + input);
            return input;
        }

        static public bool IsValidOption(int input)
        {
            if (Enum.IsDefined<Options>((Options)input))
            {
                return true;
            }
            else return false;
        }

        static private void ClearLine(bool enterOffset = true)
        {
            if (enterOffset) Console.CursorTop--;

            Console.CursorLeft = 0;
            
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                Console.Write(" ");
            }

            Console.CursorLeft = 0;
        }

        public enum Options
        {
            AddGold = 1,
            RemoveGold,
            ViewGold,
            Leave
        }
    }
}
