using DefaultNamespace;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public static class PlayerRelease
{ 

    public static void Release(Player player)
    {
        foreach (Bot_Slurper slurper in UnityEngine.Object.FindObjectsOfType<Bot_Slurper>())
        {
            slurper.RPCA_ReleasePlayer();
        }

        foreach (Attack_Harpoon harpoon in
            UnityEngine.Object.FindObjectsOfType<Attack_Harpoon>())
        {
            MethodInfo method = typeof(Attack_Harpoon).GetMethod(
                "RPCA_BreakReel",
                BindingFlags.Instance | BindingFlags.NonPublic
            );

            method?.Invoke(harpoon, null);
        }

        foreach (Attacks_Worm Worm in UnityEngine.Object.FindObjectsOfType<Attacks_Worm>())
        {
            MethodInfo method = typeof(Attacks_Worm).GetMethod(
                "UnAttachAll",
                BindingFlags.Instance | BindingFlags.NonPublic
            );

            method?.Invoke(Worm, null);
        }

        foreach (Bot_Snactcho Snathco in UnityEngine.Object.FindObjectsOfType<Bot_Snactcho>()) // fix it
        {
            MethodInfo method = typeof(Bot_Snactcho).GetMethod(
                "RPCA_TeleportAway",
                BindingFlags.Instance | BindingFlags.NonPublic
            );

            method?.Invoke(Snathco, null);
        }

        foreach (Bot_Jelly Jelly in UnityEngine.Object.FindObjectsOfType<Bot_Jelly>()) 
        {
            MethodInfo method = typeof(Bot_Jelly).GetMethod(
                "RPCA_DropAndFlee",
                BindingFlags.Instance | BindingFlags.NonPublic
            );

            method?.Invoke(Jelly, null);
        }
    }
}