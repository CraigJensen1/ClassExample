
namespace ClassExample
{
    public class ShopItem
    {
        public int Cost { get; }
        public string Name { get; }

        public ShopItem(int cost = 0, string name = "UnnamedShopItem")
        {
            Cost = cost;
            Name = name;
        }
    }
}
