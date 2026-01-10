using BepInEx;
using BepInEx.Configuration;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using System;
using System.Reflection;

namespace CrawlGromling;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.flibber-hk.crawlgromling")]
public partial class CrawlGromlingPlugin : BaseUnityPlugin
{
    private ConfigEntry<int> SelectedChildIndex5;
    private ConfigEntry<int> SelectedChildIndex2;
    private static ILHook _hook;

    private void Awake()
    {
        _hook = new(
            typeof(ActivateRandomChild).GetMethod(nameof(ActivateRandomChild.DoActivateRandomChildren),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic),
            ModifyChild);

        SelectedChildIndex5 = Config.Bind("General", "SelectedChildIndex5", 3,
            "The worm index to choose. This should be 0,1,2,3,4. Or -1 to disable the behaviour.");
        SelectedChildIndex2 = Config.Bind("General", "SelectedChildIndex2", -1,
            "The worm index to choose. This should be 0,1. Or -1 to disable the behaviour.");

        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }

    private void ModifyChild(ILContext il)
    {
        ILCursor cursor = new(il);
        if (cursor.TryGotoNext(
            MoveType.After,
            i => i.MatchCall(typeof(UnityEngine.Random), nameof(UnityEngine.Random.Range))
            ))
        {
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate<Func<int, ActivateRandomChild, int>>((x, component) => 
            {
                if (component.gameObject.scene.name.ToLowerInvariant() == "crawl_01"
                )
                {
                    if (component.children.Length == 5 && SelectedChildIndex5.Value != -1)
                    {
                        int idx = SelectedChildIndex5.Value;
                        try
                        {
                            Logger.LogInfo($"Setting index to {idx} for go {component.name}");
                            Logger.LogInfo($"Child name {component.children[idx].name}");
                        }
                        catch ( Exception)
                        {
                            Logger.LogError($"Error logging for component {component.name}");
                        }
                        
                        return idx;
                    }
                    if (component.children.Length == 2 && SelectedChildIndex2.Value != -1)
                    {
                        int idx = SelectedChildIndex2.Value;
                        try
                        {
                            Logger.LogInfo($"Setting index to {idx} for go {component.name}");
                            Logger.LogInfo($"Child name {component.children[idx].name}");

                        }
                        catch (Exception)
                        {
                            Logger.LogError($"Error logging for component {component.name}");
                        }
                        return idx;
                    }
                }

                return x;
            });
        }
    }
}
