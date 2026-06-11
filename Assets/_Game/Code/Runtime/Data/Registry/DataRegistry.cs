using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Data
{
    public sealed class DataRegistry : MonoBehaviour
    {
        public static DataRegistry Instance { get; private set; }

        [Header("Definitions")]
        [SerializeField] private PlantDefinition[] plants;
        [SerializeField] private ItemDefinition[] items;
        [SerializeField] private ToolDefinition[] tools;

        private readonly Dictionary<string, PlantDefinition> plantMap = new();
        private readonly Dictionary<string, ItemDefinition> itemMap = new();
        private readonly Dictionary<string, ToolDefinition> toolMap = new();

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

            BuildLookup(plants, plantMap, "Plant");
            BuildLookup(items, itemMap, "Item");
            BuildLookup(tools, toolMap, "Tool");

            IsInitialized = true;

            Debug.Log("[DataRegistry] Initialized.");
        }

        public PlantDefinition GetPlant(string id)
        {
            return GetDefinition(plantMap, id, "Plant");
        }

        public ItemDefinition GetItem(string id)
        {
            return GetDefinition(itemMap, id, "Item");
        }

        public ToolDefinition GetTool(string id)
        {
            return GetDefinition(toolMap, id, "Tool");
        }

        private void BuildLookup<T>(
            IReadOnlyList<T> definitions,
            Dictionary<string, T> targetMap,
            string label
        ) where T : GameDefinition
        {
            targetMap.Clear();

            if (definitions == null)
            {
                return;
            }

            foreach (T definition in definitions)
            {
                if (definition == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(definition.Id))
                {
                    Debug.LogWarning($"[DataRegistry] {label} has empty id: {definition.name}");
                    continue;
                }

                if (targetMap.ContainsKey(definition.Id))
                {
                    Debug.LogError($"[DataRegistry] Duplicate {label} id: {definition.Id}");
                    continue;
                }

                targetMap.Add(definition.Id, definition);
            }
        }

        private T GetDefinition<T>(
            IReadOnlyDictionary<string, T> sourceMap,
            string id,
            string label
        ) where T : GameDefinition
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                Debug.LogError($"[DataRegistry] {label} id is empty.");
                return null;
            }

            if (sourceMap.TryGetValue(id, out T definition))
            {
                return definition;
            }

            Debug.LogError($"[DataRegistry] {label} not found: {id}");
            return null;
        }
    }
}