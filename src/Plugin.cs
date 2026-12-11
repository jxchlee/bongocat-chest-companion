using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using BepInEx;
using BepInEx.Configuration;
using BongoCat;
using HarmonyLib;
using UnityEngine;

namespace BongoAutoClaim
{
    [BepInPlugin(Id, "BongoCat Chest Companion", "1.1.2")]
    [BepInProcess("BongoCat.exe")]
    public sealed class Plugin : BaseUnityPlugin
    {
        internal const string Id = "local.bongocat.autoclaim";
        private const string SupportedHash = "9050f3d5be155ac99996b1f4509a090bfbb019555416bf074b409addd2cc4bbd";
        private static Plugin instance;
        private ConfigEntry<bool> autoEnabled;
        private ConfigEntry<bool> emotes;
        private Harmony harmony;
        private FieldInfo shopItemField, openingField, waitingField;
        private float nextCheck, nextAttempt;
        private float nextStatus;
        private bool? lastEnabled;
        private ShopItem pending;
        private float pendingSince;
        private bool timeoutReported;
        private int spentBefore = -1;
        private string pendingChestType;

        private static int ReadCounter(string name)
        {
            var pets = Pets.Instance;
            if (pets == null) return -1;
            var field = typeof(Pets).GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            return field == null ? -1 : (int)field.GetValue(pets);
        }

        private void Awake()
        {
            autoEnabled = Config.Bind("General", "Enabled", true, "Automatically claim the normal chest when the game allows it. Reloaded every 5 seconds.");
            emotes = Config.Bind("General", "ClaimEmoteChest", true, "Also claim the right-hand emote chest for 1,000 counts when the game allows it.");
            // Only enable the exact assembly whose normal purchase path was inspected.
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(typeof(Shop).Assembly.Location))
            {
                var hash = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
                if (hash != SupportedHash)
                {
                    Logger.LogError("Unsupported game build; auto claim disabled. Assembly SHA256=" + hash);
                    return;
                }
            }
            shopItemField = AccessTools.Field(typeof(Shop), "_shopItem");
            openingField = AccessTools.Field(typeof(Shop), "_openingChest");
            waitingField = AccessTools.Field(typeof(ShopItem), "_waitingForServer");
            if (shopItemField == null || openingField == null || waitingField == null)
            {
                Logger.LogError("Required game fields unavailable; auto claim disabled.");
                return;
            }
            instance = this;
            harmony = new Harmony(Id);
            harmony.PatchAll(typeof(Plugin).Assembly);
            Logger.LogInfo("Loaded. Normal chest enabled=" + autoEnabled.Value + "; emote=" + emotes.Value + ". Config changes apply within 5 seconds.");
        }

        private void Update()
        {
            if (instance != this || Time.realtimeSinceStartup < nextCheck) return;
            nextCheck = Time.realtimeSinceStartup + 5f;
            try
            {
                Config.Reload();
                if (lastEnabled != autoEnabled.Value)
                {
                    lastEnabled = autoEnabled.Value;
                    Logger.LogInfo("Auto claim enabled=" + autoEnabled.Value);
                }
                if (Time.realtimeSinceStartup >= nextStatus && Shop.NormalShop != null)
                {
                    nextStatus = Time.realtimeSinceStartup + 60f;
                    ReportStatus("Normal", Shop.NormalShop);
                    ReportStatus("Emote", Shop.EmoteShop);
                }
                if (pending != null)
                {
                    if (!timeoutReported && Time.realtimeSinceStartup - pendingSince > 120f)
                    {
                        timeoutReported = true;
                        Logger.LogWarning("Still waiting for the game's purchase callback. No further requests will be made until it completes or the game restarts.");
                    }
                    return;
                }
                if (!autoEnabled.Value || Time.realtimeSinceStartup < nextAttempt) return;
                if (TryClaim(Shop.NormalShop)) return;
                if (emotes.Value) TryClaim(Shop.EmoteShop);
            }
            catch (Exception ex)
            {
                nextAttempt = Time.realtimeSinceStartup + 60f;
                Logger.LogError("Auto claim check failed: " + ex);
            }
        }

        private void ReportStatus(string label, Shop shop)
        {
            if (shop == null) return;
            var item = (ShopItem)shopItemField.GetValue(shop);
            Logger.LogInfo(label + " chest status: secondsLeft=" + shop.StockRefreshTimeLeft +
                ", ready=" + shop.ChestIsReady + ", canGet=" + shop.CanGetChest +
                ", price=" + (item == null ? -1 : item.Price) + ", pending=" + (pending != null) +
                ", countsGained=" + ReadCounter("_currentGained") + ", countsSpent=" + ReadCounter("_totalSpent") +
                ", countsReserved=" + ReadCounter("Reserved"));
        }

        private bool TryClaim(Shop shop)
        {
            if (shop == null || !shop.isActiveAndEnabled || !shop.ChestIsReady ||
                shop.StockRefreshTimeLeft > 0 || (bool)openingField.GetValue(shop)) return false;
            var item = (ShopItem)shopItemField.GetValue(shop);
            // The original click handler checks activeSelf. A hidden visual parent
            // must not prevent the same normal purchase path from running.
            if (item == null || !item.gameObject.activeSelf ||
                item.Price != 1000 || (bool)waitingField.GetValue(item) || !shop.CanGetChest) return false;
            pending = item;
            pendingChestType = shop.ChestType.ToString();
            pendingSince = Time.realtimeSinceStartup;
            timeoutReported = false;
            spentBefore = ReadCounter("_totalSpent");
            nextAttempt = Time.realtimeSinceStartup + 60f;
            Logger.LogInfo("Requesting normal game purchase: " + shop.ChestType + ", price=" + item.Price);
            try { shop.OnClick(); }
            catch { pending = null; throw; }
            return true;
        }

        private void OnResult(ShopItem item, int itemId, bool chargePets)
        {
            if (pending != item) return;
            pending = null;
            // A completed purchase releases the other ready button immediately;
            // failures retain a one-minute backoff.
            nextAttempt = Time.realtimeSinceStartup + (itemId == -1 ? 60f : 0f);
            Logger.LogInfo(itemId == -1
                ? "Game reported purchase failure. Waiting for the game's cooldown."
                : "Game reported purchase success: itemId=" + itemId + ", chargeCounts=" + chargePets +
                    ", totalSpentBefore=" + spentBefore + ", totalSpentAfter=" + ReadCounter("_totalSpent") +
                    ", spentDelta=" + (spentBefore < 0 ? -1 : ReadCounter("_totalSpent") - spentBefore) +
                    ", chest=" + pendingChestType);
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
            harmony?.UnpatchSelf();
        }

        [HarmonyPatch(typeof(ShopItem), nameof(ShopItem.Callback))]
        private static class PurchaseResult
        {
            private static void Postfix(ShopItem __instance, int itemId, bool chargePets)
            {
                instance?.OnResult(__instance, itemId, chargePets);
            }
        }
    }
}

