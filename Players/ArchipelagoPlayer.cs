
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
        List<string> sentLocations = new();

        // Locations already queued from inventory checks.
        HashSet<string> queuedComponentChecks = new();

        public override void OnEnterWorld()
        {
            var archipelagoSystem = ModContent.GetInstance<ArchipelagoSystem>();
            var achievedWhileLoading = archipelagoSystem.GetAchieved();

            inWorld = true;
            queuedComponentChecks.Clear();
            sentLocations.Clear();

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

            string locationName = archipelagoSystem.GetComponentLocationName(item.type);

            Mod.Logger.Info($"[AP Check] Resolved location: {locationName}");

            if (string.IsNullOrEmpty(locationName))
                return;

            if (archipelagoSystem.Sent(locationName) || HasSentLocation(locationName))
            {
                queuedComponentChecks.Add(locationName);
                return;
            }



            if (queuedComponentChecks.Contains(locationName))
            {
                Mod.Logger.Info($"[AP Check] Location already queued: {locationName}");
                return;
            }

            Mod.Logger.Info($"[AP Check] Queueing location: {locationName}");
            queuedComponentChecks.Add(locationName);
            archipelagoSystem.QueueLocationClient(locationName);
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
            tag["apsentLocations"] = sentLocations;
            tag["apreceivedRewards"] = receivedRewards;
        }

        public override void LoadData(TagCompound tag)
        {
            if (Main.netMode == NetmodeID.Server) return;

            achievements = tag.ContainsKey("apachievements") ? tag.Get<TagCompound>("apachievements") : new();
            receivedRewards = tag.ContainsKey("apreceivedRewards") ? tag.Get<List<int>>("apreceivedRewards") : new();
            //sentLocations = tag.ContainsKey("apsentLocations") ? tag.Get<List<string>>("apsentLocations") : new();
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

        public void SentLocation(string location)
        {
            if (!string.IsNullOrEmpty(location) && !sentLocations.Contains(location))
                sentLocations.Add(location);
        }
        public bool HasSentLocation(string location) => sentLocations.Contains(location);

        public void ReplaceSentLocations(IEnumerable<string> locations)
        {
            sentLocations.Clear();
            queuedComponentChecks.Clear();
            if (locations == null) return;

            foreach (string loc in locations)
            {
                if (!string.IsNullOrEmpty(loc) && !sentLocations.Contains(loc))
                    sentLocations.Add(loc);
            }
        }
    }
}
