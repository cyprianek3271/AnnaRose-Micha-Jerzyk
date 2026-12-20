using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using MichalJerzykMod.Common;
using MichalJerzykMod.Content.Items;
using MichalJerzykMod.Content.Projectiles;

namespace MichalJerzykMod.Content.NPCs
{
    [AutoloadHead]
    public class AnnaRose : ModNPC
    {
        public const string ShopName = "Shop";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.SpawnsWithCustomName[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true; // pozwala przywolac Anne komenda /anna spawn takze w multiplayerze

            // Obrona miasta: rzuca platkami roz
            NPCID.Sets.DangerDetectRange[Type] = 600;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 32;
            NPCID.Sets.AttackAverageChance[Type] = 25;

            // Preferencje mieszkaniowe (system zadowolenia)
            NPC.Happiness
                .SetBiomeAffection<ForestBiome>(AffectionLevel.Love)
                .SetBiomeAffection<HallowBiome>(AffectionLevel.Like)
                .SetBiomeAffection<DesertBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<UndergroundBiome>(AffectionLevel.Hate)
                .SetNPCAffection(NPCID.Dryad, AffectionLevel.Love)
                .SetNPCAffection(NPCID.Stylist, AffectionLevel.Like)
                .SetNPCAffection(NPCID.Nurse, AffectionLevel.Like)
                .SetNPCAffection(NPCID.Demolitionist, AffectionLevel.Dislike)
                .SetNPCAffection(NPCID.Merchant, AffectionLevel.Hate);
        }

        public override void SetDefaults()
        {
            NPC.width = 18;
            NPC.height = 40;
            NPC.damage = 15;
            NPC.defense = 15;
            NPC.lifeMax = 300;
            NPC.knockBackResist = 0.5f;
            NPC.friendly = true;
            NPC.townNPC = true;
            NPC.aiStyle = NPCAIStyleID.Passive; // standardowe AI miejskiego NPC
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new FlavorTextBestiaryInfoElement("Mods.MichalJerzykMod.Bestiary.AnnaRose")
            });
        }

        // Opadajace platki roz wokol Anny
        public override void PostAI()
        {
            if (Main.rand.NextBool(30))
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.PinkTorch, 0f, 0.4f, 120, default, 0.9f);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(0.2f, 0.7f));
            }
        }

        // ---------- Animacja: wolniej gdy stoi, szybciej gdy idzie ----------
        // Klatki: 0 = stoi, 1 = poza przejsciowa, 2 i 3 = kroki. Teksturka patrzy w LEWO (jak w Terrarii).
        private static readonly int[] WalkCycle = { 2, 1, 3, 1 };

        public override void FindFrame(int frameHeight)
        {
            bool airborne = !NPC.collideY && System.Math.Abs(NPC.velocity.Y) > 0.5f;
            bool walking = System.Math.Abs(NPC.velocity.X) > 0.2f;
            int frame;

            if (airborne)
            {
                frame = 1;
            }
            else if (walking)
            {
                NPC.frameCounter += System.Math.Abs(NPC.velocity.X) * 0.9 + 0.4;
                if (NPC.frameCounter > 10000)
                    NPC.frameCounter = 0;
                frame = WalkCycle[(int)(NPC.frameCounter / 6.0) % WalkCycle.Length];
            }
            else
            {
                NPC.frameCounter = 0;
                frame = 0; // stoi spokojnie, bez animacji w miejscu
            }

            NPC.frame.Y = frame * frameHeight;
        }

        // ---------- Pojawianie sie ----------
        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            return NPC.downedBoss1; // po pokonaniu Oka Cthulhu
        }

        public override List<string> SetNPCNameList()
        {
            return new List<string> { "Anna Rose" };
        }

        // ---------- Dialogi ----------
        private static string T(string key) => AnnaRoseData.NpcText("Dialogue." + key);

        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            AnnaRosePlayer ap = player.GetModPlayer<AnnaRosePlayer>();
            ap.PendingAction = 0;

            string line;
            if (!ap.MetAnna)
            {
                ap.MetAnna = true;
                line = T("First");
            }
            else
            {
                WeightedRandom<string> chat = new WeightedRandom<string>();

                if (Main.dayTime)
                {
                    chat.Add(T("Day1"));
                    chat.Add(T("Day2"));
                    chat.Add(T("Day3"));
                    chat.Add(T("Day4"));
                }
                else
                {
                    chat.Add(T("Night1"));
                    chat.Add(T("Night2"));
                    chat.Add(T("Night3"));
                }

                if (Main.raining)
                {
                    chat.Add(T("Rain1"), 2.0);
                    chat.Add(T("Rain2"), 2.0);
                }
                if (Main.bloodMoon)
                    chat.Add(T("BloodMoon1"), 4.0);
                if (player.ZoneHallow)
                    chat.Add(T("Hallow1"), 2.0);
                if (player.ZoneSnow)
                    chat.Add(T("Snow1"), 2.0);
                if (player.ZoneCorrupt || player.ZoneCrimson)
                    chat.Add(T("Evil1"), 2.0);
                if (NPC.downedBoss3)
                    chat.Add(T("Skeletron1"), 1.0);
                if (Main.hardMode)
                    chat.Add(T("HardMode1"), 1.0);

                if (AnnaWorldSystem.downedSuitor)
                {
                    chat.Add(T("SuitorDefeated1"), 2.0);
                    chat.Add(T("SuitorDefeated2"), 2.0);
                }
                else
                {
                    chat.Add(T("Suitor1"), 1.5);
                    chat.Add(T("Suitor2"), 1.5);
                }

                if (ap.RomanceStage == 1)
                {
                    chat.Add(T("Dating1"), 3.0);
                    chat.Add(T("Dating2"), 3.0);
                    chat.Add(T("Dating3"), 3.0);
                }
                else if (ap.RomanceStage == 2)
                {
                    chat.Add(T("Engaged1"), 4.0);
                    chat.Add(T("Engaged2"), 4.0);
                }
                else if (ap.RomanceStage == 3)
                {
                    chat.Add(T("Married1"), 4.0);
                    chat.Add(T("Married2"), 4.0);
                    chat.Add(T("Married3"), 4.0);
                }

                int level = ap.Level;
                if (level >= 1)
                {
                    chat.Add(T("Level" + level + "_1"), 2.0);
                    chat.Add(T("Level" + level + "_2"), 2.0);
                }

                line = chat;
            }

            // Po 3 dniach zwiazku Anna daje zaproszenie na pojedynek z zalotnikiem
            if (ap.RomanceStage >= 1 && ap.DaysTogether >= 3 && !ap.InvitationGiven)
            {
                ap.InvitationGiven = true;
                player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<ThornedInvitation>());
                line += "\n\n" + AnnaRoseData.NpcText("Romance.InvitationGift");
            }

            // Podziekowanie za pokonanie Lorda Ciern
            if (AnnaWorldSystem.downedSuitor && !ap.SuitorThanked)
            {
                ap.SuitorThanked = true;
                player.QuickSpawnItem(player.GetSource_GiftOrReward(), ItemID.GoldCoin, 5);
                int heartCap = ap.RomanceStage == 0 ? AnnaRomance.FriendCap : AnnaRomance.MaxHearts;
                ap.Hearts = System.Math.Min(heartCap, ap.Hearts + 2);
                line += "\n\n" + AnnaRoseData.NpcText("Romance.SuitorThanks") + ap.AddPoints(3);
            }

            // Wizualnie: kilka serduszek przy rozmowie
            for (int i = 0; i < 8; i++)
            {
                Dust hd = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.PinkTorch, 0f, -1.5f, 100, default, 1.2f);
                hd.noGravity = true;
            }

            if (ap.LostHeartPending)
            {
                ap.LostHeartPending = false;
                line += "\n\n" + AnnaRoseData.NpcText("Romance.Missed");
            }

            if (ap.AnniversaryPending)
            {
                ap.AnniversaryPending = false;
                var giftSource = player.GetSource_GiftOrReward();
                player.QuickSpawnItem(giftSource, ModContent.ItemType<RoseBouquet>(), 2);
                player.QuickSpawnItem(giftSource, ItemID.GoldCoin, 3);
                line += "\n\n" + AnnaRoseData.NpcText("Romance.Anniversary", ap.DaysTogether);
            }

            // Codzienna rozmowa = +1 punkt przyjazni
            if (!ap.TalkedToday)
            {
                ap.TalkedToday = true;
                if (ap.FriendshipPoints < AnnaRoseData.LevelThresholds[AnnaRoseData.MaxLevel])
                {
                    string extra = ap.AddPoints(1);
                    line += "\n\n" + AnnaRoseData.NpcText("Friendship.DailyBonus", ap.FriendshipPoints, NextThreshold(ap)) + extra;
                    CombatText.NewText(NPC.getRect(), new Color(255, 120, 190), "+1");
                }

                // Malzonka codziennie ma dla ciebie niespodzianke
                if (ap.RomanceStage == 3)
                    line += "\n\n" + GiveSpouseGift(player);
            }

            return line;
        }

        private static string GiveSpouseGift(Player player)
        {
            int type;
            int stack;
            switch (Main.rand.Next(4))
            {
                case 0: type = ModContent.ItemType<RoseBouquet>(); stack = 1; break;
                case 1: type = ItemID.LesserHealingPotion; stack = 3; break;
                case 2: type = ItemID.GoldCoin; stack = 1; break;
                default: type = ItemID.HealingPotion; stack = 2; break;
            }
            player.QuickSpawnItem(player.GetSource_GiftOrReward(), type, stack);
            return AnnaRoseData.NpcText("Romance.DailyGift", stack, Lang.GetItemNameValue(type));
        }

        private static int NextThreshold(AnnaRosePlayer ap)
        {
            int level = ap.Level;
            return level >= AnnaRoseData.MaxLevel
                ? AnnaRoseData.LevelThresholds[AnnaRoseData.MaxLevel]
                : AnnaRoseData.LevelThresholds[level + 1];
        }

        // ---------- Przyciski ----------
        public override void SetChatButtons(ref string button, ref string button2)
        {
            AnnaRosePlayer ap = Main.LocalPlayer.GetModPlayer<AnnaRosePlayer>();
            button = Language.GetTextValue("LegacyInterface.28"); // "Sklep"
            button2 = ap.QuestIndex >= AnnaRoseData.Quests.Length
                ? AnnaRoseData.NpcText("Buttons.Heart")
                : AnnaRoseData.NpcText("Buttons.Quest");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
            {
                shopName = ShopName;
                return;
            }

            Player player = Main.LocalPlayer;
            AnnaRosePlayer ap = player.GetModPlayer<AnnaRosePlayer>();

            // Wszystkie zadania wykonane -> przycisk "Serce" (system milosci)
            if (ap.QuestIndex >= AnnaRoseData.Quests.Length)
            {
                Main.npcChatText = AnnaRomance.HandleClick(player, ap);
                return;
            }

            int index = ap.QuestIndex;
            AnnaRoseData.Quest quest = AnnaRoseData.Quests[index];
            string itemName = Lang.GetItemNameValue(quest.ItemType);

            // Przedmioty mozna oddac od razu, nawet jesli zadanie nie bylo jeszcze "przyjete".
            int have = ap.CountInInventory(quest.ItemType);
            if (have < quest.Count)
            {
                if (!ap.QuestAccepted)
                {
                    ap.QuestAccepted = true;
                    Main.npcChatText = AnnaRoseData.NpcText("Quests.Ask" + (index + 1), quest.Count, itemName);
                }
                else
                {
                    Main.npcChatText = AnnaRoseData.NpcText("Quests.NeedMore", quest.Count, itemName, have);
                }
                return;
            }

            // Oddanie zadania
            ap.ConsumeFromInventory(quest.ItemType, quest.Count);
            ap.QuestIndex++;
            ap.QuestAccepted = false;

            var source = player.GetSource_GiftOrReward();
            if (quest.CoinAmount > 0)
                player.QuickSpawnItem(source, quest.CoinType, quest.CoinAmount);
            if (quest.BonusItem > 0)
                player.QuickSpawnItem(source, quest.BonusItem, quest.BonusStack);

            string extra = ap.AddPoints(quest.Points);
            CombatText.NewText(NPC.getRect(), new Color(255, 120, 190), "+" + quest.Points);

            string text = AnnaRoseData.NpcText("Quests.Done" + (index + 1)) + "\n\n"
                + AnnaRoseData.NpcText("Quests.Reward", quest.Points) + extra;
            if (ap.QuestIndex >= AnnaRoseData.Quests.Length)
                text += "\n\n" + AnnaRoseData.NpcText("Quests.AllDone");
            Main.npcChatText = text;
        }

        // ---------- Sklep ----------
        public override void AddShops()
        {
            Condition level1 = new Condition(Language.GetText("Mods.MichalJerzykMod.Conditions.Level1"),
                () => Main.LocalPlayer.GetModPlayer<AnnaRosePlayer>().Level >= 1);
            Condition dating = new Condition(Language.GetText("Mods.MichalJerzykMod.Conditions.Dating"),
                () => Main.LocalPlayer.GetModPlayer<AnnaRosePlayer>().RomanceStage >= 1);
            Condition level2 = new Condition(Language.GetText("Mods.MichalJerzykMod.Conditions.Level2"),
                () => Main.LocalPlayer.GetModPlayer<AnnaRosePlayer>().Level >= 2);
            Condition level3 = new Condition(Language.GetText("Mods.MichalJerzykMod.Conditions.Level3"),
                () => Main.LocalPlayer.GetModPlayer<AnnaRosePlayer>().Level >= 3);

            new NPCShop(Type, ShopName)
                .Add(ItemID.PinkGel)
                .Add(ItemID.DaybloomSeeds)
                .Add<RoseBouquet>(level1)
                .Add(ItemID.Silk, level1)
                .Add(ItemID.MoonglowSeeds, level2)
                .Add<PinkRibbon>(level2)
                .Add(ItemID.LesserHealingPotion, level2)
                .Add(ItemID.HealingPotion, level3)
                .Add<RosyBathtub>(level3)
                .Add<HeartLocket>(dating)
                .Add<ThornedInvitation>(dating)
                .Register();
        }

        // Rabat 10% od poziomu 3 (Przyjaciolka)
        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            AnnaRosePlayer ap = Main.LocalPlayer.GetModPlayer<AnnaRosePlayer>();
            if (ap.Level < 3)
                return;

            float multiplier = ap.RomanceStage == 3 ? 0.75f : 0.9f;

            for (int i = 0; i < items.Length; i++)
            {
                Item item = items[i];
                if (item == null || item.IsAir)
                    continue;
                item.shopCustomPrice = (int)(item.value * multiplier);
            }
        }

        // ---------- Walka (obrona miasta) ----------
        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 18;
            knockback = 3f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 18;
            randExtraCooldown = 20;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<RosePetal>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 9f;
            randomOffset = 1f;
        }
    }
}
