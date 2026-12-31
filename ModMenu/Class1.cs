/*
кстати лол 90% проекта написал Claude и ChatGPT, Copilot Code
а я сижу блять на табуретке это всё пишу  , и мне за это платят, а они просто сидят и пишут код, и им за это не платят

MIT License

Copyright (c) 2026 CandyFoxOwO, Claude, ChatGPT, Copilot Code

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

using BepInEx;
using HarmonyLib;
using Photon.Pun; // isMasterClient Check
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using Zorro.Core;
using System.Collections;

namespace ModMenu
{
    [BepInPlugin("com.modmenu.example", "My Mod Menu", "1.0.0")]

    public class Class1 : BaseUnityPlugin
    {
        private string itemListFilePath;
        private bool showMenu = false;
        private int sliderValue = 20;
        private Item[] items;

        private Rect windowRect = new Rect(100, 100, 450, 320);
        // test1132
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.RightShift))
            {
                showMenu = !showMenu;
                Logger.LogInfo("Trying Opening Menu");
            }

            if (Player.localPlayer != null)
            {
                Player.localPlayer.refs.controller.movementForce = (float)sliderValue;
            }
        }

        private void OnGUI()
        {
            if (!showMenu)
                return;
            
            if (selectedTab == 5)
            {
                GUI.backgroundColor = Color.red;
            } else
            {
                GUI.backgroundColor = Color.white;
            }

            windowRect = GUI.Window(
                123,
                windowRect,
                DrawWindow,
                "Sandbox Unchained" + " | " + tabs[selectedTab]
            );
        }

        private int selectedTab = 0;

        private readonly string[] tabs =
        {
            "About",
            "Player",
            "Functions",
            "Spawner",
            "Map",
            "Danger Zone"
        };

        private string input1 = "";
        private string input2 = "";
        private string IDorNameInput = "";
        private string MonsterPrefabInput = "";
        public static bool PLUGINGodMode = false;
        public static bool PLUGININFOXYGEN = false;
        public static bool PLUGINUNRAGDOLL = false;
        public static bool PLUGINInfStamina = true; // в душе не ебу, после того как мод загружается оно сразу false, а когда было изначально false то сразу было true, я хуй пойми как это работает, но я просто сделал его true и всё окей, и да, я не знаю как это работает, но я не хочу разбираться, потому что мне похуй

        public static bool PLUGINBlindEnemies = false;
        private Harmony harmony;
        private void Awake()
        {

            Logger.LogInfo("Плагин запущен: Awake вызван");

            items = SingletonAsset<ItemDatabase>.Instance.Objects.ToArray();

            foreach (Item item in items)
            {
                Logger.LogInfo(
                    $"ID: {item.id} | " +
                    $"Name: {item.name} | " +
                    $"DisplayName: {item.displayName}"
                );
            }

            harmony = new Harmony("example.godmode");
            harmony.PatchAll();

            Logger.LogInfo("GodMode loaded!");


        }


        private void CreateAndOpenItemList()
        {
            try
            {
                Item[] items = SingletonAsset<ItemDatabase>
                    .Instance.Objects.ToArray();

                itemListFilePath = Path.Combine(
                    Path.GetTempPath(),
                    "CONTENT_WARNING_ITEM_LIST.txt"
                );

                StringBuilder content = new StringBuilder();

                foreach (Item item in items)
                {
                    string line =
                        $"ID: {item.id} | " +
                        $"Name: {item.name} | " +
                        $"DisplayName: {item.displayName}";

                    content.AppendLine(line);

                    Logger.LogInfo(line);
                }

                File.WriteAllText(
                    itemListFilePath,
                    content.ToString(),
                    Encoding.UTF8
                );

                Logger.LogInfo(
                    $"Item list saved: {itemListFilePath}"
                );

                Process.Start(new ProcessStartInfo
                {
                    FileName = itemListFilePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(
                    $"Failed to create item list: {ex}"
                );
            }
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();

            try
            {
                if (!string.IsNullOrEmpty(itemListFilePath) &&
                    File.Exists(itemListFilePath))
                {
                    File.Delete(itemListFilePath);

                    Logger.LogInfo(
                        "CONTENT_WARNING_ITEM_LIST deleted."
                    );
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(
                    $"Failed to delete item list: {ex}"
                );
            }
        }


        public static void ShootRay(float distance = 100f)
        {
            Camera cam = Camera.main;

            if (cam == null)
                return;

            Ray ray = new Ray(cam.transform.position, cam.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, distance))
            {
                Destroy(hit.collider.gameObject);
            }
        }

        private int GetItemID(string name)
        {
            Item item = items.FirstOrDefault(x => x.name == name);

            if (item == null)
            {
                Logger.LogWarning($"Предмет с Name '{name}' не найден!");
                return -1;
            }

            return item.id;
        }

        private void DrawAboutTab()
        {
            GUI.skin.label.fontSize = 12;
            GUILayout.Label("About:");
            GUI.skin.label.fontSize = 14;
            GUILayout.Space(10);
            GUI.contentColor = Color.yellow;
            GUILayout.Label("Sandbox Unchained Pre-Release");
            GUI.contentColor = Color.white;
            GUILayout.Label("Plugin BepInEx for Content Warning");
            GUILayout.Label("Plugin make for fun, experimentation");
            GUILayout.Label("Please, don't abuse it on multiplayer!");
            GUI.contentColor = Color.blue;
            GUILayout.Label("Home Page: https://github.com/CandyFursona/Unchained-Sandbox");
            GUI.contentColor = Color.white;
        }
        private void DrawPlayerTab()
        {
            GUI.skin.label.fontSize = 12;
            GUILayout.Label("Values:");
            GUI.skin.label.fontSize = 14;

            GUILayout.BeginHorizontal();

            input1 = GUILayout.TextField(input1);
            input1 = new string(input1.Where(char.IsDigit).ToArray());

            if (GUILayout.Button("Give Money", GUILayout.Width(120)))
            {
                if (int.TryParse(input1, out int amount))
                {
                    SurfaceNetworkHandler.RoomStats.AddMoney(amount);
                }
                else
                {
                    Logger.LogInfo("Enter a valid number!");
                }
            }

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();

            input2 = GUILayout.TextField(input2);
            input2 = new string(input2.Where(char.IsDigit).ToArray());

            if (GUILayout.Button("Give Metacoins", GUILayout.Width(120)))
            {
                if (int.TryParse(input2, out int value))
                {
                    MetaProgressionHandler.AddMetaCoins(value);
                }
                else
                {
                    Logger.LogInfo("Enter a valid number!");
                }
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            GUI.skin.label.fontSize = 12;
            GUILayout.Label("Modules:");
            GUI.skin.label.fontSize = 14;

            GUI.backgroundColor = PLUGINGodMode
                ? Color.green : Color.red;

            if (GUILayout.Button("God Mode"))
                Class1.PLUGINGodMode = !Class1.PLUGINGodMode;

            GUI.backgroundColor = PLUGININFOXYGEN
                ? Color.red : Color.green;

            if (GUILayout.Button("Usage Oxygen"))
                Class1.PLUGININFOXYGEN = !Class1.PLUGININFOXYGEN;

            GUI.backgroundColor = PLUGINUNRAGDOLL
                ? Color.red : Color.green;

            if (GUILayout.Button("Ragdoll"))
                Class1.PLUGINUNRAGDOLL = !Class1.PLUGINUNRAGDOLL;


            GUI.backgroundColor = PLUGINInfStamina
                ? Color.red : Color.green;

            if (GUILayout.Button("Infinite Stamina"))
                Class1.PLUGINInfStamina = !Class1.PLUGINInfStamina;

            GUI.backgroundColor = Color.white;

            GUILayout.Label("Speed: " + sliderValue);

            sliderValue = (int)GUILayout.HorizontalSlider(
                sliderValue,
                20f,
                300f
            );
        }


        private void DrawFunctionsTab()
        {
            GUI.skin.label.fontSize = 12;
            GUILayout.Label("Instance Functions:");
            GUI.skin.label.fontSize = 14;

            GUI.backgroundColor = Color.yellow;

            if (GUILayout.Button("Die"))
            {
                if (PLUGINGodMode)
                {
                    Class1.PLUGINGodMode = false;
                    Player.localPlayer.RPCA_PlayerDie();
                    Class1.PLUGINGodMode = true;
                }
                else
                {
                    Player.localPlayer.RPCA_PlayerDie();
                }
            }
            if (GUILayout.Button("Enter Ragdoll"))
            {
                if (PLUGINUNRAGDOLL)
                {
                    Class1.PLUGINUNRAGDOLL = false;
                    Player.localPlayer.RPCA_TakeDamageAndAddForce(0f, Vector3.zero, 3f);
                    Class1.PLUGINUNRAGDOLL = true;

                }
                else
                {
                    Player.localPlayer.RPCA_TakeDamageAndAddForce(0f, Vector3.zero, 3f);
                }
            }
            if (GUILayout.Button("Unlock Player from attaching (Universal method)"))
            {
                PlayerRelease.Release(Player.localPlayer);
            }

            GUI.backgroundColor = Color.white;

            GUILayout.Space(10);
        }

        private int itemID;
        private void DrawSpawnerTab()
        {
            GUI.skin.label.fontSize = 12;
            GUILayout.Label("Spawner:");
            GUI.skin.label.fontSize = 14;

            if (!PhotonNetwork.IsMasterClient)
            {
                GUI.contentColor = Color.red;
                GUILayout.Label("You are not the host! Spawner is not available.");
                GUI.contentColor = Color.white;
            } else
            {
                GUILayout.Space(10);
                GUI.skin.label.fontSize = 12;
                GUILayout.Label("Enter Item ID or Name of item:");
                GUI.skin.label.fontSize = 14;
                IDorNameInput = GUILayout.TextField(IDorNameInput);

                if (GUILayout.Button("Spawn Item"))
                {
                    if (IDorNameInput.Length > 0 && char.IsDigit(IDorNameInput[0]))
                    {
                        itemID = int.Parse(IDorNameInput);
                    } else
                    {
                        itemID = GetItemID(IDorNameInput);
                    }
                    if (itemID != -1)
                    {
                        PickupHandler.CreatePickup(
                            (byte)itemID,
                            null,
                            MainCamera.instance.GetDebugItemSpawnPos(),
                            Quaternion.identity
                        );
                    }
                }
                if (GUILayout.Button("Open Item List"))
                {
                    CreateAndOpenItemList();
                }
                GUILayout.Space(10);
                GUI.skin.label.fontSize = 12;
                GUILayout.Label("Enter Name of Monster Prefab:");
                GUI.skin.label.fontSize = 14;
                MonsterPrefabInput = GUILayout.TextField(MonsterPrefabInput);

                if (GUILayout.Button("Spawn Monster")) 
                {
                    MonsterSpawner.SpawnMonster(MonsterPrefabInput, MainCamera.instance.GetDebugItemSpawnPos());
                }
            }
        }

        private void DrawMapTap()
        {
            GUI.skin.label.fontSize = 12;
            GUILayout.Label("Map:");
            GUI.skin.label.fontSize = 14;

            GUILayout.Space(10);

            GUILayout.Label("пока что здесь ничего нету.");
        }


        IEnumerator BombSpawn()
        {
            for (int i = 0; i <= 100; i++)
            {
                yield return new WaitForSeconds(0.01f);
                PickupHandler.CreatePickup(
                    (byte)62,
                    null,
                    MainCamera.instance.GetDebugItemSpawnPos(),
                    Quaternion.identity
                );
            }
        }

        private void DrawDangerZoneTab()
        {
            GUI.backgroundColor = Color.red;
            if (GUILayout.Button("Destroy Object"))
            {
                ShootRay();
            }
            if (GUILayout.Button("Spawn All Items"))
            {
                for (int i = 0; i <= 67; i++) {
                    PickupHandler.CreatePickup(
                        (byte)i,
                        null,
                        MainCamera.instance.GetDebugItemSpawnPos(),
                        Quaternion.identity
                    );
                }
            }

            if (GUILayout.Button("Spawn 100 Bombs"))
            {
                StartCoroutine(BombSpawn());
            }
            GUI.backgroundColor = Color.white;
        }

        private void DrawWindow(int windowID)
        {
            selectedTab = GUILayout.Toolbar(selectedTab, tabs);

            GUILayout.Space(10);

            if (selectedTab == 0)
            {
                DrawAboutTab();
            }

            else if (selectedTab == 1)
            {
                DrawPlayerTab();
            }

            else if (selectedTab == 2)
            {
                DrawFunctionsTab();
            }

            else if (selectedTab == 3)
            {
                DrawSpawnerTab();
            }

            else if (selectedTab == 4)
            {
                DrawMapTap();
            }

            else if (selectedTab == 5)
            {
                DrawDangerZoneTab();
            }

            GUILayout.Space(10);

            if (GUILayout.Button("Close"))
            {
                showMenu = false;
            }

            GUILayout.Space(2);

            GUI.DragWindow(new Rect(0, 0, 10000, 25));
        }
    }
}

// TODO:
// - Choosing Map ???
// - Custom Object spawn
