// Isolated simulation of the game/loader surfaces. Does not load the game or Steam.
using System;
using System.Reflection;
namespace UnityEngine {
    public class MonoBehaviour { public bool isActiveAndEnabled = true; public GameObject gameObject = new GameObject(); }
    public class GameObject { public bool activeInHierarchy = true; public bool activeSelf = true; }
    public static class Time { public static float realtimeSinceStartup; }
}
namespace BepInEx.Configuration {
    public class ConfigEntry<T> { public T Value; public ConfigEntry(T value) { Value=value; } }
    public class ConfigFile {
        public ConfigEntry<T> Bind<T>(string a,string b,T value,string d) => new ConfigEntry<T>(value);
        public void Reload() { }
    }
}
namespace BepInEx {
    public class BepInPlugin : Attribute { public BepInPlugin(string a,string b,string c) {} }
    public class BepInProcess : Attribute { public BepInProcess(string a) {} }
    public class TestLogger {
        public void LogInfo(object o) { } public void LogError(object o) { } public void LogWarning(object o) { }
    }
    public class BaseUnityPlugin : UnityEngine.MonoBehaviour {
        public BepInEx.Configuration.ConfigFile Config = new BepInEx.Configuration.ConfigFile();
        public TestLogger Logger = new TestLogger();
    }
}
namespace HarmonyLib {
    public class HarmonyPatch : Attribute { public HarmonyPatch(Type a,string b) {} }
    public class Harmony { public Harmony(string id) {} public void PatchAll(Assembly a) {} public void UnpatchSelf() {} }
    public static class AccessTools { public static FieldInfo Field(Type t,string name) => t.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic); }
}
namespace BongoCat {
    public class Pets { public static Pets Instance; }
    public class Shop : UnityEngine.MonoBehaviour {
        public static Shop NormalShop, EmoteShop;
        public bool ChestIsReady = true, Affordable = true;
        public int StockRefreshTimeLeft, Clicks;
        public string Kind = "Cosmetic";
        public string ChestType => Kind;
        public bool CanGetChest => ChestIsReady && Affordable;
        private ShopItem _shopItem;
        private bool _openingChest;
        public Shop(ShopItem item, bool opening=false) { _shopItem=item; _openingChest=opening; }
        public void OnClick() { Clicks++; _shopItem.Waiting=true; }
    }
    public class ShopItem : UnityEngine.MonoBehaviour {
        public int Price = 1000;
        private bool _waitingForServer;
        public bool Waiting { get => _waitingForServer; set => _waitingForServer=value; }
        public void Callback(int itemId,bool chargePets) { }
    }
}
