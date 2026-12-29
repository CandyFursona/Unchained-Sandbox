using HarmonyLib;
using ModMenu;

[HarmonyPatch(typeof(Player.PlayerData), "UpdateValues")]
public static class UpdateValuesPatch
{
    [HarmonyPrefix]
    public static void Prefix(Player.PlayerData __instance, ref bool __state)
    {
        __state = false;

        if (Class1.PLUGININFOXYGEN)
        {
            __state = __instance.usingOxygen;
            __instance.usingOxygen = false;
        }
    }

    [HarmonyPostfix]
    public static void Postfix(Player.PlayerData __instance, bool __state)
    {
        if (Class1.PLUGININFOXYGEN && __state)
        {
            __instance.usingOxygen = true;
        }
    }
}