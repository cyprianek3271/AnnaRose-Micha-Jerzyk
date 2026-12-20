using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MichalJerzykMod.Content.Buffs
{
    /// <summary>Mega buff po wspolnej kapieli z Anna (20 minut).</summary>
    public class RosyBath : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.lifeRegen += 10;
            player.statDefense += 8;
            player.statLifeMax2 += 40;
            player.statManaMax2 += 40;
            player.manaRegenBonus += 25;
            player.moveSpeed += 0.15f;
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Generic) += 0.12f;
            player.GetCritChance(DamageClass.Generic) += 8;

            // Wizualnie: rozowe banki unosza sie wokol gracza
            if (Main.rand.NextBool(6))
            {
                Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.PinkTorch, 0f, -1f, 120, default, 1.1f);
                d.noGravity = true;
                d.velocity = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(-1.6f, -0.5f));
            }
        }
    }
}
