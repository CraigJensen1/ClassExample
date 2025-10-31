

namespace ClassExample
{
    public class Shop
    {
        private readonly List<ShopItem> _products;
        private User _currentUser;
        public int Gold { get; private set; }
        public int StartingGold { get; }

        public Shop()
        {
            StartingGold = Config.ShopStartingGold;
            Gold = StartingGold;
            _products = Config.StartingShopItems;
        }

        public void Enter(User player)
        {
            _currentUser = player;

            while (true)
            {
                Console.WriteLine(GetActionMenu((player.Inventory.Count != 0) ? 1 : 0));
                Console.Write("Select an option: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int choice))
                {
                    DisplayMessage("Invalid input — please enter a number.", ConsoleColor.Red);
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine(GetProductList());
                        break;

                    case 2:
                        HandlePurchase();
                        break;

                    case 3:
                        HandleSell();
                        break;

                    case 4:
                        Console.WriteLine(_currentUser.GetInventoryDetails());
                        break;

                    case 5:
                        Console.WriteLine(Config.Greetings[2]);
                        _currentUser = null;
                        return;

                    default:
                        DisplayMessage("Invalid option. Please choose 1–5.", ConsoleColor.Red);
                        break;
                }
            }
        }

        private void HandlePurchase()
        {
            string itemName = RequestItemByName("What do you want to purchase?");
            if (itemName == "Terminated") return;

            try
            {
                ShopItem item = GetItemByName(itemName);
                if (!_currentUser.CanAfford(item))
                {
                    DisplayMessage("Insufficient funds — purchase aborted.", ConsoleColor.Red);
                    return;
                }

                _currentUser.MakePurchase(item.Cost, item.Name);
                Gold += item.Cost;

                DisplayMessage($"Bought {item.Name} for {item.Cost} gold. You now have {_currentUser.Gold} gold remaining.", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                DisplayMessage(ex.Message, ConsoleColor.Red);
            }
        }

        private void HandleSell()
        {
            Console.WriteLine($"The shop buys items at {Config.SalesInRowDiscount[1] * 100}% of value.");
            string itemName = RequestItemByName("Enter the item name to sell:");
            if (itemName == "Terminated") return;

            try
            {
                ShopItem item = GetItemByName(itemName);
                int price = (int)(item.Cost * Config.SalesInRowDiscount[1]);
                Gold -= price;

                _currentUser.RemoveItemFromInventory(itemName);
                DisplayMessage($"Sold {item.Name} for {price} gold.", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                DisplayMessage(ex.Message, ConsoleColor.Red);
            }
        }

        private string RequestItemByName(string prompt)
        {
            Console.WriteLine($"{prompt}\nCommands:\n  + none → Cancel\n  + store_inventory → View store\n  + self_inventory → View your inventory");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine().Trim().ToLower();

                if (input == "none") return "Terminated";
                if (input == "store_inventory")
                {
                    Console.WriteLine(GetProductList());
                    continue;
                }
                if (input == "self_inventory")
                {
                    Console.WriteLine(_currentUser.GetInventoryDetails());
                    continue;
                }
                if (ItemInStock(input)) return input;

                DisplayMessage("Item not found. Try again.", ConsoleColor.Yellow);
            }
        }

        private string GetActionMenu(int greetingIndex)
        {
            return $"{Config.Greetings[greetingIndex]}\n" +
                   "What would you like to do?\n" +
                   "  1. View Items\n" +
                   "  2. Buy Item\n" +
                   "  3. Sell Item\n" +
                   "  4. View Inventory\n" +
                   "  5. Exit\n";
        }

        private string GetProductList()
        {
            string output = "Shop Inventory:";
            foreach (var item in _products)
            {
                output += $"\n  + {item.Name} - {item.Cost} gold";
            }
            return output;
        }

        private bool ItemInStock(string itemName)
        {
            foreach (var item in _products)
            {
                if (item.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private ShopItem GetItemByName(string name)
        {
            foreach (var item in _products)
            {
                if (item.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return item;
            }
            throw new Exception("Shop item not found.");
        }

        private void DisplayMessage(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        // Overload (method overloading requirement)
        private void DisplayMessage(string message)
        {
            DisplayMessage(message, ConsoleColor.White);
        }
    }

}
