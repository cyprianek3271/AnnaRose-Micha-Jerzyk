using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MichalJerzykMod.Content.Buffs;

namespace MichalJerzykMod.Content.Items
{
    public class RoseBouquet : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 30;
            Item.maxStack = 30;
            Item.consumable = true;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useTime = 17;
            Item.useAnimation = 17;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;
            Item.buffType = ModContent.BuffType<RosyMood>();
            Item.buffTime = 60 * 60 * 5; // 5 minut
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(silver: 10);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Daybloom, 3)
                .AddIngredient(ItemID.PinkGel, 2)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
