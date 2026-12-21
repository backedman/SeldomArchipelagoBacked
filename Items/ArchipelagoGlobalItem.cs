
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SeldomDespArchipelago.Players;
using SeldomDespArchipelago.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SeldomDespArchipelago.Items
{
    public class ArchipelagoGlobalItem : GlobalItem
    {
        private static Asset<Texture2D> indicatorTexture;
        private static readonly HashSet<int> grantedUseStyleItemTypes = new();

        public override void Load()
        {
            if (Main.dedServ)
                return;

            indicatorTexture = ModContent.Request<Texture2D>(
                "SeldomDespArchipelago/Items/ArchipelagoIndicator");
        }
        public override void Unload()
        {
            indicatorTexture = null;
        }

        public override void SetDefaults(Item item)
        {
            var archipelagoSystem = ModContent.GetInstance<ArchipelagoSystem>();

            // if item is a component with no use style, give it one to allow location sending
            if (archipelagoSystem.IsRandomizedComponentItem(item.type))
            {
                if (item.useStyle == ItemUseStyleID.None)
                {
                    item.useStyle = ItemUseStyleID.HoldUp;
                    item.useTime = 60;
                    item.useAnimation = 60;
                    item.autoReuse = false;
                    grantedUseStyleItemTypes.Add(item.type);
                }
            }
        }

        public override bool CanUseItem(Item item, Player player)
        {
            if (!grantedUseStyleItemTypes.Contains(item.type))
                return base.CanUseItem(item, player);

            var archipelagoSystem = ModContent.GetInstance<ArchipelagoSystem>();
            string locationName = archipelagoSystem.GetComponentLocationName(item.type);

            if (string.IsNullOrEmpty(locationName))
                return base.CanUseItem(item, player);

            bool alreadySent =
                archipelagoSystem.Sent(locationName) ||
                player.GetModPlayer<ArchipelagoPlayer>().HasSentLocation(locationName);

            // Once server-confirmed sent, block further component "use" actions.
            if (alreadySent)
                return false;

            return base.CanUseItem(item, player);
        }

        public override bool? UseItem(Item item, Player player)
        {
            // Only process the local player's left-click item usage.
            if (Main.netMode == NetmodeID.Server ||
                player.whoAmI != Main.myPlayer ||
                player.altFunctionUse != 0)
            {
                return null;
            }

            var archipelagoSystem = ModContent.GetInstance<ArchipelagoSystem>();

            if (archipelagoSystem.IsRandomizedComponentItem(item.type))
            {
                // Attempt to queue a location check for the component.
                player.GetModPlayer<ArchipelagoPlayer>()
                    .TryQueueComponentCheck(item);
            }

            return null;
        }

        // Draw archipelago indicator on unsent component items in inventory
        public override void PostDrawInInventory(
            Item item,
            SpriteBatch spriteBatch,
            Vector2 position,
            Rectangle frame,
            Color drawColor,
            Color itemColor,
            Vector2 origin,
            float scale)
        {
            if (item == null || item.IsAir || indicatorTexture == null)
                return;

            var archipelagoSystem = ModContent.GetInstance<ArchipelagoSystem>();

            if (!archipelagoSystem.IsRandomizedComponentItem(item.type))
                return;

            string locationName = archipelagoSystem.GetComponentLocationName(item.type);

            if (string.IsNullOrEmpty(locationName) ||
                archipelagoSystem.Sent(locationName) ||
                Main.LocalPlayer.GetModPlayer<ArchipelagoPlayer>().HasSentLocation(locationName))
                return;

            Texture2D texture = indicatorTexture.Value;

            // Draw a small Archipelago badge in the top-right corner.
            float indicatorSize = 22f * scale;
            float indicatorScale = indicatorSize /
                System.Math.Max(texture.Width, texture.Height);

            Vector2 indicatorPosition = position + new Vector2(
                frame.Width * scale * 0.4f,
                frame.Height * scale * 0.4f);

            spriteBatch.Draw(
                texture,
                indicatorPosition,
                null,
                Color.White,
                0f,
                texture.Size() / 2f,
                indicatorScale,
                SpriteEffects.None,
                0f);
        }

        // Add tooltip for unsent component items in inventory
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item == null || item.IsAir)
                return;

            var archipelagoSystem = ModContent.GetInstance<ArchipelagoSystem>();

            if (!archipelagoSystem.IsRandomizedComponentItem(item.type))
                return;

            string locationName = archipelagoSystem.GetComponentLocationName(item.type);

            if (string.IsNullOrEmpty(locationName) ||
                archipelagoSystem.Sent(locationName) ||
                Main.LocalPlayer.GetModPlayer<ArchipelagoPlayer>().HasSentLocation(locationName))
                return;

            tooltips.Add(new TooltipLine(Mod, "ArchipelagoCheck", "[Archipelago] This item is a location check. Use it to send the check to the Archipelago server.")
            {
                OverrideColor = new Color(100, 220, 255)
            });
        }
    }
}
