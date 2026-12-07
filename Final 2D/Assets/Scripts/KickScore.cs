namespace MistyValley
{
    public enum Rarity { Common = 1, Uncommon = 2, Rare = 3 }

    // A value type lets the inventory take a snapshot at the start of each day.
    public struct KickScore
    {
        public int Common { get; private set; }
        public int Uncommon { get; private set; }
        public int Rare { get; private set; }
        public int Total => Common + Uncommon * (int)Rarity.Uncommon + Rare * (int)Rarity.Rare;
        public static string Points(int value) => value == 1 ? "1 pt" : $"{value} pts";

        public void Add(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Common: Common++; break;
                case Rarity.Uncommon: Uncommon++; break;
                case Rarity.Rare: Rare++; break;
            }
        }
    }
}
