using HarmonyLib;
using ModMenu;

[HarmonyPatch(typeof(Bot), "LookForTarget")]
public static class LookForTarget
{
    static bool Prefix()
    {
        return !Class1.PLUGINBlindEnemies;
    }
}