using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public static class PlayerRelease
{
    private static readonly BindingFlags Flags =
        BindingFlags.Instance |
        BindingFlags.Public |
        BindingFlags.NonPublic;

    private static readonly FieldInfo HeldPartField =
        typeof(Web).GetField("heldPart", Flags);

    private static readonly FieldInfo RigListField =
        typeof(PlayerRagdoll).GetField("rigList", Flags);

    private static Rigidbody GetHeldPart(Web web)
    {
        return HeldPartField?.GetValue(web) as Rigidbody;
    }

    private static List<Rigidbody> GetRigList(Player player)
    {
        return RigListField?.GetValue(player.refs.ragdoll)
            as List<Rigidbody>;
    }

    public static void Release(Player player)
    {
        if (player == null)
            return;

        List<Rigidbody> rigs = GetRigList(player);

        if (rigs == null)
        {
            Debug.LogError("PlayerRelease: не удалось получить rigList!");
            return;
        }

        foreach (Web web in
            UnityEngine.Object.FindObjectsByType<Web>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None))
        {
            if (web == null)
                continue;

            Rigidbody heldPart = GetHeldPart(web);

            if (heldPart != null && rigs.Contains(heldPart))
                InvokeMethod(web, "LetGo");
        }

        foreach (Bot_Angler angler in
            UnityEngine.Object.FindObjectsByType<Bot_Angler>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None))
        {
            if (angler != null)
                angler.IsSucking = false;
        }

        foreach (Joint joint in
            UnityEngine.Object.FindObjectsByType<Joint>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None))
        {
            if (joint == null)
                continue;

            Rigidbody ownBody = joint.GetComponent<Rigidbody>();

            bool connectedToPlayer =
                joint.connectedBody != null &&
                rigs.Contains(joint.connectedBody);

            bool belongsToPlayer =
                ownBody != null && rigs.Contains(ownBody);

            if (connectedToPlayer || belongsToPlayer)
                UnityEngine.Object.Destroy(joint);
        }

        player.data.carried = false;
    }

    private static void InvokeMethod(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(
            methodName,
            Flags
        );

        method?.Invoke(instance, null);
    }
}