
using ReLogic.Utilities;
using SeldomDespArchipelago.NPCs;
using SeldomDespArchipelago.Systems;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Achievements;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Achievements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace SeldomDespArchipelago.Players
{
    public class ArchipelagoPlayer : ModPlayer
    {
        // We save and load achievement data to the player. This means achievement progress is
        // tracked per-player.
        TagCompound achievements = new();
        bool inWorld = false;
        // List of rewards the player has received. If the player hasn't received a reward that has
        // been sent out (because they weren't in-game at the time), it's free in the collection
        // shop.
        List<int> receivedRewards = new();

        // Locations already queued from inventory checks.
        HashSet<string> queuedComponentChecks = new();

        // Archipelago confetti animation state.
        int archipelagoConfettiTimer = 0;

        // Points forming a stylized cluster of islands.
        static readonly Vector2[] archipelagoLogoPoints =
        {
            new Vector2(-15, -12),
            new Vector2(-10, -16),
            new Vector2(-5, -14),
            new Vector2(-2, -9),
            new Vector2(3, -13),
            new Vector2(8, -11),
            new Vector2(13, -7),
            new Vector2(10, -2),
            new Vector2(5, 0),
            new Vector2(0, -3),
            new Vector2(-5, 1),
            new Vector2(-10, -2),
            new Vector2(-15, -7),

            new Vector2(-19, 3),
            new Vector2(-15, 7),
            new Vector2(-10, 5),
            new Vector2(-7, 9),
            new Vector2(-11, 14),
            new Vector2(-17, 13),

            new Vector2(0, 7),
            new Vector2(5, 5),
            new Vector2(10, 8),
            new Vector2(14, 5),
            new Vector2(18, 9),
            new Vector2(14, 14),
            new Vector2(8, 13),
            new Vector2(3, 15),
            new Vector2(-2, 12),

            new Vector2(19, -10),
            new Vector2(23, -7),
            new Vector2(22, -2),
            new Vector2(18, -4),

            new Vector2(-24, -5),
            new Vector2(-22, -10),
            new Vector2(-19, -8),

            new Vector2(0, -20),
            new Vector2(5, -23),
            new Vector2(9, -19)
        };

        public override void OnEnterWorld()
        {
            var archipelagoSystem = ModContent.GetInstance<ArchipelagoSystem>();
            var achievedWhileLoading = archipelagoSystem.GetAchieved();

            inWorld = true;
            queuedComponentChecks.Clear();
            archipelagoConfettiTimer = 0;

            var achievements = (Dictionary<string, Achievement>)typeof(AchievementManager).GetField("_achievements", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Main.Achievements);

            foreach (var achievement in achievements)
            {
                if (achievedWhileLoading.Contains(achievement.Value.Name)) continue;

                achievement.Value.ClearProgress();

                var conditions = (Dictionary<string, AchievementCondition>)typeof(Achievement).GetField("_conditions", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(achievement.Value);
                var serConditions = this.achievements.Get<TagCompound>(achievement.Key);

                foreach (var condition in conditions)
                {
                    var serCondition = serConditions.Get<TagCompound>(condition.Key);
                    if (condition.Value is CustomIntCondition intCondition) intCondition.Value = serCondition.Get<int>("int");
                    if (condition.Value is CustomFloatCondition floatCondition) floatCondition.Value = serCondition.Get<float>("float");
                    if (serCondition.Get<bool>("completed"))
                    {
                        condition.Value.Complete();
                    }
                }
            }
            SoundEngine.StopTrackedSounds();

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var mod = ModContent.GetInstance<SeldomArchipelago>();

                if (mod == null) return;

                var packet = mod.GetPacket();
                packet.Write("");
                packet.Send();

                return;
            }

            ArchipelagoSystem.Chat(archipelagoSystem.TextStatus(), Player.whoAmI);
        }

        public override void PostUpdate()
        {
            if (!inWorld || Main.netMode == NetmodeID.Server || Main.gameMenu)
                return;

            // Update the Archipelago confetti animation.
            if (archipelagoConfettiTimer > 0)
            {
                if (archipelagoConfettiTimer > 10)
                {
                    SpawnArchipelagoLogo();
                }
                else if (archipelagoConfettiTimer == 10)
                {
                    BurstArchipelagoConfetti();
                }

                archipelagoConfettiTimer--;
            }

        }

        public void TryQueueComponentCheck(Item item, bool showNotification)
        {
            Mod.Logger.Info(
                $"[AP Check] TryQueueComponentCheck called. " +
                $"Item: {(item == null ? "null" : item.Name)}, " +
                $"ShowNotification: {showNotification}");

            if (!inWorld || item == null || item.IsAir)
            {
                Mod.Logger.Info("[AP Check] Ignored: player not in world or item is invalid.");
                return;
            }

            var archipelagoSystem = ModContent.GetInstance<ArchipelagoSystem>();

            if (!archipelagoSystem.IsRandomizedComponentItem(item.type))
            {
                Mod.Logger.Info($"[AP Check] Ignored: {item.Name} (ID {item.type}) is not randomized.");
                return;
            }

            string locationName = archipelagoSystem.GetComponentLocationName(item.type);

            if (string.IsNullOrEmpty(locationName))
            {
                Mod.Logger.Warn($"[AP Check] Could not resolve location for {item.Name}.");
                return;
            }

            Mod.Logger.Info($"[AP Check] Resolved location: {locationName}");

            if (archipelagoSystem.Sent(locationName))
            {
                Mod.Logger.Info($"[AP Check] Location already sent: {locationName}");
                queuedComponentChecks.Add(locationName);
                return;
            }

            if (queuedComponentChecks.Contains(locationName))
            {
                Mod.Logger.Info($"[AP Check] Location already queued: {locationName}");
                return;
            }

            Mod.Logger.Info($"[AP Check] Queueing location: {locationName}");

            // Start the visual effect immediately after the queue log.
            // This is deliberately before QueueLocationClient().
            Mod.Logger.Info($"[AP Check] Starting Archipelago celebration for {item.Name}.");

            Main.NewText(
                $"[i:{item.type}] {item.Name}  [Archipelago Check]",
                new Color(100, 220, 255));

            archipelagoConfettiTimer = 35;

            Mod.Logger.Info("[AP Check] Archipelago notification displayed and logo animation started.");

            // Queue the location after starting the visual effect.
            queuedComponentChecks.Add(locationName);
            archipelagoSystem.QueueLocationClient(locationName);

            Mod.Logger.Info($"[AP Check] QueueLocationClient called for {locationName}.");
        }

        private static readonly Color[] ArchipelagoColors =
        {
            new Color(80, 220, 255),   // Cyan
            new Color(255, 100, 210),  // Pink
            new Color(170, 100, 255),  // Purple
            new Color(255, 210, 90)    // Gold
        };

        private void SpawnArchipelagoLogo()
        {
            Vector2 center = Player.Center + new Vector2(0f, -45f);

            for (int i = 0; i < archipelagoLogoPoints.Length; i++)
            {
                Vector2 position = center + archipelagoLogoPoints[i] * 2f;

                Dust dust = Dust.NewDustPerfect(
                    position,
                    DustID.MagicMirror,
                    Vector2.Zero,
                    0,
                    ArchipelagoColors[i % ArchipelagoColors.Length],
                    1.8f);

                dust.noGravity = true;
                dust.fadeIn = 1.5f;
            }
        }

        private void BurstArchipelagoConfetti()
        {
            Vector2 center = Player.Center + new Vector2(0f, -45f);

            Mod.Logger.Info("[AP Check] Bursting Archipelago logo into magic particles.");

            // Burst particles outward from the logo silhouette.
            foreach (Vector2 point in archipelagoLogoPoints)
            {
                Vector2 position = center + point * 2f;

                for (int i = 0; i < 3; i++)
                {
                    Vector2 velocity = Main.rand.NextVector2Circular(8f, 8f);

                    Dust dust = Dust.NewDustPerfect(
                        position,
                        DustID.MagicMirror,
                        velocity,
                        0,
                        ArchipelagoColors[Main.rand.Next(ArchipelagoColors.Length)],
                        Main.rand.NextFloat(1.8f, 3f));

                    dust.noGravity = true;
                    dust.fadeIn = 1.5f;
                }
            }

            // Add extra sparkles radiating from the center.
            for (int i = 0; i < 45; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(9f, 9f);

                Dust dust = Dust.NewDustPerfect(
                    center,
                    DustID.MagicMirror,
                    velocity,
                    0,
                    ArchipelagoColors[Main.rand.Next(ArchipelagoColors.Length)],
                    Main.rand.NextFloat(2f, 3.5f));

                dust.noGravity = true;
                dust.fadeIn = 1.5f;
            }

            Mod.Logger.Info("[AP Check] Magic Mirror particle burst spawned.");
        }
        public override void SaveData(TagCompound tag)
        {
            if (Main.netMode == NetmodeID.Server) return;

            var achievements = (Dictionary<string, Achievement>)typeof(AchievementManager).GetField("_achievements", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Main.Achievements);
            var serAchievements = new TagCompound();

            foreach (var achievement in achievements)
            {
                if (!inWorld) achievement.Value.ClearProgress();

                var conditions = (Dictionary<string, AchievementCondition>)typeof(Achievement).GetField("_conditions", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(achievement.Value);
                var serConditions = new TagCompound();

                foreach (var condition in conditions)
                {
                    var serCondition = new TagCompound();
                    serCondition["completed"] = condition.Value.IsCompleted;
                    if (condition.Value is CustomIntCondition intCondition) serCondition["int"] = intCondition.Value;
                    if (condition.Value is CustomFloatCondition floatCondition) serCondition["float"] = floatCondition.Value;

                    serConditions[condition.Key] = serCondition;
                }

                serAchievements[achievement.Key] = serConditions;
            }

            tag["apachievements"] = serAchievements;
            tag["apreceivedRewards"] = receivedRewards;
        }

        public override void LoadData(TagCompound tag)
        {
            if (Main.netMode == NetmodeID.Server) return;

            achievements = tag.ContainsKey("apachievements") ? tag.Get<TagCompound>("apachievements") : new();
            receivedRewards = tag.ContainsKey("apreceivedRewards") ? tag.Get<List<int>>("apreceivedRewards") : new();
        }

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            if (damageSource.SourceCustomReason != null && damageSource.SourceCustomReason.StartsWith("[DeathLink]")) return;
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                ModContent.GetInstance<ArchipelagoSystem>().TriggerDeathlink(damageSource.GetDeathText(Player.name).ToString(), Main.myPlayer);
                return;
            }
            else if (Main.netMode == NetmodeID.Server) return;

            var packet = ModContent.GetInstance<SeldomArchipelago>().GetPacket();
            packet.Write($"deathlink{damageSource.GetDeathText(Player.name)}");
            packet.Send();
        }

        public override void PostBuyItem(NPC vendor, Item[] shopInventory, Item item)
        {
            if (vendor.type == ModContent.NPCType<CollectionNPC>() && !receivedRewards.Contains(item.type)) receivedRewards.Add(item.type);
        }

        public void ReceivedReward(int item) => receivedRewards.Add(item);
        public bool HasReceivedReward(int item) => receivedRewards.Contains(item);
    }
}
