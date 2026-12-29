using HarmonyLib;
using ModMenu;

[HarmonyPatch(typeof(Player), "RPCA_PlayerDie")]
public static class CanDiePatch
{
    [HarmonyPrefix]
    public static bool Prefix()
    {
        return !Class1.PLUGINGodMode;
    }
}