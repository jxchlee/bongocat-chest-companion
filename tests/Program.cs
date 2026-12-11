using System;
using System.Reflection;
using BongoCat;
using BongoAutoClaim;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

static class Checks {
    static int passed;
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.NonPublic;
    static void Set(Plugin p,string name,object value) => typeof(Plugin).GetField(name,Flags).SetValue(p,value);
    static object Call(Plugin p,string name,params object[] values) => typeof(Plugin).GetMethod(name,Flags).Invoke(p,values);
    static Plugin Create() {
        var p=new Plugin();
        Set(p,"instance",p);
        Set(p,"autoEnabled",new ConfigEntry<bool>(true)); Set(p,"emotes",new ConfigEntry<bool>(false));
        Set(p,"shopItemField",AccessTools.Field(typeof(Shop),"_shopItem"));
        Set(p,"openingField",AccessTools.Field(typeof(Shop),"_openingChest"));
        Set(p,"waitingField",AccessTools.Field(typeof(ShopItem),"_waitingForServer"));
        Time.realtimeSinceStartup=100;
        return p;
    }
    static void Check(string name,bool condition) { if(!condition) throw new Exception("FAILED: "+name); passed++; Console.WriteLine("PASS "+name); }
    static bool Attempt(Shop shop) => (bool)Call(Create(),"TryClaim",shop);
    static void Main() {
        Check("absent shop",!Attempt(null));
        Check("not ready",!Attempt(new Shop(new ShopItem()){ChestIsReady=false}));
        Check("cooldown running",!Attempt(new Shop(new ShopItem()){StockRefreshTimeLeft=1}));
        Check("insufficient counts",!Attempt(new Shop(new ShopItem()){Affordable=false}));
        Check("unexpected price",!Attempt(new Shop(new ShopItem(){Price=2000})));
        Check("inactive shop",!Attempt(new Shop(new ShopItem()){isActiveAndEnabled=false}));
        var inactive=new ShopItem(); inactive.gameObject.activeSelf=false;
        Check("inactive item itself",!Attempt(new Shop(inactive)));
        Check("server busy",!Attempt(new Shop(new ShopItem(){Waiting=true})));
        Check("opening chest",!Attempt(new Shop(new ShopItem(),true)));
        var hidden=new ShopItem(); hidden.gameObject.activeInHierarchy=false;
        Check("hidden parent follows original click eligibility",Attempt(new Shop(hidden)));
        var p=Create(); var item=new ShopItem(); var shop=new Shop(item); Shop.NormalShop=shop; Shop.EmoteShop=new Shop(new ShopItem());
        Call(p,"Update"); Check("ready invokes game click",shop.Clicks==1);
        Time.realtimeSinceStartup+=65; Call(p,"Update"); Check("no duplicate while pending",shop.Clicks==1);
        Time.realtimeSinceStartup+=130; Call(p,"Update"); Check("timeout does not resend",shop.Clicks==1);
        Call(p,"OnResult",new ShopItem(),123,true); Time.realtimeSinceStartup+=10; Call(p,"Update");
        Check("unrelated callback ignored",shop.Clicks==1);
        Call(p,"OnResult",item,123,true); item.Waiting=false; shop.ChestIsReady=false;
        Time.realtimeSinceStartup+=10; Call(p,"Update"); Check("explicit emote opt out is respected",Shop.EmoteShop.Clicks==0);
        Set(p,"autoEnabled",new ConfigEntry<bool>(false)); shop.ChestIsReady=true;
        Time.realtimeSinceStartup+=10; Call(p,"Update"); Check("disabled blocks purchase",shop.Clicks==1);
        Set(p,"autoEnabled",new ConfigEntry<bool>(true)); Time.realtimeSinceStartup+=10; Call(p,"Update");
        Check("re-enable resumes",shop.Clicks==2);
        p=Create(); item=new ShopItem(); shop=new Shop(item);
        var emoteItem=new ShopItem(); var emoteShop=new Shop(emoteItem){Kind="Emote"};
        Shop.NormalShop=shop; Shop.EmoteShop=emoteShop;
        Set(p,"emotes",new ConfigEntry<bool>(true));
        Call(p,"Update");
        Check("two ready buttons start left first",shop.Clicks==1 && emoteShop.Clicks==0);
        Call(p,"OnResult",item,215,true); shop.ChestIsReady=false; item.Waiting=false;
        Time.realtimeSinceStartup+=6; Call(p,"Update");
        Check("right button follows left success without minute delay",emoteShop.Clicks==1);
        Time.realtimeSinceStartup+=6; Call(p,"Update");
        Check("right purchase is not duplicated while pending",emoteShop.Clicks==1);
        Call(p,"OnResult",emoteItem,-1,true); emoteItem.Waiting=false;
        Time.realtimeSinceStartup+=6; Call(p,"Update");
        Check("right failure retains backoff",emoteShop.Clicks==1);
        Time.realtimeSinceStartup+=60; Call(p,"Update");
        Check("right can retry after backoff when game permits",emoteShop.Clicks==2);
        Console.WriteLine("Passed "+passed+" simulation checks. Unity loader and Steam callbacks require live verification.");
    }
}
