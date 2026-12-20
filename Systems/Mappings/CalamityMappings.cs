using System.Collections.Generic;
using CalamityMod;
using CalamityMod.Events;
using CalamityMod.Items.Accessories;
using CalamityMod.Items.Fishing.AstralCatches;
using CalamityMod.NPCs;
using CalamityMod.Tiles.Ores;
using CalamityMod.Items.Materials;
using Terraria.ModLoader;

namespace SeldomDespArchipelago.Mappings
{
    public class CalamityMappings : Mappings
    {
        protected override Dictionary<string, int[]> ItemIdMaps =>
            new()
            {
                // Calamity mappings
                { "Living Shard", new int[] { ModContent.ItemType<LivingShard>() } },

            };
    }
}