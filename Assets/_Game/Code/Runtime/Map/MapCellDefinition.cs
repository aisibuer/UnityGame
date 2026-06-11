using System;
using System.Collections.Generic;
using PlantGame.Data;
using UnityEngine;

namespace PlantGame.Runtime.Map
{
    [Serializable]
    public sealed class MapCellRelicInfo
    {
        [SerializeField] private MapRelicType relicType = MapRelicType.None;
        [SerializeField] private string relicId;
        [SerializeField] private string displayName;
        [SerializeField] private bool isMainCell;

        public MapRelicType RelicType
        {
            get { return relicType; }
        }

        public string RelicId
        {
            get { return relicId; }
        }

        public string DisplayName
        {
            get { return displayName; }
        }

        public bool IsMainCell
        {
            get { return isMainCell; }
        }

        public bool HasRelic
        {
            get
            {
                return relicType != MapRelicType.None ||
                       !string.IsNullOrWhiteSpace(relicId) ||
                       !string.IsNullOrWhiteSpace(displayName);
            }
        }

        public void EditorValidate()
        {
            relicId = CleanId(relicId);

            if (string.IsNullOrWhiteSpace(displayName) && !string.IsNullOrWhiteSpace(relicId))
            {
                displayName = relicId;
            }
        }

        private static string CleanId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Trim();
        }
    }

    [CreateAssetMenu(
        fileName = "Cell_NewMapCell",
        menuName = "Plant Game/Map/Map Cell Definition")]
    public sealed class MapCellDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string cellId = "dalian_south_A01";
        [SerializeField] private string mapId = "dalian_south";
        [SerializeField] private string cellCode = "A01";
        [SerializeField] private string displayName = "南中区 A01";

        [Header("Grid")]
        [SerializeField] private Vector2Int gridPosition;
        [SerializeField] private int altitudeMeters;

        [Header("Fixed Environment")]
        [SerializeField] private MapTerrainType terrainType = MapTerrainType.UrbanRuins;
        [SerializeField] private List<MapCellRelicInfo> relics = new List<MapCellRelicInfo>();

        [Header("Gather")]
        [SerializeField] private bool canGather = true;

        [Tooltip("为空表示不限制工具。填了工具后，只有列表里的工具可以在这个格子采集。")]
        [SerializeField] private List<ToolDefinition> allowedTools = new List<ToolDefinition>();

        public string CellId
        {
            get { return cellId; }
        }

        public string MapId
        {
            get { return mapId; }
        }

        public string CellCode
        {
            get { return cellCode; }
        }

        public string DisplayName
        {
            get { return displayName; }
        }

        public Vector2Int GridPosition
        {
            get { return gridPosition; }
        }

        public int AltitudeMeters
        {
            get { return altitudeMeters; }
        }

        public MapTerrainType TerrainType
        {
            get { return terrainType; }
        }

        public IReadOnlyList<MapCellRelicInfo> Relics
        {
            get { return relics; }
        }

        public bool CanGather
        {
            get { return canGather; }
        }

        public IReadOnlyList<ToolDefinition> AllowedTools
        {
            get { return allowedTools; }
        }

        public bool HasRelic
        {
            get
            {
                if (relics == null)
                {
                    return false;
                }

                for (int i = 0; i < relics.Count; i++)
                {
                    if (relics[i] != null && relics[i].HasRelic)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public bool IsToolAllowed(ToolDefinition tool)
        {
            if (!canGather)
            {
                return false;
            }

            if (allowedTools == null || allowedTools.Count <= 0)
            {
                return true;
            }

            if (tool == null)
            {
                return false;
            }

            for (int i = 0; i < allowedTools.Count; i++)
            {
                if (allowedTools[i] == tool)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnValidate()
        {
            mapId = CleanId(mapId);
            cellCode = CleanCode(cellCode);
            cellId = CleanId(cellId);

            if (string.IsNullOrWhiteSpace(cellId) &&
                !string.IsNullOrWhiteSpace(mapId) &&
                !string.IsNullOrWhiteSpace(cellCode))
            {
                cellId = mapId + "_" + cellCode;
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = cellId;
            }

            altitudeMeters = Mathf.Clamp(altitudeMeters, -500, 9000);

            if (relics == null)
            {
                relics = new List<MapCellRelicInfo>();
            }

            for (int i = 0; i < relics.Count; i++)
            {
                if (relics[i] != null)
                {
                    relics[i].EditorValidate();
                }
            }

            if (allowedTools == null)
            {
                allowedTools = new List<ToolDefinition>();
            }
        }

        private static string CleanId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Trim();
        }

        private static string CleanCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Trim().ToUpperInvariant();
        }
    }
}