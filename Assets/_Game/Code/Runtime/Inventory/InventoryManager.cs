using System.Collections.Generic;
using PlantGame.Data;
using PlantGame.Save;
using UnityEngine;

namespace PlantGame.Inventory
{
    public sealed class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        private readonly Dictionary<string, int> items = new();

        public bool IsInitialized { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void Initialize()
        {
            if (IsInitialized)
            {
                return;
            }

            LoadFromCurrentSave();

            IsInitialized = true;

            Debug.Log("[InventoryManager] Initialized.");
        }

        public void AddItem(ItemDefinition itemDefinition, int amount)
        {
            if (itemDefinition == null)
            {
                Debug.LogError("[InventoryManager] Item definition is null.");
                return;
            }

            AddItem(itemDefinition.Id, amount);
        }

        public void AddItem(string itemId, int amount)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                Debug.LogError("[InventoryManager] Item id is empty.");
                return;
            }

            if (amount <= 0)
            {
                Debug.LogWarning("[InventoryManager] Amount must be greater than 0.");
                return;
            }

            if (!items.ContainsKey(itemId))
            {
                items.Add(itemId, 0);
            }

            items[itemId] += amount;

            Debug.Log($"[InventoryManager] Added item: {GetItemDisplayName(itemId)} x{amount}. Total: {items[itemId]}");

            SaveToCurrentSave();
        }

        public int GetItemCount(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            return items.TryGetValue(itemId, out int count) ? count : 0;
        }

        public string GetInventoryText()
        {
            if (items.Count == 0)
            {
                return "背包为空";
            }

            System.Text.StringBuilder builder = new System.Text.StringBuilder();

            foreach (KeyValuePair<string, int> item in items)
            {
                string displayName = GetItemDisplayName(item.Key);
                builder.AppendLine($"{displayName} x{item.Value}");
            }

            return builder.ToString();
        }

        public void LoadFromCurrentSave()
        {
            items.Clear();

            if (SaveSystem.Instance == null)
            {
                Debug.LogWarning("[InventoryManager] SaveSystem is missing. Inventory starts empty.");
                return;
            }

            GameSaveData saveData = SaveSystem.Instance.CurrentSave;

            if (saveData == null || saveData.inventoryItems == null)
            {
                Debug.Log("[InventoryManager] No inventory save data found. Inventory starts empty.");
                return;
            }

            foreach (InventoryItemSaveData itemData in saveData.inventoryItems)
            {
                if (itemData == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(itemData.itemId))
                {
                    continue;
                }

                if (itemData.amount <= 0)
                {
                    continue;
                }

                items[itemData.itemId] = itemData.amount;
            }

            Debug.Log($"[InventoryManager] Loaded inventory items: {items.Count}");
        }

        public void SaveToCurrentSave()
        {
            if (SaveSystem.Instance == null)
            {
                Debug.LogWarning("[InventoryManager] SaveSystem is missing. Inventory was not saved.");
                return;
            }

            GameSaveData saveData = SaveSystem.Instance.CurrentSave;

            if (saveData == null)
            {
                Debug.LogWarning("[InventoryManager] CurrentSave is missing. Inventory was not saved.");
                return;
            }

            if (saveData.inventoryItems == null)
            {
                saveData.inventoryItems = new List<InventoryItemSaveData>();
            }

            saveData.inventoryItems.Clear();

            foreach (KeyValuePair<string, int> item in items)
            {
                if (item.Value <= 0)
                {
                    continue;
                }

                saveData.inventoryItems.Add(new InventoryItemSaveData
                {
                    itemId = item.Key,
                    amount = item.Value
                });
            }

            SaveSystem.Instance.Save();
        }

        private string GetItemDisplayName(string itemId)
        {
            if (DataRegistry.Instance == null)
            {
                return itemId;
            }

            ItemDefinition itemDefinition = DataRegistry.Instance.GetItem(itemId);

            if (itemDefinition == null)
            {
                return itemId;
            }

            if (string.IsNullOrWhiteSpace(itemDefinition.DisplayName))
            {
                return itemId;
            }

            return itemDefinition.DisplayName;
        }
    }
}