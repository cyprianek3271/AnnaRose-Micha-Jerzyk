using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace MichalJerzykMod.Content.Projectiles
{
    /// <summary>Platek roz: lekko naprowadza sie na najblizszego wroga.</summary>
    public class RosePetal : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 100;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.6f, 0.2f, 0.4f);
            Projectile.rotation += 0.35f * (Projectile.velocity.X >= 0f ? 1f : -1f);

            // Naprowadzanie
            float maxRange = 320f;
            NPC target = null;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (!n.CanBeChasedBy(Projectile))
                    continue;
                float dist = Vector2.Distance(Projectile.Center, n.Center);
                if (dist < maxRange)
                {
                    maxRange = dist;
                    target = n;
                }
            }

            if (target != null)
            {
                float speed = Projectile.velocity.Length();
                if (speed < 1f)
                    speed = 8f;
                Vector2 desired = Vector2.Normalize(target.Center - Projectile.Center) * speed;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.08f);
            }

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkTorch, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
                d.velocity *= 0.3f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 origin = tex.Size() / 2f;
            for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                    continue;
                float t = 1f - i / (float)Projectile.oldPos.Length;
                Vector2 pos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                Main.EntitySpriteDraw(tex, pos, null, new Color(255, 150, 200, 0) * (t * 0.6f), Projectile.oldRot[i], origin, Projectile.scale * t, SpriteEffects.None, 0);
            }
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkTorch, 0f, 0f, 100, default, 1.2f);
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(3f, 3f);
            }
        }
    }
}
