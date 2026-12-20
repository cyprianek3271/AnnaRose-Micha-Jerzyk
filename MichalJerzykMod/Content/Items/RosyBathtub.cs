using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MichalJerzykMod.Content.Tiles;

namespace MichalJerzykMod.Content.Items
{
    public class RosyBathtub : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<RosyBathtubTile>(), 0);
            Item.width = 32;
            Item.height = 28;
            Item.maxStack = 99;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.buyPrice(gold: 5);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Bathtub, 1)
                .AddIngredient(ItemID.PinkGel, 20)
                .AddIngredient(ItemID.Daybloom, 3)
                .AddIngredient(ItemID.BottledWater, 1)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
