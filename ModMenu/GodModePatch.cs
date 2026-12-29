using HarmonyLib;
using ModMenu;

[HarmonyPatch(typeof(Player), "TakeDamage")]
public static class GodModePatch
{
    [HarmonyPrefix]
    public static bool Prefix()
    {
        if (Class1.PLUGINGodMode)
        {
            return false;
        }

        return true;
    }
}