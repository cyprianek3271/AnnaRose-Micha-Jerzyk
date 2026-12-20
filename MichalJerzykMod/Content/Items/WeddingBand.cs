using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MichalJerzykMod.Content.Items
{
    public class WeddingBand : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(gold: 8);
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 4;
            player.lifeRegen += 3;
            player.GetDamage(DamageClass.Generic) += 0.08f;
        }
    }
}
