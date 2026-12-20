using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MichalJerzykMod.Content.Items
{
    public class PinkRibbon : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(silver: 50);
            Item.accessory = true;
            Item.vanity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Silk, 5)
                .AddIngredient(ItemID.PinkGel, 1)
                .AddTile(TileID.Loom)
                .Register();
        }
    }
}
