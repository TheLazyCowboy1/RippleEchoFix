using System;
using System.Security;
using System.Security.Permissions;
using BepInEx;
using System.Runtime.CompilerServices;
using System.IO;
using Watcher;

#pragma warning disable CS0618

[module: UnverifiableCode]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]

namespace RippleEchoFix;

[BepInPlugin(MOD_ID, MOD_NAME, MOD_VERSION)]
public partial class Plugin : BaseUnityPlugin
{
    public const string MOD_ID = "LazyCowboy.RippleEchoFix",
        MOD_NAME = "RippleEchoFix",
        MOD_VERSION = "0.0.2";


    public static Plugin Instance;

    public static string PluginPath = "";

    #region Setup
    public Plugin()
    {
        Instance = this;
    }
    private void OnEnable()
    {
        On.RainWorld.OnModsInit += RainWorldOnOnModsInit;
    }
    private void OnDisable()
    {
        On.RainWorld.OnModsInit -= RainWorldOnOnModsInit;
        if (IsInit)
        {
            On.RainWorldGame.GhostShutDown -= RainWorldGame_GhostShutDown;

            IsInit = false;
        }
    }

    private bool IsInit;
    private void RainWorldOnOnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);
        try
        {
            if (IsInit) return;
            IsInit = true; //set IsInit first, in case there is an error

            On.RainWorldGame.GhostShutDown += RainWorldGame_GhostShutDown;

            Log("Applied hooks.");
        }
        catch (Exception ex)
        {
            Error(ex);
            throw;
        }
    }

    private void RainWorldGame_GhostShutDown(On.RainWorldGame.orig_GhostShutDown orig, RainWorldGame self, GhostWorldPresence.GhostID ghostID)
    {
        try
        {
            if (self.IsStorySession && self.GetStorySession.saveState.deathPersistentSaveData.rippleLevel > 0 && ghostID != WatcherEnums.GhostID.SpinningTop)
            {
                Log("Encountered normal echo with ripple! Going to sleep screen...");

                if (self.manager.upcomingProcess != null)
                {
                    return;
                }
                self.sawAGhost = ghostID;
                self.GetStorySession.AppendTimeOnCycleEnd(true);
                self.manager.RequestMainProcessSwitch(ProcessManager.ProcessID.SleepScreen);

                return;
            }
        }
        catch (Exception ex) { Error(ex); }

        orig(self, ghostID);
    }

    #endregion


    #region Tools

    public static void Log(object o, [CallerFilePath] string file = "", [CallerMemberName] string name = "", [CallerLineNumber] int line = -1)
    {
        Instance.Logger.LogDebug(logText(o, file, name, line));
    }

    public static void Error(object o, [CallerFilePath] string file = "", [CallerMemberName] string name = "", [CallerLineNumber] int line = -1)
        => Instance.Logger.LogError(logText(o, file, name, line));

    private static DateTime PluginStartTime = DateTime.Now;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string logText(object o, string file, string name, int line)
    {
        try
        {
            return $"[{DateTime.Now.Subtract(PluginStartTime)},{Path.GetFileName(file)}.{name}:{line}]: {o}";
        }
        catch (Exception ex)
        {
            Instance.Logger.LogError(ex);
        }
        return o.ToString();
    }

    #endregion

}
