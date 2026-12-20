using System;
using System.Collections.Generic;
using System.Linq;
using SeldomDespArchipelago.Mappings;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace SeldomDespArchipelago.Mappings
{
    public abstract class Mappings
    {
        protected abstract Dictionary<string, int[]> ItemIdMaps { get; }
        private Dictionary<string, string> ItemToCategoryMap;

        protected Mappings()
        {
            BuildReverseAliasMap();
        }

        //list of relevant mapping subclasses (mappings for the loaded mods)
        private static Mappings[] allMappings;

        private static Mappings[] AllMappings
        {
            get
            {
                if (allMappings == null)
                {
                    var mappings = new List<Mappings>
                    {
                        new VanillaMappings()
                    };

                    if (ModLoader.TryGetMod("CalamityMod", out _))
                        mappings.Add(new CalamityMappings());

                    if (ModLoader.TryGetMod("FargowiltasSouls", out _))
                        mappings.Add(new FargoMappings());

                    allMappings = mappings.ToArray();
                }

                return allMappings;
            }
        }

        public static string CleanItemName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            return new string(name.Trim().Where(char.IsLetterOrDigit).ToArray());
        }

        // (terraria) item name -> (archipelago) item/item category name
        private void BuildReverseAliasMap()
        {
            ItemToCategoryMap = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var (category, itemIds) in ItemIdMaps)
            {
                foreach (int itemId in itemIds)
                {
                    if (ContentSamples.ItemsByType.TryGetValue(itemId, out Item item))
                    {
                        string cleaned = CleanItemName(item.Name);

                        if (!string.IsNullOrEmpty(cleaned))
                            ItemToCategoryMap[cleaned] = category;
                    }
                }
            }
        }

        public static bool TryGetCategory(string itemName, out string categoryName)
        {
            string cleaned = CleanItemName(itemName);

            foreach (var mapping in AllMappings)
            {
                if (mapping.ItemToCategoryMap.TryGetValue(cleaned, out categoryName))
                    return true;
            }

            categoryName = null;
            return false;
        }

        // Resolves a component or category name to a list of Terraria item IDs.
        public static List<int> ResolveItemIds(string componentOrCategory)
        {
            var ids = new HashSet<int>();

            foreach (var mapping in AllMappings)
                ids.UnionWith(mapping.ResolveLocalItemIds(componentOrCategory));

            return ids.ToList();
        }


        // component or category name item resolution helper method
        private List<int> ResolveLocalItemIds(string componentOrCategory)
        {
            string cleanedInput = CleanItemName(componentOrCategory);

            foreach (var (category, itemIds) in ItemIdMaps)
            {
                if (string.Equals(
                    CleanItemName(category),
                    cleanedInput,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return itemIds.Distinct().ToList();
                }
            }

            return new List<int>();
        }
    }
}