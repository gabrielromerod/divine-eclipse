#if UNITY_ANDROID || UNITY_EDITOR
using System;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace DivineEclipse.Chain
{
    public static partial class SolanaWallet
    {
        // Foregrounding is best effort. An Android restriction cannot invalidate a signed response.
        internal static void ReturnToGame(Action<Action> post,Func<bool> current,Func<bool> focused,Action launch)
        {
            try
            {
                post(()=>
                {
                    try{if(current()&&!focused())launch();}
                    catch(Exception){Debug.LogWarning("[Wallet] Android could not foreground the game.");}
                });
            }
            catch(Exception){Debug.LogWarning("[Wallet] Android could not schedule the return.");}
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        static void ReturnToGame(int handle)=>ReturnToGame(
            AndroidApplication.InvokeOnUIThread,()=>generation==handle,
            ()=>AndroidApplication.currentActivity.Call<bool>("hasWindowFocus"),BringActivityForward);

        static void BringActivityForward()
        {
            const int NewTask=0x10000000,ReorderToFront=0x00020000,SingleTop=0x20000000;
            var activity=AndroidApplication.currentActivity;
            if(activity==null||activity.Call<bool>("isFinishing")||activity.Call<bool>("isDestroyed"))return;
            string package=activity.Call<string>("getPackageName");
            using var packages=activity.Call<AndroidJavaObject>("getPackageManager");
            using var intent=packages.Call<AndroidJavaObject>("getLaunchIntentForPackage",package);
            if(intent==null)return;
            using var flagged=intent.Call<AndroidJavaObject>("addFlags",NewTask|ReorderToFront|SingleTop);
            activity.Call("startActivity",flagged);
        }
#endif
    }
}
#endif
