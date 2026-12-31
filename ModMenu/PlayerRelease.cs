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
    }
}