using System.Collections.Generic;
using System.Reflection;
using PlantGame.Data;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PlantGame.Editor.Data
{
    public static class DataRegistryAutoCollector
    {
        private const string ItemsFolder = "Assets/_Game/Content/Items";
        private const string PlantsFolder = "Assets/_Game/Content/Plants";
        private const string ToolsFolder = "Assets/_Game/Content/Tools";

        [MenuItem("Plant Game/Data Registry/Collect Definitions To Selected Registry")]
        public static void CollectDefinitionsToSelectedRegistry()
        {
            DataRegistry registry = GetSelectedOrOpenedDataRegistry();

            if (registry == null)
            {
                Debug.LogError(
                    "[DataRegistryAutoCollector] 没有找到 DataRegistry。请打开 Boot 场景，并选中挂有 DataRegistry 组件的对象。");
                return;
            }

            List<ItemDefinition> items = LoadDefinitions<ItemDefinition>(ItemsFolder);
            List<PlantDefinition> plants = LoadDefinitions<PlantDefinition>(PlantsFolder);
            List<ToolDefinition> tools = LoadDefinitions<ToolDefinition>(ToolsFolder);

            bool itemSuccess = TrySetDefinitionList(registry, items);
            bool plantSuccess = TrySetDefinitionList(registry, plants);
            bool toolSuccess = TrySetDefinitionList(registry, tools);

            if (!itemSuccess || !plantSuccess || !toolSuccess)
            {
                Debug.LogError(
                    "[DataRegistryAutoCollector] 写入 DataRegistry 失败。请检查 DataRegistry.cs 里是否有 List<ItemDefinition> / List<PlantDefinition> / List<ToolDefinition> 字段。");
                return;
            }

            EditorUtility.SetDirty(registry);

            if (!Application.isPlaying && registry.gameObject.scene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(registry.gameObject.scene);
            }

            AssetDatabase.SaveAssets();

            Debug.Log(
                "[DataRegistryAutoCollector] DataRegistry 自动收集完成。" +
                "\nItems: " + items.Count +
                "\nPlants: " + plants.Count +
                "\nTools: " + tools.Count);
        }

        private static DataRegistry GetSelectedOrOpenedDataRegistry()
        {
            if (Selection.activeGameObject != null)
            {
                DataRegistry selectedRegistry =
                    Selection.activeGameObject.GetComponent<DataRegistry>();

                if (selectedRegistry != null)
                {
                    return selectedRegistry;
                }
            }

            return Object.FindAnyObjectByType<DataRegistry>();
        }

        private static List<TDefinition> LoadDefinitions<TDefinition>(string folderPath)
            where TDefinition : GameDefinition
        {
            List<TDefinition> results = new List<TDefinition>();

            string[] guids = AssetDatabase.FindAssets(
                "t:" + typeof(TDefinition).Name,
                new[] { folderPath });

            HashSet<string> usedIds = new HashSet<string>();

            for (int i = 0; i < guids.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                TDefinition definition = AssetDatabase.LoadAssetAtPath<TDefinition>(assetPath);

                if (definition == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(definition.Id))
                {
                    Debug.LogWarning(
                        "[DataRegistryAutoCollector] 发现 Id 为空的定义，已跳过：" +
                        assetPath);
                    continue;
                }

                if (usedIds.Contains(definition.Id))
                {
                    Debug.LogError(
                        "[DataRegistryAutoCollector] 发现重复 Id，已跳过：" +
                        definition.Id +
                        "\nPath: " +
                        assetPath);
                    continue;
                }

                usedIds.Add(definition.Id);
                results.Add(definition);
            }

            results.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

            Debug.Log(
                "[DataRegistryAutoCollector] 扫描 " +
                typeof(TDefinition).Name +
                " 数量：" +
                results.Count +
                "，路径：" +
                folderPath);

            return results;
        }

        private static bool TrySetDefinitionList<TDefinition>(
            DataRegistry registry,
            List<TDefinition> definitions)
            where TDefinition : GameDefinition
        {
            FieldInfo[] fields = typeof(DataRegistry).GetFields(
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic);

            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo field = fields[i];

                if (field.FieldType == typeof(List<TDefinition>))
                {
                    field.SetValue(registry, new List<TDefinition>(definitions));

                    Debug.Log(
                        "[DataRegistryAutoCollector] 已写入字段：" +
                        field.Name +
                        "，类型：" +
                        typeof(TDefinition).Name +
                        "，数量：" +
                        definitions.Count);

                    return true;
                }

                if (field.FieldType.IsArray &&
                    field.FieldType.GetElementType() == typeof(TDefinition))
                {
                    field.SetValue(registry, definitions.ToArray());

                    Debug.Log(
                        "[DataRegistryAutoCollector] 已写入数组字段：" +
                        field.Name +
                        "，类型：" +
                        typeof(TDefinition).Name +
                        "，数量：" +
                        definitions.Count);

                    return true;
                }
            }

            Debug.LogError(
                "[DataRegistryAutoCollector] DataRegistry 中没有找到可写入字段。类型：" +
                typeof(TDefinition).Name);

            return false;
        }
    }
}