using System;
using System.Collections.Generic;
using System.IO;
using PlantGame.Data;
using PlantGame.Runtime.Explore.Gather;
using UnityEditor;
using UnityEngine;

namespace PlantGame.Editor.Gather
{
    public static class GatherOutputItemMappingCsvImporter
    {
        private const string CsvPath =
            "Assets/_Game/Content/Gather/OutputItemMappings/Source/GatherOutputItemMappings.csv";

        private const string OutputAssetPath =
            "Assets/_Game/Content/Gather/OutputItemMappings/GatherOutputItemMapping_Default.asset";

        private const string ItemSearchFolder =
            "Assets/_Game/Content/Items";

        [MenuItem("Plant Game/Gather/Import Output Item Mappings CSV")]
        public static void Import()
        {
            if (!File.Exists(CsvPath))
            {
                Debug.LogError("[GatherOutputItemMappingCsvImporter] 找不到 CSV 文件：" + CsvPath);
                return;
            }

            Dictionary<string, ItemDefinition> itemLookup = LoadItemLookup();
            List<GatherOutputItemMappingRule> rules = LoadRulesFromCsv(itemLookup);

            if (rules.Count <= 0)
            {
                Debug.LogWarning("[GatherOutputItemMappingCsvImporter] 没有导入任何映射规则。");
                return;
            }

            GatherOutputItemMappingProfile profile = LoadOrCreateProfile();
            profile.ReplaceRules(rules);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                "[GatherOutputItemMappingCsvImporter] 导入完成。规则数量：" +
                rules.Count +
                "，输出资产：" +
                OutputAssetPath);
        }

        private static Dictionary<string, ItemDefinition> LoadItemLookup()
        {
            Dictionary<string, ItemDefinition> lookup = new Dictionary<string, ItemDefinition>();

            string[] guids = AssetDatabase.FindAssets(
                "t:ItemDefinition",
                new[] { ItemSearchFolder });

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                ItemDefinition item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);

                if (item == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.Id))
                {
                    Debug.LogWarning("[GatherOutputItemMappingCsvImporter] ItemDefinition 缺少 Id：" + path);
                    continue;
                }

                if (lookup.ContainsKey(item.Id))
                {
                    Debug.LogWarning(
                        "[GatherOutputItemMappingCsvImporter] 重复的 Item Id：" +
                        item.Id +
                        "，路径：" +
                        path);
                    continue;
                }

                lookup.Add(item.Id, item);
            }

            return lookup;
        }

        private static List<GatherOutputItemMappingRule> LoadRulesFromCsv(
            Dictionary<string, ItemDefinition> itemLookup)
        {
            List<GatherOutputItemMappingRule> rules = new List<GatherOutputItemMappingRule>();

            string[] lines = File.ReadAllLines(CsvPath);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                line = line.Trim().TrimStart('\uFEFF');

                if (line.StartsWith("#"))
                {
                    continue;
                }

                if (i == 0 && line.StartsWith("resourceType", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string[] columns = SplitCsvLine(line);

                if (columns.Length < 6)
                {
                    Debug.LogWarning(
                        "[GatherOutputItemMappingCsvImporter] CSV 列数不足。行号：" +
                        (i + 1) +
                        "，内容：" +
                        line);
                    continue;
                }

                string resourceTypeText = columns[0].Trim();
                string resourceId = columns[1].Trim();
                string outputFormText = columns[2].Trim();
                string minimumQualityText = columns[3].Trim();
                string itemId = columns[4].Trim();
                string priorityText = columns[5].Trim();

                if (!Enum.TryParse(resourceTypeText, true, out GatherResourceType resourceType))
                {
                    Debug.LogWarning(
                        "[GatherOutputItemMappingCsvImporter] ResourceType 无效。行号：" +
                        (i + 1) +
                        "，值：" +
                        resourceTypeText);
                    continue;
                }

                if (!Enum.TryParse(outputFormText, true, out GatherOutputForm outputForm))
                {
                    Debug.LogWarning(
                        "[GatherOutputItemMappingCsvImporter] OutputForm 无效。行号：" +
                        (i + 1) +
                        "，值：" +
                        outputFormText);
                    continue;
                }

                if (!Enum.TryParse(minimumQualityText, true, out GatherItemQuality minimumQuality))
                {
                    Debug.LogWarning(
                        "[GatherOutputItemMappingCsvImporter] MinimumQuality 无效。行号：" +
                        (i + 1) +
                        "，值：" +
                        minimumQualityText);
                    continue;
                }

                if (!int.TryParse(priorityText, out int priority))
                {
                    priority = 0;
                }

                if (!itemLookup.TryGetValue(itemId, out ItemDefinition itemDefinition))
                {
                    Debug.LogWarning(
                        "[GatherOutputItemMappingCsvImporter] 找不到 itemId 对应的 ItemDefinition。行号：" +
                        (i + 1) +
                        "，itemId：" +
                        itemId);
                    continue;
                }

                GatherOutputItemMappingRule rule = new GatherOutputItemMappingRule(
                    resourceType,
                    resourceId,
                    outputForm,
                    minimumQuality,
                    itemDefinition,
                    priority);

                rules.Add(rule);
            }

            return rules;
        }

        private static GatherOutputItemMappingProfile LoadOrCreateProfile()
        {
            GatherOutputItemMappingProfile profile =
                AssetDatabase.LoadAssetAtPath<GatherOutputItemMappingProfile>(OutputAssetPath);

            if (profile != null)
            {
                return profile;
            }

            string directory = Path.GetDirectoryName(OutputAssetPath);

            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            profile = ScriptableObject.CreateInstance<GatherOutputItemMappingProfile>();

            AssetDatabase.CreateAsset(profile, OutputAssetPath);
            AssetDatabase.SaveAssets();

            return profile;
        }

        private static string[] SplitCsvLine(string line)
        {
            List<string> columns = new List<string>();
            bool inQuotes = false;
            System.Text.StringBuilder current = new System.Text.StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char character = line[i];

                if (character == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }

                if (character == ',' && !inQuotes)
                {
                    columns.Add(current.ToString());
                    current.Clear();
                    continue;
                }

                current.Append(character);
            }

            columns.Add(current.ToString());

            return columns.ToArray();
        }
    }
}