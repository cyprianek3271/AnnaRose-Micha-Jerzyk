using Terraria;
using Terraria.ID;
using Terraria.Localization;

namespace MichalJerzykMod.Common
{
    /// <summary>Stale i dane systemu przyjazni Anny Rose.</summary>
    public static class AnnaRoseData
    {
        public const string ModName = "MichalJerzykMod";

        // Punkty potrzebne do kolejnych poziomow (0 = Nieznajoma ... 4 = Najlepsza przyjaciolka).
        public static readonly int[] LevelThresholds = { 0, 3, 7, 13, 20 };
        public const int MaxLevel = 4;

        public static int GetLevel(int points)
        {
            int level = 0;
            for (int i = 1; i < LevelThresholds.Length; i++)
            {
                if (points >= LevelThresholds[i])
                    level = i;
            }
            return level;
        }

        public struct Quest
        {
            public int ItemType;
            public int Count;
            public int Points;
            public int CoinType;
            public int CoinAmount;
            public int BonusItem;
            public int BonusStack;

            public Quest(int itemType, int count, int points, int coinType, int coinAmount, int bonusItem = 0, int bonusStack = 0)
            {
                ItemType = itemType;
                Count = count;
                Points = points;
                CoinType = coinType;
                CoinAmount = coinAmount;
                BonusItem = bonusItem;
                BonusStack = bonusStack;
            }
        }

        // Lancuch zadan. Kazde zadanie: przynies przedmioty -> punkty przyjazni + nagroda.
        public static readonly Quest[] Quests =
        {
            new Quest(ItemID.Daybloom,      3,  2, ItemID.SilverCoin, 50),
            new Quest(ItemID.PinkGel,       10, 2, ItemID.SilverCoin, 80, ItemID.LesserHealingPotion, 3),
            new Quest(ItemID.Silk,          8,  2, ItemID.GoldCoin,   1),
            new Quest(ItemID.GlowingMushroom, 10, 3, ItemID.GoldCoin, 2, ItemID.RecallPotion, 2),
            new Quest(ItemID.LifeCrystal,   1,  4, ItemID.GoldCoin,   5),
        };

        /// <summary>Pobiera przetlumaczony tekst z Mods.MichalJerzykMod.*</summary>
        public static string Text(string key, params object[] args)
        {
            return Language.GetTextValue("Mods." + ModName + "." + key, args);
        }

        public static string NpcText(string key, params object[] args)
        {
            return Text("NPCs.AnnaRose." + key, args);
        }
    }
}
