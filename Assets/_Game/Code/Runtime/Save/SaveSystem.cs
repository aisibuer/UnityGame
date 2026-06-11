using System;
using System.Collections.Generic;
using System.IO;
using PlantGame.Runtime.Explore.Gather;
using PlantGame.Scenes;
using UnityEngine;

namespace PlantGame.Save
{
    public sealed class SaveSystem : MonoBehaviour
    {
        private const string SaveFileName = "save_001.json";

        public static SaveSystem Instance { get; private set; }

        public GameSaveData CurrentSave { get; private set; }

        private string SaveFilePath
        {
            get
            {
                return Path.Combine(Application.persistentDataPath, SaveFileName);
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
        private bool isInitialized;

        public bool IsInitialized
        {
            get
            {
                return isInitialized;
            }
        }

        public void Initialize()
        {
            if (isInitialized)
            {
                return;
            }

            LoadOrCreateSave();

            isInitialized = true;

            Debug.Log("[SaveSystem] Initialized.");
        }
        public void LoadOrCreateSave()
        {
            if (!File.Exists(SaveFilePath))
            {
                CreateNewSave();
                return;
            }

            string json = File.ReadAllText(SaveFilePath);
            CurrentSave = JsonUtility.FromJson<GameSaveData>(json);

            EnsureSaveDataValid();

            Debug.Log(
                "[SaveSystem] 已读取存档：" +
                SaveFilePath +
                "，背包数量=" + CurrentSave.inventoryItems.Count +
                "，快捷结算记录数量=" + CurrentSave.gatherShortcutRecords.Count +
                "，采集格子数量=" + CurrentSave.gatherCellStates.Count);

            isInitialized = true;
        }

        public void CreateNewSave()
        {
            CurrentSave = new GameSaveData
            {
                saveVersion = 1,
                playerName = "Player",
                createdAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                lastSavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                currentSceneName = SceneNames.Home,
                money = 0,
                currentDay = 1,
                inventoryItems = new List<InventoryItemSaveData>(),
                gatherShortcutRecords = new List<GatherShortcutSaveData>(),
                gatherCellStates = new List<GatherCellStateSaveData>()
            };

            Save();

            isInitialized = true;

            Debug.LogWarning("[SaveSystem] CreateNewSave 被调用，当前存档已重置。");
        }

        public void Save()
        {
            if (CurrentSave == null)
            {
                Debug.LogWarning("[SaveSystem] No save data to save.");
                return;
            }

            EnsureSaveDataValid();

            CurrentSave.lastSavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string directoryPath = Application.persistentDataPath;

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            string json = JsonUtility.ToJson(CurrentSave, true);
            File.WriteAllText(SaveFilePath, json);

            Debug.Log("[SaveSystem] Saved to: " + SaveFilePath);
        }

        public void AdvanceOneDay()
        {
            if (CurrentSave == null)
            {
                Debug.LogWarning("[SaveSystem] No save data. Creating new save.");
                CreateNewSave();
            }

            if (CurrentSave.currentDay <= 0)
            {
                CurrentSave.currentDay = 1;
            }

            CurrentSave.currentDay++;

            Debug.Log("[SaveSystem] Advanced to day " + CurrentSave.currentDay + ".");

            Save();
        }

        private void EnsureSaveDataValid()
        {
            if (CurrentSave == null)
            {
                return;
            }

            if (CurrentSave.saveVersion <= 0)
            {
                CurrentSave.saveVersion = 1;
            }

            if (CurrentSave.currentDay <= 0)
            {
                CurrentSave.currentDay = 1;
            }

            if (string.IsNullOrWhiteSpace(CurrentSave.currentSceneName))
            {
                CurrentSave.currentSceneName = SceneNames.Home;
            }

            if (CurrentSave.inventoryItems == null)
            {
                CurrentSave.inventoryItems = new List<InventoryItemSaveData>();
            }

            if (CurrentSave.gatherShortcutRecords == null)
            {
                CurrentSave.gatherShortcutRecords = new List<GatherShortcutSaveData>();
            }

            if (CurrentSave.gatherCellStates == null)
            {
                CurrentSave.gatherCellStates = new List<GatherCellStateSaveData>();
            }
        }
    }

    [Serializable]
    public sealed class GameSaveData
    {
        public int saveVersion;
        public string playerName;
        public string createdAt;
        public string lastSavedAt;
        public string currentSceneName;
        public int money;
        public int currentDay;
        public List<InventoryItemSaveData> inventoryItems;
        public List<GatherShortcutSaveData> gatherShortcutRecords;
        public List<GatherCellStateSaveData> gatherCellStates;
    }

    [Serializable]
    public sealed class InventoryItemSaveData
    {
        public string itemId;
        public int amount;
    }
}