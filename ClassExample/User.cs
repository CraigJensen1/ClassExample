
namespace ClassExample
{
    public class User
    {   
        public int Gold { get; private set; }
        public int StartingGold { get; }
        public List<ShopItem> Inventory { get; } = new List<ShopItem>();

        public User()
        {
            StartingGold = Config.StartingGold;
            Gold = StartingGold;
        }

        public void RemoveItemFromInventory(string name)
        {
            int index = GetItemIndexByName(name);
            if (index >= 0)
            {
                Inventory.RemoveAt(index);
            }
            else
            {
                Console.WriteLine($"Item \"{name}\" not found in inventory.");
            }
        }

        public void MakePurchase(int cost, string name)
        {
            if (Gold >= cost)
            {
                Gold -= cost;
                Inventory.Add(new ShopItem(cost, name));
            }
            else
            {
                Console.WriteLine("Purchase failed — insufficient funds.");
            }
        }

        public bool CanAfford(ShopItem item)
        {
            return item.Cost <= Gold;
        }

        public string GetInventoryDetails()
        {
            string output = $"Total items: {Inventory.Count}";
            foreach (var item in Inventory)
            {
                output += $"\n   + {item.Name}";
            }

            return output;
        }

        private int GetItemIndexByName(string name)
        {
            for (int i = 0; i < Inventory.Count; i++)
            {
                if (Inventory[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
