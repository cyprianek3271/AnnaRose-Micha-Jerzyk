using Terraria;
using Terraria.ModLoader;
using MichalJerzykMod.Content.Projectiles;

namespace MichalJerzykMod.Content.Buffs
{
    public class HeartSpiritBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.lightPet[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.buffTime[buffIndex] = 18000;

            int projType = ModContent.ProjectileType<HeartSpirit>();
            if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[projType] <= 0)
            {
                Projectile.NewProjectile(player.GetSource_Buff(buffIndex), player.Center, Microsoft.Xna.Framework.Vector2.Zero, projType, 0, 0f, player.whoAmI);
            }
        }
    }
}
