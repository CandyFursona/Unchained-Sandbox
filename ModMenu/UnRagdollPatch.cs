using HarmonyLib;
using ModMenu;

[HarmonyPatch(typeof(PlayerRagdoll), "Fall")]
public static class BlockRagdollFall
{
    [HarmonyPrefix]
    public static bool Prefix()
    {
        return !Class1.PLUGINUNRAGDOLL;
    }
}