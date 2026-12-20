using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MichalJerzykMod.Content.Buffs;
using MichalJerzykMod.Content.Projectiles;

namespace MichalJerzykMod.Content.Items
{
    public class HeartLocket : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ModContent.ProjectileType<HeartSpirit>(), ModContent.BuffType<HeartSpiritBuff>());
            Item.width = 24;
            Item.height = 28;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 1);
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                player.AddBuff(Item.buffType, 3600);
            return true;
        }
    }
}
