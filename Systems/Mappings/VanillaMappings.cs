using System.Collections.Generic;
using Terraria.ID;

namespace SeldomDespArchipelago.Mappings
{
    public class VanillaMappings : Mappings
    {
        protected override Dictionary<string, int[]> ItemIdMaps =>
            new()
            {
                { "Evil Sword", new int[] { ItemID.LightsBane, ItemID.BloodButcherer } },
                { "Bee Keeper", new int[] {ItemID.BeeKeeper} },
                { "Night's Edge", new int[] { ItemID.NightsEdge } },
                { "Fiery Greatsword", new int[] { ItemID.FieryGreatsword } },
                { "Muramasa", new int[] { ItemID.Muramasa } },
                { "Blade of Grass", new int[] { ItemID.BladeofGrass } },
                { "True Excalibur", new int[] { ItemID.TrueExcalibur } },
                { "True Night's Edge", new int[] { ItemID.TrueNightsEdge } },
                { "Excalibur", new int[] { ItemID.Excalibur } },
                { "Seedler", new int[] { ItemID.Seedler } },
                { "Broken Hero Sword", new int[] { ItemID.BrokenHeroSword } },
                { "Terra Blade", new int[] { ItemID.TerraBlade } },
                { "Influx Waver", new int[] { ItemID.InfluxWaver } },
                { "The Horseman's Blade", new int[] { ItemID.TheHorsemansBlade } },
                { "Meowmere", new int[] { ItemID.Meowmere } },
                { "Star Wrath", new int[] { ItemID.StarWrath } }
            };
    }
}