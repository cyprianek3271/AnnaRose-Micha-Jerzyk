using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MichalJerzykMod.Content.Items;
using MichalJerzykMod.Content.NPCs;

namespace MichalJerzykMod.Common
{
    /// <summary>Komendy testowe wpisywane na czacie: /anna ...</summary>
    public class AnnaCommand : ModCommand
    {
        private static readonly Color Info = new Color(255, 160, 210);
        private static readonly Color Warn = new Color(255, 220, 120);

        public override CommandType Type => CommandType.Chat;
        public override string Command => "anna";
        public override string Usage => "/anna <spawn|boss|quest|przyjazn N|serca N|etap 0-3|dzien|przedmioty|status|reset>";
        public override string Description => "Komendy testowe moda Anny Rose (spawn, zadania, serca, etap zwiazku, przedmioty).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            Player player = caller.Player;
            AnnaRosePlayer ap = player.GetModPlayer<AnnaRosePlayer>();

            if (args.Length == 0)
            {
                caller.Reply(Usage, Warn);
                return;
            }

            string sub = args[0].ToLowerInvariant();
            int n = 0;
            bool hasNumber = args.Length > 1 && int.TryParse(args[1], out n);

            switch (sub)
            {
                case "boss":
                    UnlockSpawn();
                    caller.Reply("Oko Cthulhu oznaczone jako pokonane. Anna moze sie teraz wprowadzic.", Info);
                    break;

                case "spawn":
                    UnlockSpawn();
                    if (NPC.AnyNPCs(ModContent.NPCType<AnnaRose>()))
                    {
                        caller.Reply("Anna jest juz w swiecie.", Warn);
                    }
                    else if (Main.netMode == NetmodeID.SinglePlayer)
                    {
                        NPC.NewNPC(player.GetSource_Misc("AnnaCommand"), (int)player.Center.X + 60, (int)player.Center.Y, ModContent.NPCType<AnnaRose>());
                        caller.Reply("Anna pojawila sie obok ciebie. Zbuduj jej dom albo po prostu z nia porozmawiaj.", Info);
                    }
                    else
                    {
                        NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, -1, -1, null, player.whoAmI, ModContent.NPCType<AnnaRose>());
                        caller.Reply("Wyslano prosbe o przywolanie Anny.", Info);
                    }
                    break;

                case "quest":
                    FinishQuests(ap);
                    caller.Reply("Wszystkie zadania ukonczone, przycisk Serce jest dostepny.", Info);
                    break;

                case "przyjazn":
                    if (!hasNumber || n < 0)
                    {
                        caller.Reply("Uzycie: /anna przyjazn <liczba punktow do dodania>", Warn);
                        break;
                    }
                    ap.MetAnna = true;
                    ap.AddPoints(n);
                    caller.Reply("Przyjazn: " + ap.FriendshipPoints + " pkt (poziom " + ap.Level + ").", Info);
                    break;

                case "serca":
                    if (!hasNumber)
                    {
                        caller.Reply("Uzycie: /anna serca <0-10>", Warn);
                        break;
                    }
                    ap.Hearts = Math.Max(0, Math.Min(AnnaRomance.MaxHearts, n));
                    caller.Reply("Serca: " + ap.Hearts + "/10.", Info);
                    break;

                case "etap":
                    if (!hasNumber)
                    {
                        caller.Reply("Uzycie: /anna etap <0-3>  (0 przyjazn, 1 zwiazek, 2 zareczeni, 3 malzenstwo)", Warn);
                        break;
                    }
                    SetStage(player, ap, Math.Max(0, Math.Min(3, n)));
                    caller.Reply("Etap zwiazku: " + ap.RomanceStage + ", serca " + ap.Hearts + "/10.", Info);
                    break;

                case "dzien":
                    ap.TalkedToday = false;
                    ap.HeartedToday = false;
                    ap.GiftedToday = false;
                    ap.BathedToday = false;
                    caller.Reply("Dzienne limity (rozmowa, randka, prezent, kapiel) zresetowane.", Info);
                    break;

                case "przedmioty":
                    GiveItems(player);
                    caller.Reply("Dostajesz przedmioty z moda.", Info);
                    break;

                case "status":
                    caller.Reply("Przyjazn: " + ap.FriendshipPoints + " pkt (poziom " + ap.Level + "), zadanie " + ap.QuestIndex + "/" + AnnaRoseData.Quests.Length
                        + ", etap " + ap.RomanceStage + ", serca " + ap.Hearts + "/10, dni razem " + ap.DaysTogether
                        + ", zalotnik pokonany: " + (AnnaWorldSystem.downedSuitor ? "tak" : "nie"), Info);
                    break;

                case "reset":
                    ap.Initialize();
                    caller.Reply("Postep z Anna zresetowany.", Warn);
                    break;

                default:
                    caller.Reply(Usage, Warn);
                    break;
            }
        }

        private static void UnlockSpawn()
        {
            NPC.downedBoss1 = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        private static void FinishQuests(AnnaRosePlayer ap)
        {
            ap.MetAnna = true;
            ap.QuestIndex = AnnaRoseData.Quests.Length;
            ap.QuestAccepted = false;
            int needed = AnnaRoseData.LevelThresholds[3] - ap.FriendshipPoints;
            if (needed > 0)
                ap.AddPoints(needed);
        }

        private static void SetStage(Player player, AnnaRosePlayer ap, int stage)
        {
            if (stage >= 1)
            {
                FinishQuests(ap);
                ap.DaysTogether = Math.Max(ap.DaysTogether, 3);
            }

            ap.RomanceStage = stage;
            ap.MissedDays = 0;

            if (stage == 0)
                ap.Hearts = Math.Min(ap.Hearts, AnnaRomance.FriendCap);
            else if (stage == 1)
                ap.Hearts = Math.Max(ap.Hearts, AnnaRomance.FriendCap);
            else
                ap.Hearts = AnnaRomance.MaxHearts;

            if (stage == 2)
                ap.DaysEngaged = 1;
        }

        private static void GiveItems(Player player)
        {
            var src = player.GetSource_Misc("AnnaCommand");
            player.QuickSpawnItem(src, ModContent.ItemType<RoseBouquet>(), 5);
            player.QuickSpawnItem(src, ModContent.ItemType<EngagementRing>());
            player.QuickSpawnItem(src, ModContent.ItemType<WeddingBand>());
            player.QuickSpawnItem(src, ModContent.ItemType<RoseCharm>());
            player.QuickSpawnItem(src, ModContent.ItemType<RoseWand>());
            player.QuickSpawnItem(src, ModContent.ItemType<PinkRibbon>());
            player.QuickSpawnItem(src, ModContent.ItemType<HeartLocket>());
            player.QuickSpawnItem(src, ModContent.ItemType<RosyBathtub>());
            player.QuickSpawnItem(src, ModContent.ItemType<ThornedInvitation>(), 3);
            player.QuickSpawnItem(src, ModContent.ItemType<ThornShield>());
        }
    }
}
