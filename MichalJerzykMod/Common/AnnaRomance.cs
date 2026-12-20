using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using MichalJerzykMod.Content.Buffs;
using MichalJerzykMod.Content.Items;

namespace MichalJerzykMod.Common
{
    /// <summary>
    /// Logika systemu milosci. Etapy: 0 Przyjazn, 1 Zwiazek, 2 Zareczeni, 3 Malzenstwo.
    /// Wszystko wyzwala przycisk "Serce" w oknie rozmowy.
    /// Wazne przedmioty (Bukiet, Pierscionek) wystarczy miec W EKWIPUNKU. Prezenty: przedmiot w rece lub na kursorze.
    /// </summary>
    public static class AnnaRomance
    {
        public const int MaxHearts = 10;
        public const int FriendCap = 5;       // przed wyznaniem serca nie przekrocza 5
        private static readonly Color Pink = new Color(255, 120, 190);

        private static string R(string key, params object[] args)
        {
            return AnnaRoseData.NpcText("Romance." + key, args);
        }

        public static int GiftValue(int type)
        {
            if (type == ModContent.ItemType<RoseBouquet>())
                return 3;

            switch (type)
            {
                case ItemID.Diamond:
                    return 3;
                case ItemID.Ruby:
                case ItemID.Amethyst:
                case ItemID.Topaz:
                case ItemID.Sapphire:
                case ItemID.Emerald:
                    return 2;
                case ItemID.Daybloom:
                case ItemID.Moonglow:
                case ItemID.Blinkroot:
                case ItemID.Waterleaf:
                case ItemID.Fireblossom:
                case ItemID.Shiverthorn:
                case ItemID.Silk:
                case ItemID.PinkGel:
                    return 1;
                case ItemID.RottenChunk:
                case ItemID.Vertebrae:
                    return -1;
                default:
                    return 0;
            }
        }

        public static string FriendshipStatus(AnnaRosePlayer ap)
        {
            string levelName = AnnaRoseData.NpcText("Friendship.Level" + ap.Level);
            if (ap.Level >= AnnaRoseData.MaxLevel)
                return AnnaRoseData.NpcText("Friendship.StatusMax", levelName, ap.FriendshipPoints);
            return AnnaRoseData.NpcText("Friendship.Status", levelName, ap.FriendshipPoints, AnnaRoseData.LevelThresholds[ap.Level + 1]);
        }

        public static string RomanceStatus(AnnaRosePlayer ap)
        {
            string bar = new string('#', ap.Hearts) + new string('.', MaxHearts - ap.Hearts);
            return R("Status", R("Stage" + ap.RomanceStage), bar, ap.Hearts);
        }

        private static void Burst(Player player, int count = 24)
        {
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.PinkTorch, 0f, 0f, 100, default, 1.4f);
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(4f, 4f);
            }
        }

        // ---------- pomocnicze: szukanie przedmiotow ----------
        private static int FindSlot(Player player, int type)
        {
            for (int i = 0; i < 58; i++)
            {
                Item it = player.inventory[i];
                if (it != null && !it.IsAir && it.type == type)
                    return i;
            }
            return -1;
        }

        private static void ConsumeOne(Item item)
        {
            item.stack--;
            if (item.stack <= 0)
                item.TurnToAir();
        }

        private static void ConsumeSlot(Player player, int slot)
        {
            ConsumeOne(player.inventory[slot]);
        }

        /// <summary>Przedmiot do podarowania: kursor, w innym wypadku przedmiot w rece.</summary>
        private static Item PickGiftItem(Player player)
        {
            // Kursor = swiadomy prezent (takze zly). Przedmiot w rece liczy sie tylko, gdy Anna go lubi,
            // zeby przypadkowo trzymany Rotten Chunk nie odbieral serc.
            Item cursor = Main.mouseItem;
            if (cursor != null && !cursor.IsAir && GiftValue(cursor.type) != 0)
                return cursor;

            Item held = player.inventory[player.selectedItem];
            if (held != null && !held.IsAir && GiftValue(held.type) > 0)
                return held;

            return null;
        }

        private static string Ask(AnnaRosePlayer ap, int action, string key)
        {
            ap.PendingAction = action;
            return R(key);
        }

        /// <summary>Glowna obsluga klikniecia przycisku "Serce". Zwraca tekst do okna rozmowy.</summary>
        public static string HandleClick(Player player, AnnaRosePlayer ap)
        {
            string body;
            int bouquet = ModContent.ItemType<RoseBouquet>();
            int ring = ModContent.ItemType<EngagementRing>();
            int bouquetSlot = FindSlot(player, bouquet);
            int ringSlot = FindSlot(player, ring);
            int cap = ap.RomanceStage == 0 ? FriendCap : MaxHearts;
            Item gift = PickGiftItem(player);
            int pending = ap.PendingAction;   // drugie klikniecie "Serce" potwierdza wazna decyzje
            ap.PendingAction = 0;
            bool giftOk = gift != null && !ap.GiftedToday && !(GiftValue(gift.type) > 0 && ap.Hearts >= cap);

            if (ap.Level < 3)
                body = R("NotReady");
            else if (ap.RomanceStage == 0 && ap.Hearts >= FriendCap && bouquetSlot >= 0)
                body = pending == 1 ? Confess(player, ap, bouquetSlot) : Ask(ap, 1, "ConfirmConfess");
            else if (ap.RomanceStage == 1 && ap.Hearts >= MaxHearts && ringSlot >= 0)
                body = pending == 2 ? Propose(player, ap, ringSlot) : Ask(ap, 2, "ConfirmPropose");
            else if (ap.RomanceStage == 2 && ap.DaysEngaged >= 1 && bouquetSlot >= 0)
                body = pending == 3 ? Wedding(player, ap, bouquetSlot) : Ask(ap, 3, "ConfirmWedding");
            else if (giftOk)
                body = Gift(player, ap, gift, cap);
            else
            {
                body = SpendTime(player, ap, cap);
                // Prezent, ktorego nie mozna teraz wreczyc, nie moze blokowac codziennej randki.
                if (gift != null)
                    body += "\n\n" + R(ap.GiftedToday ? "GiftAlready" : "GiftFull");
            }

            string hint = HintText(ap);
            return body + "\n\n" + RomanceStatus(ap) + (hint.Length > 0 ? "\n\n" + hint : "");
        }

        private static string Confess(Player player, AnnaRosePlayer ap, int slot)
        {
            ConsumeSlot(player, slot);
            ap.RomanceStage = 1;
            ap.MissedDays = 0;
            ap.DaysTogether = 0;
            player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<HeartLocket>());
            Burst(player);
            Main.NewText(R("Stage1"), Pink);
            return R("Confess");
        }

        private static string Propose(Player player, AnnaRosePlayer ap, int slot)
        {
            ConsumeSlot(player, slot);
            ap.RomanceStage = 2;
            ap.DaysEngaged = 0;
            Burst(player, 36);
            Main.NewText(R("Stage2"), Pink);
            return R("Propose");
        }

        private static string Wedding(Player player, AnnaRosePlayer ap, int slot)
        {
            ConsumeSlot(player, slot);
            ap.RomanceStage = 3;
            ap.Hearts = MaxHearts;
            player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<WeddingBand>());
            Burst(player, 60);
            Main.NewText(R("WeddingAnnounce", player.name), Pink);
            return R("Wedding");
        }

        private static string Gift(Player player, AnnaRosePlayer ap, Item gift, int cap)
        {
            int giftType = gift.type;
            int value = GiftValue(giftType);
            string itemName = Lang.GetItemNameValue(giftType);

            if (ap.GiftedToday)
                return R("GiftAlready");
            if (value > 0 && ap.Hearts >= cap)
                return R("GiftFull");

            ConsumeOne(gift);
            ap.GiftedToday = true;

            if (value > 0)
            {
                int before = ap.Hearts;
                ap.Hearts = System.Math.Min(cap, ap.Hearts + value);
                int gained = ap.Hearts - before;
                CombatText.NewText(player.getRect(), Pink, "+" + gained);
                return R(value >= 3 ? "GiftLove" : "GiftLike", itemName, gained);
            }

            int minHearts = ap.RomanceStage >= 1 ? FriendCap : 0;
            int lost = ap.Hearts - System.Math.Max(minHearts, ap.Hearts + value);
            ap.Hearts -= lost;
            return R("GiftDislike", itemName, -lost);
        }

        private static string SpendTime(Player player, AnnaRosePlayer ap, int cap)
        {
            if (ap.HeartedToday)
                return R("AlreadyToday");

            ap.HeartedToday = true;
            if (ap.Hearts < cap)
            {
                ap.Hearts++;
                CombatText.NewText(player.getRect(), Pink, "+1");
            }

            string key;
            int n = Main.rand.Next(1, 4);
            bool stargaze = ap.RomanceStage >= 1 && !Main.dayTime;
            if (stargaze)
                key = "Stargaze" + n;
            else if (ap.RomanceStage == 0)
                key = "SpendTime" + n;
            else if (ap.RomanceStage == 3)
                key = "Married" + n;
            else
                key = "Date" + n;

            string text = R(key);
            if (stargaze)
            {
                // Randka pod gwiazdami: spadajace gwiazdy jako prezent od nieba
                int stars = Main.rand.Next(2, 5);
                player.QuickSpawnItem(player.GetSource_GiftOrReward(), ItemID.FallenStar, stars);
                text += "\n\n" + R("StargazeReward", stars);
                for (int i = 0; i < 20; i++)
                {
                    Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.YellowStarDust, 0f, -3f, 100, default, 1.2f);
                    d.noGravity = true;
                    d.velocity = new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-4f, -1f));
                }
            }

            if (ap.RomanceStage >= 1)
                player.AddBuff(ModContent.BuffType<RosyMood>(), 60 * 60 * (ap.RomanceStage == 3 ? 10 : 5));

            return text;
        }

        /// <summary>Zawsze pokazuje, co zrobic dalej (wczesniej bylo to widac tylko w wybranych momentach).</summary>
        private static string HintText(AnnaRosePlayer ap)
        {
            switch (ap.RomanceStage)
            {
                case 0:
                    return ap.Hearts >= FriendCap ? R("ConfessHint") : R("Next0");
                case 1:
                    return ap.Hearts >= MaxHearts ? R("RingHint") : R("Next1");
                case 2:
                    return ap.DaysEngaged < 1 ? R("WeddingWait") : R("WeddingHint");
                default:
                    return "";
            }
        }
    }
}
