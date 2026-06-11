using System;
using System.Collections.Generic;
using System.IO;
using PlantGame.Data;
using PlantGame.Runtime.Map;
using UnityEditor;
using UnityEngine;

namespace PlantGame.Editor.Map
{
    public static class MapCellCsvImporter
    {
        private const string CsvPath =
            "Assets/_Game/Content/Maps/DalianSouth/Source/MapCells_DalianSouth.csv";

        private const string OutputFolder =
            "Assets/_Game/Content/Maps/DalianSouth/Cells";

        private const string ToolSearchFolder =
            "Assets/_Game/Content/Tools";

        [MenuItem("Plant Game/Map/Import Dalian South Cells CSV")]
        public static void Import()
        {
            if (!File.Exists(CsvPath))
            {
                Debug.LogError("[MapCellCsvImporter] 找不到 CSV：" + CsvPath);
                return;
            }

            EnsureFolder(OutputFolder);

            Dictionary<string, ToolDefinition> toolLookup = LoadToolLookup();

            string[] lines = File.ReadAllLines(CsvPath);

            int importedCount = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string line = lines[i];

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (line.TrimStart().StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                List<string> columns = SplitCsvLine(line);

                if (columns.Count <= 0)
                {
                    continue;
                }

                if (columns[0] == "cellId")
                {
                    continue;
                }

                if (columns.Count < 14)
                {
                    Debug.LogWarning(
                        "[MapCellCsvImporter] 列数不足，已跳过。行号：" +
                        lineNumber +
                        "，列数：" +
                        columns.Count);

                    continue;
                }

                string cellId = columns[0].Trim();
                string mapId = columns[1].Trim();
                string cellCode = columns[2].Trim();
                string displayName = columns[3].Trim();

                if (!TryParseInt(columns[4], out int gridX))
                {
                    Debug.LogWarning("[MapCellCsvImporter] gridX 无效。行号：" + lineNumber);
                    continue;
                }

                if (!TryParseInt(columns[5], out int gridY))
                {
                    Debug.LogWarning("[MapCellCsvImporter] gridY 无效。行号：" + lineNumber);
                    continue;
                }

                if (!TryParseInt(columns[6], out int altitudeMeters))
                {
                    Debug.LogWarning("[MapCellCsvImporter] altitudeMeters 无效。行号：" + lineNumber);
                    continue;
                }

                if (!Enum.TryParse(columns[7], true, out MapTerrainType terrainType))
                {
                    Debug.LogWarning(
                        "[MapCellCsvImporter] terrainType 无效。行号：" +
                        lineNumber +
                        "，terrainType：" +
                        columns[7]);

                    continue;
                }

                if (!Enum.TryParse(columns[8], true, out MapRelicType relicType))
                {
                    Debug.LogWarning(
                        "[MapCellCsvImporter] relicType 无效。行号：" +
                        lineNumber +
                        "，relicType：" +
                        columns[8]);

                    continue;
                }

                string relicId = columns[9].Trim();
                string relicName = columns[10].Trim();

                bool isMainRelic = ParseBool(columns[11]);
                bool canGather = ParseBool(columns[12]);

                string allowedToolIdsText = columns[13].Trim();

                if (string.IsNullOrWhiteSpace(cellId))
                {
                    Debug.LogWarning("[MapCellCsvImporter] cellId 为空，已跳过。行号：" + lineNumber);
                    continue;
                }

                MapCellDefinition cellDefinition = LoadOrCreateCellDefinition(cellId);

                ApplyToCellDefinition(
                    cellDefinition,
                    cellId,
                    mapId,
                    cellCode,
                    displayName,
                    gridX,
                    gridY,
                    altitudeMeters,
                    terrainType,
                    relicType,
                    relicId,
                    relicName,
                    isMainRelic,
                    canGather,
                    allowedToolIdsText,
                    toolLookup);

                EditorUtility.SetDirty(cellDefinition);
                importedCount++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[MapCellCsvImporter] 地图格子导入完成。数量：" + importedCount);
        }

        private static MapCellDefinition LoadOrCreateCellDefinition(string cellId)
        {
            string assetPath = OutputFolder + "/" + BuildAssetFileName(cellId);

            MapCellDefinition cellDefinition =
                AssetDatabase.LoadAssetAtPath<MapCellDefinition>(assetPath);

            if (cellDefinition != null)
            {
                return cellDefinition;
            }

            cellDefinition = ScriptableObject.CreateInstance<MapCellDefinition>();
            AssetDatabase.CreateAsset(cellDefinition, assetPath);

            Debug.Log("[MapCellCsvImporter] 已创建地图格子资产：" + assetPath);

            return cellDefinition;
        }

        private static void ApplyToCellDefinition(
            MapCellDefinition cellDefinition,
            string cellId,
            string mapId,
            string cellCode,
            string displayName,
            int gridX,
            int gridY,
            int altitudeMeters,
            MapTerrainType terrainType,
            MapRelicType relicType,
            string relicId,
            string relicName,
            bool isMainRelic,
            bool canGather,
            string allowedToolIdsText,
            Dictionary<string, ToolDefinition> toolLookup)
        {
            SerializedObject serializedObject = new SerializedObject(cellDefinition);

            serializedObject.FindProperty("cellId").stringValue = cellId;
            serializedObject.FindProperty("mapId").stringValue = mapId;
            serializedObject.FindProperty("cellCode").stringValue = cellCode;
            serializedObject.FindProperty("displayName").stringValue = displayName;
            serializedObject.FindProperty("gridPosition").vector2IntValue = new Vector2Int(gridX, gridY);
            serializedObject.FindProperty("altitudeMeters").intValue = altitudeMeters;
            SetEnumProperty(serializedObject.FindProperty("terrainType"), terrainType);
            serializedObject.FindProperty("canGather").boolValue = canGather;

            ApplyRelic(
                serializedObject.FindProperty("relics"),
                relicType,
                relicId,
                relicName,
                isMainRelic);

            ApplyAllowedTools(
                serializedObject.FindProperty("allowedTools"),
                allowedToolIdsText,
                toolLookup);

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ApplyRelic(
            SerializedProperty relicsProperty,
            MapRelicType relicType,
            string relicId,
            string relicName,
            bool isMainRelic)
        {
            bool hasRelic =
                relicType != MapRelicType.None ||
                !string.IsNullOrWhiteSpace(relicId) ||
                !string.IsNullOrWhiteSpace(relicName);

            if (!hasRelic)
            {
                relicsProperty.arraySize = 0;
                return;
            }

            relicsProperty.arraySize = 1;

            SerializedProperty relicProperty = relicsProperty.GetArrayElementAtIndex(0);

            SetEnumProperty(
                relicProperty.FindPropertyRelative("relicType"),
                relicType);

            relicProperty.FindPropertyRelative("relicId").stringValue = relicId;
            relicProperty.FindPropertyRelative("displayName").stringValue = relicName;
            relicProperty.FindPropertyRelative("isMainCell").boolValue = isMainRelic;
        }

        private static void ApplyAllowedTools(
            SerializedProperty allowedToolsProperty,
            string allowedToolIdsText,
            Dictionary<string, ToolDefinition> toolLookup)
        {
            if (string.IsNullOrWhiteSpace(allowedToolIdsText))
            {
                allowedToolsProperty.arraySize = 0;
                return;
            }

            string[] toolIds = allowedToolIdsText.Split(
                new[] { ';', '|', '/' },
                StringSplitOptions.RemoveEmptyEntries);

            List<ToolDefinition> tools = new List<ToolDefinition>();

            for (int i = 0; i < toolIds.Length; i++)
            {
                string toolId = toolIds[i].Trim();

                if (string.IsNullOrWhiteSpace(toolId))
                {
                    continue;
                }

                if (!toolLookup.TryGetValue(toolId, out ToolDefinition tool))
                {
                    Debug.LogWarning("[MapCellCsvImporter] 找不到 ToolDefinition：" + toolId);
                    continue;
                }

                tools.Add(tool);
            }

            allowedToolsProperty.arraySize = tools.Count;

            for (int i = 0; i < tools.Count; i++)
            {
                allowedToolsProperty.GetArrayElementAtIndex(i).objectReferenceValue = tools[i];
            }
        }

        private static Dictionary<string, ToolDefinition> LoadToolLookup()
        {
            Dictionary<string, ToolDefinition> lookup = new Dictionary<string, ToolDefinition>();

            string[] guids = AssetDatabase.FindAssets(
                "t:ToolDefinition",
                new[] { ToolSearchFolder });

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                ToolDefinition tool = AssetDatabase.LoadAssetAtPath<ToolDefinition>(path);

                if (tool == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(tool.Id))
                {
                    Debug.LogWarning("[MapCellCsvImporter] ToolDefinition 缺少 Id：" + path);
                    continue;
                }

                if (lookup.ContainsKey(tool.Id))
                {
                    Debug.LogWarning("[MapCellCsvImporter] 重复 Tool Id：" + tool.Id);
                    continue;
                }

                lookup.Add(tool.Id, tool);
            }

            return lookup;
        }

        private static void SetEnumProperty<TEnum>(
            SerializedProperty property,
            TEnum value)
            where TEnum : Enum
        {
            string targetName = value.ToString();

            for (int i = 0; i < property.enumNames.Length; i++)
            {
                if (property.enumNames[i] == targetName)
                {
                    property.enumValueIndex = i;
                    return;
                }
            }

            Debug.LogWarning(
                "[MapCellCsvImporter] 枚举字段没有找到：" +
                targetName +
                "，字段：" +
                property.name);
        }

        private static bool TryParseInt(string value, out int result)
        {
            return int.TryParse(value.Trim(), out result);
        }

        private static bool ParseBool(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string normalized = value.Trim().ToLowerInvariant();

            return normalized == "true" ||
                   normalized == "1" ||
                   normalized == "yes" ||
                   normalized == "y";
        }

        private static string BuildAssetFileName(string cellId)
        {
            string[] parts = cellId.Split('_');

            for (int i = 0; i < parts.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(parts[i]))
                {
                    continue;
                }

                string part = parts[i].Trim();

                if (part.Length <= 1)
                {
                    parts[i] = part.ToUpperInvariant();
                    continue;
                }

                parts[i] = char.ToUpperInvariant(part[0]) + part.Substring(1);
            }

            return "Cell_" + string.Join("_", parts) + ".asset";
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string[] parts = folderPath.Split('/');
            string currentPath = parts[0];

            for (int i = 1; i < parts.Length; i++)
            {
                string nextPath = currentPath + "/" + parts[i];

                if (!AssetDatabase.IsValidFolder(nextPath))
                {
                    AssetDatabase.CreateFolder(currentPath, parts[i]);
                }

                currentPath = nextPath;
            }
        }

        private static List<string> SplitCsvLine(string line)
        {
            List<string> results = new List<string>();
            bool insideQuote = false;
            string current = string.Empty;

            for (int i = 0; i < line.Length; i++)
            {
                char character = line[i];

                if (character == '"')
                {
                    insideQuote = !insideQuote;
                    continue;
                }

                if (character == ',' && !insideQuote)
                {
                    results.Add(current);
                    current = string.Empty;
                    continue;
                }

                current += character;
            }

            results.Add(current);

            return results;
        }
    }
}