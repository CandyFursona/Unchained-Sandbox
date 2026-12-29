using HarmonyLib;
using ModMenu;
using UnityEngine;

[HarmonyPatch(typeof(PlayerController), "Update")]
public static class StaminaPatch
{
    public struct StaminaState
    {
        public float stamina;
        public bool depleted;
        public bool shouldRestore;
    }

    [HarmonyPrefix]
    public static void Prefix(
        PlayerController __instance,
        out StaminaState __state)
    {
        __state = new StaminaState();

        if (Class1.PLUGINInfStamina)
            return;

        Player player = Traverse.Create(__instance)
            .Field("player")
            .GetValue<Player>();

        if (player == null || player.data == null)
            return;

        if (player.data.isSprinting)
        {
            __state.stamina = player.data.currentStamina;
            __state.depleted = player.data.staminaDepleated;
            __state.shouldRestore = true;
        }
    }

    [HarmonyPostfix]
    public static void Postfix(
        PlayerController __instance,
        StaminaState __state)
    {
        if (Class1.PLUGINInfStamina || !__state.shouldRestore)
            return;

        Player player = Traverse.Create(__instance)
            .Field("player")
            .GetValue<Player>();

        if (player == null || player.data == null)
            return;

        player.data.currentStamina = __state.stamina;
        player.data.staminaDepleated = __state.depleted;
    }
}