

namespace ClassExample
{
    public static class Config
    {
        private static readonly Random Rand = new Random();

        public static int StartingGold { get; } = 150;
        public static int ShopStartingGold { get; } = 312;
        public static double[] SalesInRowDiscount { get; } = { 3, 0.55 };

        public static int GetRandomPrice(int lowerBound = 0, int upperBound = 100)
        {
            return Rand.Next(lowerBound, upperBound);
        }

        public static List<ShopItem> StartingShopItems { get; } = new List<ShopItem>
    {
        new ShopItem(GetRandomPrice(85, 150), "Golden Ring"),
        new ShopItem(GetRandomPrice(75, 100), "Silver Ring"),
        new ShopItem(GetRandomPrice(65, 85),  "Bronze Ring"),
        new ShopItem(GetRandomPrice(200, 250), "Gold Bar"),
        new ShopItem(GetRandomPrice(150, 200), "Silver Bar"),
        new ShopItem(GetRandomPrice(75, 100), "Fine Sword"),
        new ShopItem(GetRandomPrice(75, 95), "Deluxe Sword"),
        new ShopItem(GetRandomPrice(45, 55), "Old Sword"),
        new ShopItem(GetRandomPrice(25, 45), "Snake Oil"),
        new ShopItem(GetRandomPrice(35, 45), "Medicine"),
        new ShopItem(GetRandomPrice(25, 35), "Fancy Painting"),
        new ShopItem(GetRandomPrice(5, 15), "Boring Painting"),
        new ShopItem(GetRandomPrice(5, 15), "Bow and Arrows (12)"),
        new ShopItem(GetRandomPrice(5, 15), "Stamina Potion"),
        new ShopItem(GetRandomPrice(5, 15), "Gold Pocketwatch"),
        new ShopItem(GetRandomPrice(5, 15), "Silver Pocketwatch"),
        new ShopItem(GetRandomPrice(8500, 9500), "TI-84 Graphing Calculator"),
    };

        public static List<string> Greetings { get; } = new List<string>
    {
        "Welcome to The Adventurer’s Shop!",
        "The Adventurer’s Shop welcomes you to continue browsing.",
        "Thank you for visiting The Adventurer’s Shop!"
    };
    }
}
