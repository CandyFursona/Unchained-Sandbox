using UnityEngine;
using Photon.Pun;
using BepInEx.Logging;

public class MonterDebug : MonoBehaviour
{
    private void Start()
    {
        BepInEx.Logging.Logger.CreateLogSource("MyPlugin").LogInfo("=== Monster Debug Started ===");

        MonsterSpawner[] spawners =
            UnityEngine.Object.FindObjectsByType<MonsterSpawner>(
                FindObjectsSortMode.None
            );

        BepInEx.Logging.Logger.CreateLogSource("MyPlugin").LogInfo($"Found MonsterSpawner components: {spawners.Length}");

        foreach (MonsterSpawner spawner in spawners)
        {
            BepInEx.Logging.Logger.CreateLogSource("MyPlugin").LogInfo(
                $"MonsterSpawner found: {spawner.name}, " +
                $"monster: {spawner.monster}"
            );
        }

        RoundSpawner roundSpawner =
            UnityEngine.Object.FindFirstObjectByType<RoundSpawner>();

        if (roundSpawner == null)
        {
            BepInEx.Logging.Logger.CreateLogSource("MyPlugin").LogInfo("RoundSpawner not found!");
            return;
        }

        BepInEx.Logging.Logger.CreateLogSource("MyPlugin").LogInfo("RoundSpawner found!");

        if (roundSpawner.possibleSpawns != null)
        {
            foreach (GameObject prefab in roundSpawner.possibleSpawns)
            {
                if (prefab != null)
                {
                    BepInEx.Logging.Logger.CreateLogSource("MyPlugin").LogInfo($"Possible monster prefab: {prefab.name}");
                }
            }
        }
    }
}