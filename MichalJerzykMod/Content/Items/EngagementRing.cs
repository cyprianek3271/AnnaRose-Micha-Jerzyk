using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MichalJerzykMod.Content.Items
{
    public class EngagementRing : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 5);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GoldBar, 4)
                .AddIngredient(ItemID.Diamond, 1)
                .AddIngredient(ItemID.PinkGel, 2)
                .AddTile(TileID.Anvils)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.PlatinumBar, 4)
                .AddIngredient(ItemID.Diamond, 1)
                .AddIngredient(ItemID.PinkGel, 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
