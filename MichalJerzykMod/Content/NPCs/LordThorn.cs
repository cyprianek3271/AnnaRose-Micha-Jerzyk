using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using MichalJerzykMod.Common;
using MichalJerzykMod.Content.Items;
using MichalJerzykMod.Content.Projectiles;

namespace MichalJerzykMod.Content.NPCs
{
    /// <summary>
    /// Lord Ciern: odrzucony zalotnik Anny Rose. Lewitujacy arystokrata, zazdrosny o gracza.
    /// Ataki: wachlarz cierniowych platkow, szarza, deszcz cierni (faza 2, ponizej 50% zdrowia).
    /// </summary>
    [AutoloadBossHead]
    public class LordThorn : ModNPC
    {
        private const int Hover = 0;
        private const int Fan = 1;
        private const int Windup = 2;
        private const int Dash = 3;
        private const int Rain = 4;

        private static readonly Color SpeakColor = new Color(215, 45, 85);

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 52;
            NPC.height = 74;
            NPC.damage = 28;
            NPC.defense = 12;
            NPC.lifeMax = 3200;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.boss = true;
            NPC.npcSlots = 10f;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(gold: 5);
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.buffImmune[BuffID.Confused] = true;
            Music = MusicID.Boss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.8f * balance * bossAdjustment);
            NPC.damage = (int)(NPC.damage * 0.8f);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new FlavorTextBestiaryInfoElement("Mods.MichalJerzykMod.Bestiary.LordThorn")
            });
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 8)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= frameHeight * Main.npcFrameCount[Type])
                    NPC.frame.Y = 0;
            }
        }

        // ---------- Kwestie bossa ----------
        private static void Say(string key)
        {
            string full = "Mods.MichalJerzykMod.Boss.LordThorn." + key;
            if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(full), SpeakColor);
            else if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(full), SpeakColor);
        }

        // ---------- AI ----------
        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];

            // Gracz zginal: boss odlatuje
            if (!target.active || target.dead)
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(0f, -12f), 0.05f);
                NPC.EncourageDespawn(60);
                if (NPC.localAI[2] == 0f)
                {
                    NPC.localAI[2] = 1f;
                    Say("Win");
                }
                return;
            }

            if (NPC.localAI[1] == 0f)
            {
                NPC.localAI[1] = 1f;
                Say("Spawn");
            }

            bool phase2 = NPC.life < NPC.lifeMax * 0.5f;
            if (phase2 && NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                Say("Phase2");
            }

            Lighting.AddLight(NPC.Center, 0.7f, 0.1f, 0.25f);
            NPC.direction = target.Center.X >= NPC.Center.X ? 1 : -1;
            NPC.spriteDirection = NPC.direction;

            ref float state = ref NPC.ai[0];
            ref float timer = ref NPC.ai[1];
            ref float cycle = ref NPC.ai[2];
            timer++;

            switch ((int)state)
            {
                case Hover:
                {
                    float side = (cycle % 2f == 0f) ? 1f : -1f;
                    Vector2 desired = target.Center + new Vector2(side * 320f, -210f);
                    Vector2 move = desired - NPC.Center;
                    float speed = phase2 ? 11f : 8f;
                    NPC.velocity = Vector2.Lerp(NPC.velocity, move * 0.05f, 0.1f);
                    if (NPC.velocity.Length() > speed)
                        NPC.velocity = Vector2.Normalize(NPC.velocity) * speed;

                    if (timer >= (phase2 ? 45f : 75f))
                    {
                        int pick = (int)(cycle % 3f);
                        cycle++;
                        state = pick == 0 ? Fan : (pick == 1 ? Windup : (phase2 ? Rain : Fan));
                        timer = 0f;
                        NPC.netUpdate = true;
                    }
                    break;
                }

                case Fan:
                {
                    NPC.velocity *= 0.94f;
                    if (timer == 20f || (phase2 && timer == 45f))
                        FireFan(target, phase2 ? 5 : 3);
                    if (timer >= (phase2 ? 70f : 55f))
                    {
                        state = Hover;
                        timer = 0f;
                        NPC.netUpdate = true;
                    }
                    break;
                }

                case Windup:
                {
                    NPC.velocity *= 0.9f;
                    if (Main.rand.NextBool(2))
                    {
                        Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.RedTorch, 0f, 0f, 100, default, 1.3f);
                        d.noGravity = true;
                    }
                    if (timer >= 30f)
                    {
                        NPC.velocity = DirectionTo(target) * (phase2 ? 19f : 15f);
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                        state = Dash;
                        timer = 0f;
                        NPC.netUpdate = true;
                    }
                    break;
                }

                case Dash:
                {
                    Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.RedTorch, 0f, 0f, 100, default, 1.5f);
                    d.noGravity = true;
                    d.velocity *= 0.2f;
                    if (timer >= 26f)
                    {
                        NPC.velocity *= 0.4f;
                        state = Hover;
                        timer = 0f;
                        NPC.netUpdate = true;
                    }
                    break;
                }

                case Rain:
                {
                    Vector2 desired = target.Center + new Vector2(0f, -300f);
                    NPC.velocity = Vector2.Lerp(NPC.velocity, (desired - NPC.Center) * 0.04f, 0.1f);
                    if (timer % 7f == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        Vector2 pos = new Vector2(target.Center.X + Main.rand.NextFloat(-450f, 450f), target.Center.Y - 520f);
                        int dmg = NPC.GetAttackDamage_ForProjectiles(20f, 16f);
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, new Vector2(0f, 4f), ModContent.ProjectileType<ThornPetal>(), dmg, 0f, Main.myPlayer, 1f);
                    }
                    if (timer >= 140f)
                    {
                        state = Hover;
                        timer = 0f;
                        NPC.netUpdate = true;
                    }
                    break;
                }
            }
        }

        private Vector2 DirectionTo(Player target)
        {
            Vector2 diff = target.Center - NPC.Center;
            return diff.LengthSquared() < 1f ? Vector2.UnitX : Vector2.Normalize(diff);
        }

        private void FireFan(Player target, int count)
        {
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Vector2 dir = DirectionTo(target);
            int dmg = NPC.GetAttackDamage_ForProjectiles(20f, 16f);
            for (int i = 0; i < count; i++)
            {
                float offset = (i - (count - 1) / 2f) * 0.22f;
                Vector2 vel = dir.RotatedBy(offset) * 9f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel, ModContent.ProjectileType<ThornPetal>(), dmg, 0f, Main.myPlayer, 0f);
            }
        }

        // ---------- Smierc i lup ----------
        public override void OnKill()
        {
            AnnaWorldSystem.downedSuitor = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
            Say("Death");
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ThornShield>(), 1));
            npcLoot.Add(ItemDropRule.Common(ItemID.GoldCoin, 1, 3, 6));
            npcLoot.Add(ItemDropRule.Common(ItemID.HealingPotion, 1, 5, 10));
        }
    }
}
