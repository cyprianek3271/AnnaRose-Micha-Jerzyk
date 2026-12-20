using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MichalJerzykMod.Content.Projectiles;

namespace MichalJerzykMod.Content.Items
{
    public class RoseWand : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true; // rysuje rozdzke jak laske magiczna
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.damage = 16;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 5;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(gold: 3);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item8;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<RosePetal>();
            Item.shootSpeed = 9f;
        }
    }
}
