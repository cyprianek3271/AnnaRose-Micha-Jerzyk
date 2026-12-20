using Terraria;
using Terraria.ModLoader;
using MichalJerzykMod.Common;

namespace MichalJerzykMod.Content.Buffs
{
    /// <summary>Dziala, gdy gracz jest w zwiazku z Anna i znajduje sie w poblizu niej.</summary>
    public class LoversBond : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            AnnaRosePlayer ap = player.GetModPlayer<AnnaRosePlayer>();
            switch (ap.RomanceStage)
            {
                case 1: // zwiazek
                    player.lifeRegen += 1;
                    break;
                case 2: // zareczeni
                    player.lifeRegen += 2;
                    player.statDefense += 2;
                    break;
                case 3: // malzenstwo
                    player.lifeRegen += 3;
                    player.statDefense += 4;
                    player.GetDamage(DamageClass.Generic) += 0.05f;
                    break;
            }
        }
    }
}
