using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using MichalJerzykMod.Common;
using MichalJerzykMod.Content.Buffs;
using MichalJerzykMod.Content.Items;

namespace MichalJerzykMod.Content.Tiles
{
    /// <summary>Rozowa wanna z Anna w srodku (animowana: para i babelki). Prawy klik = wspolna kapiel.</summary>
    public class RosyBathtubTile : ModTile
    {
        private static readonly Color Pink = new Color(255, 120, 190);
        private static uint lastMessageTick;

        // Komunikaty odmowy nie moga zasypywac czatu przy kazdym kliknieciu.
        private static void Say(string key)
        {
            if (Main.GameUpdateCount - lastMessageTick < 90u)
                return;
            lastMessageTick = Main.GameUpdateCount;
            Main.NewText(AnnaRoseData.Text(key), Pink);
        }

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;

            // 4 kafelki szerokosci x 3 wysokosci
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 18 };
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.Table, 4, 0);
            TileObjectData.addTile(Type);

            AnimationFrameHeight = 54; // 3 rzedy kafelkow + odstepy, 4 klatki animacji w arkuszu
            DustType = DustID.PinkTorch;
            AddMapEntry(new Color(255, 130, 190), Language.GetText("Mods.MichalJerzykMod.Tiles.RosyBathtubTile.MapEntry"));
        }

        public override void AnimateTile(ref int frameCounter, ref int frame)
        {
            frameCounter++;
            if (frameCounter >= 9)
            {
                frameCounter = 0;
                frame = (frame + 1) % 4;
            }
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.55f;
            g = 0.2f;
            b = 0.38f;
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<RosyBathtub>();
        }

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            AnnaRosePlayer ap = player.GetModPlayer<AnnaRosePlayer>();
            Vector2 center = new Vector2(i * 16 + 16, j * 16);

            // Wspolna kapiel wymaga zwiazku z Anna
            if (ap.RomanceStage < 1)
            {
                Say("Bath.TooEarly");
                return true;
            }

            if (ap.BathedToday)
            {
                Say("Bath.Already");
                return true;
            }

            ap.BathedToday = true;
            player.AddBuff(ModContent.BuffType<RosyBath>(), 60 * 60 * 20); // 20 minut
            player.Heal(player.statLifeMax2);
            player.statMana = player.statManaMax2;

            string key = ap.RomanceStage == 3
                ? "Bath.Married" + Main.rand.Next(1, 3)
                : "Bath.Enjoy" + Main.rand.Next(1, 4);
            Main.NewText(AnnaRoseData.Text(key), Pink);

            SoundEngine.PlaySound(SoundID.Splash, player.Center);
            for (int n = 0; n < 40; n++)
            {
                Dust d = Dust.NewDustDirect(center - new Vector2(28f, 16f), 56, 20, DustID.PinkTorch, 0f, -2f, 100, default, 1.3f);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-3.5f, -0.5f));
            }
            return true;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 64, 48, ModContent.ItemType<RosyBathtub>());
        }
    }
}
