using Terraria;
using Terraria.ModLoader;

namespace MichalJerzykMod.Content.Buffs
{
    public class RosyMood : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.lifeRegen += 3;
            player.moveSpeed += 0.10f;
            player.GetDamage(DamageClass.Generic) += 0.05f;
        }
    }
}
