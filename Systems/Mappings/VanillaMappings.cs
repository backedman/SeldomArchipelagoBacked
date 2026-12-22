using System.Collections.Generic;
using Terraria.ID;

namespace SeldomDespArchipelago.Mappings
{
    public class VanillaMappings : Mappings
    {
        protected override Dictionary<string, int[]> ItemIdMaps =>
            new()
            {
                { "Copper Shortsword", new int[] { ItemID.CopperShortsword } },
                { "Lifeform Analyzer", new int[] { ItemID.LifeformAnalyzer } },
                { "DPS Meter", new int[] { ItemID.DPSMeter } },
                { "Stopwatch", new int[] { ItemID.Stopwatch } },
                { "Radar", new int[] { ItemID.Radar } },
                { "Enchanted Sword", new int[] { ItemID.EnchantedSword } },
                { "Fisherman's Pocket Guide", new int[] { ItemID.FishermansGuide } },
                { "Weather Radio", new int[] { ItemID.WeatherRadio } },
                { "Sextant", new int[] { ItemID.Sextant } },
                { "Starfury", new int[] { ItemID.Starfury } },
                { "Depth Meter", new int[] { ItemID.DepthMeter } },
                { "Compass", new int[] { ItemID.Compass } },
                { "Magic Mirror", new int[] { ItemID.MagicMirror, ItemID.IceMirror} },
                { "Gold Watch", new int[] { ItemID.GoldWatch, ItemID.PlatinumWatch } },
                { "Metal Detector", new int[] { ItemID.MetalDetector } },
                { "Obsidian Skull", new int[] { ItemID.ObsidianSkull } },
                { "Evil Sword", new int[] { ItemID.LightsBane, ItemID.BloodButcherer } },
                { "Blade of Grass", new int[] { ItemID.BladeofGrass } },
                { "Bezoar", new int[] { ItemID.Bezoar } },
                { "Fiery Greatsword", new int[] { ItemID.FieryGreatsword } },
                { "GPS", new int[] { ItemID.GPS } },
                { "Goblin Tech", new int[] { ItemID.GoblinTech } },
                { "Fish Finder", new int[] { ItemID.FishFinder } },
                { "Bee Keeper", new int[] { ItemID.BeeKeeper } },
                { "Tally Counter", new int[] { ItemID.TallyCounter } },
                { "PDA", new int[] { ItemID.PDA } },
                { "Muramasa", new int[] { ItemID.Muramasa } },
                { "Cobalt Shield", new int[] { ItemID.CobaltShield } },
                { "Obsidian Shield", new int[] { ItemID.ObsidianShield } },
                { "Night's Edge", new int[] { ItemID.NightsEdge } },
                { "Fast Clock", new int[] { ItemID.FastClock } },
                { "Armor Polish", new int[] { ItemID.ArmorPolish } },
                { "Adhesive Bandage", new int[] { ItemID.AdhesiveBandage } },
                { "Medicated Bandage", new int[] { ItemID.MedicatedBandage } },
                { "Megaphone", new int[] { ItemID.Megaphone } },
                { "Pocket Mirror", new int[] { ItemID.PocketMirror } },
                { "Trifold Map", new int[] { ItemID.TrifoldMap } },
                { "The Plan", new int[] { ItemID.ThePlan } },
                { "Blindfold", new int[] { ItemID.Blindfold } },
                { "Reflective Shades", new int[] { ItemID.ReflectiveShades } },
                { "Vitamins", new int[] { ItemID.Vitamins } },
                { "Armor Bracing", new int[] { ItemID.ArmorBracing } },
                { "Nazar", new int[] { ItemID.Nazar } },
                { "Countercurse Mantra", new int[] { ItemID.CountercurseMantra } },
                { "Ankh Charm", new int[] { ItemID.AnkhCharm } },
                { "Excalibur", new int[] { ItemID.Excalibur } },
                { "True Night's Edge", new int[] { ItemID.TrueNightsEdge } },
                { "True Excalibur", new int[] { ItemID.TrueExcalibur } },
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