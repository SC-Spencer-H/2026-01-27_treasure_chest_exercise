using App.Classes;
using App.Tools;

internal class Program
{
    static void Main()
    {
        TreasureChest treasureChest = new TreasureChest();

        bool running = true;
        while (running)
        {
            Console.Clear();

            Menu.PrintMenu();
            int input = Menu.SelectOption();

            int amount;
            switch ((Menu.Options)input)
            {
                case Menu.Options.AddGold:
                    amount = Menu.PromptAmount();
                    treasureChest.AddGold(amount);
                    break;
                case Menu.Options.RemoveGold:
                    amount = Menu.PromptAmount();
                    treasureChest.RemoveGold(amount);
                    break;
                case Menu.Options.ViewGold:
                    treasureChest.ViewGold();
                    break;
                case Menu.Options.Leave:
                    running = false;
                    Console.WriteLine("Goodbye!");
                    break;
            }

            if (running)
            {
                Console.Write("\n[PRESS ANY KEY]");
                Console.ReadKey(true);
            }
        }
    }
}