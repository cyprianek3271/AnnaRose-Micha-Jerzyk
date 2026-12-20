using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using MichalJerzykMod.Content.Items;
using MichalJerzykMod.Content.Buffs;
using MichalJerzykMod.Content.NPCs;

namespace MichalJerzykMod.Common
{
    public class AnnaRosePlayer : ModPlayer
    {
        public int FriendshipPoints;
        public int ClaimedRewards;     // bity: 1 << poziom
        public int QuestIndex;         // numer aktualnego zadania
        public bool QuestAccepted;
        public bool MetAnna;
        public bool TalkedToday;

        // --- System milosci ---
        public int Hearts;          // 0..10
        public int RomanceStage;    // 0 przyjazn, 1 zwiazek, 2 zareczeni, 3 malzenstwo
        public int DaysEngaged;
        public int MissedDays;
        public bool HeartedToday;   // juz spedzono czas dzisiaj
        public bool GiftedToday;    // juz dano prezent dzisiaj
        public bool LostHeartPending;
        public bool BathedToday;    // wspolna kapiel raz dziennie
        public int DaysTogether;    // dni od wyznania
        public bool AnniversaryPending;
        public bool InvitationGiven;   // Anna dala zaproszenie na pojedynek
        public bool SuitorThanked;     // Anna podziekowala za pokonanie zalotnika

        public int PendingAction;      // oczekujace potwierdzenie (nie zapisywane)

        // Ostatni zsynchronizowany dzien i swiat (limity dzienne dzialaja tez po wyjsciu z gry)
        public int DayStamp = -1;
        public int WorldStamp = -1;

        public int Level => AnnaRoseData.GetLevel(FriendshipPoints);

        public override void Initialize()
        {
            FriendshipPoints = 0;
            ClaimedRewards = 0;
            QuestIndex = 0;
            QuestAccepted = false;
            MetAnna = false;
            TalkedToday = false;
            Hearts = 0;
            RomanceStage = 0;
            DaysEngaged = 0;
            MissedDays = 0;
            HeartedToday = false;
            GiftedToday = false;
            LostHeartPending = false;
            BathedToday = false;
            DaysTogether = 0;
            AnniversaryPending = false;
            InvitationGiven = false;
            SuitorThanked = false;
            PendingAction = 0;
            DayStamp = -1;
            WorldStamp = -1;
        }

        public override void SaveData(TagCompound tag)
        {
            tag["AnnaRoseFriendship"] = FriendshipPoints;
            tag["AnnaRoseClaimed"] = ClaimedRewards;
            tag["AnnaRoseQuestIndex"] = QuestIndex;
            tag["AnnaRoseQuestAccepted"] = QuestAccepted;
            tag["AnnaRoseMet"] = MetAnna;
            tag["AnnaRoseTalkedToday"] = TalkedToday;
            tag["AnnaRoseHearts"] = Hearts;
            tag["AnnaRoseStage"] = RomanceStage;
            tag["AnnaRoseDaysEngaged"] = DaysEngaged;
            tag["AnnaRoseMissedDays"] = MissedDays;
            tag["AnnaRoseHeartedToday"] = HeartedToday;
            tag["AnnaRoseGiftedToday"] = GiftedToday;
            tag["AnnaRoseLostHeart"] = LostHeartPending;
            tag["AnnaRoseBathedToday"] = BathedToday;
            tag["AnnaRoseDaysTogether"] = DaysTogether;
            tag["AnnaRoseAnniversary"] = AnniversaryPending;
            tag["AnnaRoseInvitation"] = InvitationGiven;
            tag["AnnaRoseSuitorThanked"] = SuitorThanked;
            tag["AnnaRoseDayStamp"] = DayStamp;
            tag["AnnaRoseWorldStamp"] = WorldStamp;
        }

        public override void LoadData(TagCompound tag)
        {
            FriendshipPoints = tag.ContainsKey("AnnaRoseFriendship") ? tag.GetInt("AnnaRoseFriendship") : 0;
            ClaimedRewards = tag.ContainsKey("AnnaRoseClaimed") ? tag.GetInt("AnnaRoseClaimed") : 0;
            QuestIndex = tag.ContainsKey("AnnaRoseQuestIndex") ? tag.GetInt("AnnaRoseQuestIndex") : 0;
            QuestAccepted = tag.ContainsKey("AnnaRoseQuestAccepted") && tag.GetBool("AnnaRoseQuestAccepted");
            MetAnna = tag.ContainsKey("AnnaRoseMet") && tag.GetBool("AnnaRoseMet");
            TalkedToday = tag.ContainsKey("AnnaRoseTalkedToday") && tag.GetBool("AnnaRoseTalkedToday");

            Hearts = tag.ContainsKey("AnnaRoseHearts") ? tag.GetInt("AnnaRoseHearts") : 0;
            RomanceStage = tag.ContainsKey("AnnaRoseStage") ? tag.GetInt("AnnaRoseStage") : 0;
            DaysEngaged = tag.ContainsKey("AnnaRoseDaysEngaged") ? tag.GetInt("AnnaRoseDaysEngaged") : 0;
            MissedDays = tag.ContainsKey("AnnaRoseMissedDays") ? tag.GetInt("AnnaRoseMissedDays") : 0;
            HeartedToday = tag.ContainsKey("AnnaRoseHeartedToday") && tag.GetBool("AnnaRoseHeartedToday");
            GiftedToday = tag.ContainsKey("AnnaRoseGiftedToday") && tag.GetBool("AnnaRoseGiftedToday");
            LostHeartPending = tag.ContainsKey("AnnaRoseLostHeart") && tag.GetBool("AnnaRoseLostHeart");
            BathedToday = tag.ContainsKey("AnnaRoseBathedToday") && tag.GetBool("AnnaRoseBathedToday");
            DaysTogether = tag.ContainsKey("AnnaRoseDaysTogether") ? tag.GetInt("AnnaRoseDaysTogether") : 0;
            AnniversaryPending = tag.ContainsKey("AnnaRoseAnniversary") && tag.GetBool("AnnaRoseAnniversary");
            InvitationGiven = tag.ContainsKey("AnnaRoseInvitation") && tag.GetBool("AnnaRoseInvitation");
            SuitorThanked = tag.ContainsKey("AnnaRoseSuitorThanked") && tag.GetBool("AnnaRoseSuitorThanked");
            DayStamp = tag.ContainsKey("AnnaRoseDayStamp") ? tag.GetInt("AnnaRoseDayStamp") : -1;
            WorldStamp = tag.ContainsKey("AnnaRoseWorldStamp") ? tag.GetInt("AnnaRoseWorldStamp") : -1;

            // Kompatybilnosc ze starym zapisem (wersja 0.1.0): wstazka byla nagroda za poziom 1.
            if (tag.ContainsKey("AnnaRoseRibbonRewarded") && tag.GetBool("AnnaRoseRibbonRewarded"))
            {
                ClaimedRewards |= 1 << 1;
                MetAnna = true;
            }
        }

        public override void PreUpdate()
        {
            if (Player.whoAmI == Main.myPlayer)
                SyncDays();
        }

        /// <summary>
        /// Porownuje dzien swiata z ostatnim zapamietanym i nalicza uplyw dni (rowniez tych, ktore minely poza gra
        /// albo podczas snu). Zmiana swiata nie jest karana.
        /// </summary>
        private void SyncDays()
        {
            int today = AnnaWorldSystem.DayCounter;
            int world = Main.worldID;

            if (WorldStamp != world || DayStamp < 0)
            {
                bool firstTime = DayStamp < 0 && WorldStamp < 0;
                WorldStamp = world;
                DayStamp = today;
                if (!firstTime)
                {
                    TalkedToday = false;
                    HeartedToday = false;
                    GiftedToday = false;
                    BathedToday = false;
                    MissedDays = 0;
                }
                return;
            }

            if (today == DayStamp)
                return;

            int elapsed = today - DayStamp;
            DayStamp = today;
            if (elapsed < 0)
            {
                TalkedToday = false;
                HeartedToday = false;
                GiftedToday = false;
                BathedToday = false;
                return;
            }

            AdvanceDays(System.Math.Min(elapsed, 60));
        }

        private void AdvanceDays(int days)
        {
            for (int d = 0; d < days; d++)
            {
                bool visited = d == 0 && TalkedToday;

                if (RomanceStage >= 1)
                {
                    DaysTogether++;
                    if (DaysTogether % 7 == 0)
                        AnniversaryPending = true; // co 7 dni razem Anna ma prezent

                    if (RomanceStage == 2)
                        DaysEngaged++;

                    if (visited)
                    {
                        MissedDays = 0;
                    }
                    else
                    {
                        MissedDays++;
                        // Tesknota: co 3 dni bez wizyty znika 1 serce (nie ponizej 5, malzenstwo jest odporne).
                        if (RomanceStage < 3 && MissedDays % 3 == 0 && Hearts > AnnaRomance.FriendCap)
                        {
                            Hearts--;
                            LostHeartPending = true;
                        }
                    }
                }

                TalkedToday = false;
                HeartedToday = false;
                GiftedToday = false;
                BathedToday = false;
            }
        }

        public override void PostUpdate()
        {
            // Buff "Sila Milosci" w poblizu Anny, gdy jestescie para.
            if (RomanceStage >= 1 && Main.GameUpdateCount % 30 == 0)
            {
                int idx = NPC.FindFirstNPC(ModContent.NPCType<AnnaRose>());
                if (idx >= 0 && Vector2.Distance(Player.Center, Main.npc[idx].Center) < 1200f)
                    Player.AddBuff(ModContent.BuffType<LoversBond>(), 120);
            }

            // Wizualnie: rozowe platki i serduszka unosza sie wokol pary
            if (RomanceStage >= 1 && Player.HasBuff(ModContent.BuffType<LoversBond>()) && Main.rand.NextBool(10))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.PinkTorch, 0f, -0.5f, 120, default, 1f);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-1.2f, -0.3f));
            }
        }

        /// <summary>Dodaje punkty przyjazni i zwraca tekst o awansie/nagrodach (lub pusty string).</summary>
        public string AddPoints(int amount)
        {
            int oldLevel = Level;
            FriendshipPoints += amount;
            int newLevel = Level;

            string message = "";
            if (newLevel > oldLevel)
            {
                message += AnnaRoseData.NpcText("Friendship.LevelUp", AnnaRoseData.NpcText("Friendship.Level" + newLevel));
                Main.NewText(AnnaRoseData.NpcText("Friendship.LevelUp", AnnaRoseData.NpcText("Friendship.Level" + newLevel)), new Color(255, 120, 190));
            }

            message += GrantPendingRewards();
            return message;
        }

        private string GrantPendingRewards()
        {
            string message = "";
            for (int lvl = 1; lvl <= AnnaRoseData.MaxLevel; lvl++)
            {
                if (Level < lvl || (ClaimedRewards & (1 << lvl)) != 0)
                    continue;

                ClaimedRewards |= 1 << lvl;
                var source = Player.GetSource_GiftOrReward();
                int itemType;
                int stack = 1;
                switch (lvl)
                {
                    case 1: itemType = ModContent.ItemType<PinkRibbon>(); break;
                    case 2: itemType = ModContent.ItemType<RoseBouquet>(); stack = 5; break;
                    case 3: itemType = ModContent.ItemType<RoseCharm>(); break;
                    default: itemType = ModContent.ItemType<RoseWand>(); break;
                }

                Player.QuickSpawnItem(source, itemType, stack);
                message += " " + AnnaRoseData.NpcText("Friendship.Reward" + lvl);
            }
            return message;
        }

        /// <summary>Policz przedmioty w ekwipunku (sloty glowne, bez banków).</summary>
        public int CountInInventory(int type)
        {
            int total = 0;
            for (int i = 0; i < 58; i++)
            {
                Item it = Player.inventory[i];
                if (it != null && !it.IsAir && it.type == type)
                    total += it.stack;
            }
            return total;
        }

        public bool ConsumeFromInventory(int type, int count)
        {
            if (CountInInventory(type) < count)
                return false;

            int remaining = count;
            for (int i = 0; i < 58 && remaining > 0; i++)
            {
                Item it = Player.inventory[i];
                if (it == null || it.IsAir || it.type != type)
                    continue;

                int take = Math.Min(it.stack, remaining);
                it.stack -= take;
                remaining -= take;
                if (it.stack <= 0)
                    it.TurnToAir();
            }
            return true;
        }
    }
}
