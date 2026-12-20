using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MichalJerzykMod.Content.Buffs;

namespace MichalJerzykMod.Content.Projectiles
{
    /// <summary>Swiecacy duszek-serce: pet podazajacy za graczem.</summary>
    public class HeartSpirit : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 1;
            Main.projPet[Type] = true;
            ProjectileID.Sets.LightPet[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.timeLeft *= 5;
        }

        public override bool PreAI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active)
            {
                Projectile.Kill();
                return false;
            }
            if (!owner.dead && owner.HasBuff(ModContent.BuffType<HeartSpiritBuff>()))
                Projectile.timeLeft = 2;
            return true;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            float bob = (float)System.Math.Sin(Main.GameUpdateCount * 0.07f) * 6f;
            Vector2 target = owner.Center + new Vector2(-owner.direction * 44f, -50f + bob);
            Vector2 diff = target - Projectile.Center;

            if (diff.Length() > 900f)
            {
                Projectile.Center = target;
                Projectile.velocity = Vector2.Zero;
            }
            else
            {
                Projectile.velocity = diff * 0.08f;
                if (Projectile.velocity.Length() > 12f)
                    Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 12f;
            }

            Projectile.rotation = Projectile.velocity.X * 0.04f;
            Projectile.spriteDirection = 1;

            Lighting.AddLight(Projectile.Center, 0.95f, 0.38f, 0.65f);

            if (Main.rand.NextBool(18))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkTorch, 0f, -0.6f, 120, default, 0.9f);
                d.noGravity = true;
                d.velocity *= 0.4f;
            }
        }
    }
}
