using UnityEngine;

public static class MonsterUtils
{
    public static GameObject[] GetMonsterPrefabs()
    {
        RoundSpawner spawner =
            Object.FindObjectOfType<RoundSpawner>();

        if (spawner == null)
            return new GameObject[0];

        return spawner.possibleSpawns;
    }
}