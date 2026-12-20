using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MichalJerzykMod.Common
{
    /// <summary>Dane swiata: czy zalotnik Anny zostal pokonany oraz licznik dni (do dziennych limitow).</summary>
    public class AnnaWorldSystem : ModSystem
    {
        public static bool downedSuitor;

        /// <summary>Ile razy w tym swiecie wstalo slonce. Dzieki temu limity dzienne dzialaja tez po wyjsciu z gry.</summary>
        public static int DayCounter;

        private static bool? previousDayTime;

        public override void OnWorldLoad()
        {
            downedSuitor = false;
            DayCounter = 0;
            previousDayTime = null;
        }

        public override void OnWorldUnload()
        {
            downedSuitor = false;
            DayCounter = 0;
            previousDayTime = null;
        }

        public override void PostUpdateTime()
        {
            bool now = Main.dayTime;
            if (previousDayTime.HasValue && !previousDayTime.Value && now)
                DayCounter++;
            previousDayTime = now;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (downedSuitor)
                tag["downedSuitor"] = true;
            tag["annaDayCounter"] = DayCounter;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedSuitor = tag.ContainsKey("downedSuitor");
            DayCounter = tag.ContainsKey("annaDayCounter") ? tag.GetInt("annaDayCounter") : 0;
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(downedSuitor);
            writer.Write(DayCounter);
        }

        public override void NetReceive(BinaryReader reader)
        {
            downedSuitor = reader.ReadBoolean();
            DayCounter = reader.ReadInt32();
        }
    }
}
