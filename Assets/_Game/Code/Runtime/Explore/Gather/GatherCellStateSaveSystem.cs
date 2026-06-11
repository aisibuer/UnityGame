using System.Collections.Generic;
using PlantGame.Save;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    public static class GatherCellStateSaveSystem
    {
        public static bool SaveCell(GatherCellResourceState cellState, bool saveImmediately = true)
        {
            if (cellState == null)
            {
                Debug.LogWarning("[GatherCellStateSaveSystem] cellState 为空，无法保存格子库存。");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cellState.CellId))
            {
                Debug.LogWarning("[GatherCellStateSaveSystem] cellId 为空，无法保存格子库存。");
                return false;
            }

            if (SaveSystem.Instance == null || SaveSystem.Instance.CurrentSave == null)
            {
                Debug.LogWarning("[GatherCellStateSaveSystem] SaveSystem 不存在，无法保存格子库存。");
                return false;
            }

            List<GatherCellStateSaveData> savedCells = EnsureSavedCellList();

            GatherCellStateSaveData saveData = GatherCellStateSaveData.FromRuntimeState(cellState);

            if (saveData == null || !saveData.IsValid)
            {
                return false;
            }

            int existingIndex = FindCellIndex(savedCells, saveData.cellId);

            if (existingIndex >= 0)
            {
                savedCells[existingIndex] = saveData;
            }
            else
            {
                savedCells.Add(saveData);
            }

            if (saveImmediately)
            {
                SaveSystem.Instance.Save();
            }

            Debug.Log(
                "[GatherCellStateSaveSystem] 已保存采集格子库存：" +
                saveData.cellId +
                "，资源组数量=" +
                saveData.resourceStacks.Count);

            return true;
        }

        public static bool TryLoadCell(string cellId, out GatherCellResourceState cellState)
        {
            cellState = null;

            if (string.IsNullOrWhiteSpace(cellId))
            {
                return false;
            }

            if (SaveSystem.Instance == null || SaveSystem.Instance.CurrentSave == null)
            {
                return false;
            }

            List<GatherCellStateSaveData> savedCells =
                SaveSystem.Instance.CurrentSave.gatherCellStates;

            if (savedCells == null)
            {
                return false;
            }

            int index = FindCellIndex(savedCells, cellId);

            if (index < 0)
            {
                return false;
            }

            GatherCellStateSaveData saveData = savedCells[index];

            if (saveData == null || !saveData.IsValid)
            {
                return false;
            }

            cellState = saveData.ToRuntimeState();

            Debug.Log(
                "[GatherCellStateSaveSystem] 已读取采集格子库存：" +
                cellId +
                "，资源组数量=" +
                saveData.resourceStacks.Count);

            return true;
        }

        public static bool HasCell(string cellId)
        {
            if (string.IsNullOrWhiteSpace(cellId))
            {
                return false;
            }

            if (SaveSystem.Instance == null || SaveSystem.Instance.CurrentSave == null)
            {
                return false;
            }

            List<GatherCellStateSaveData> savedCells =
                SaveSystem.Instance.CurrentSave.gatherCellStates;

            return FindCellIndex(savedCells, cellId) >= 0;
        }

        public static bool DeleteCell(string cellId, bool saveImmediately = true)
        {
            if (string.IsNullOrWhiteSpace(cellId))
            {
                return false;
            }

            if (SaveSystem.Instance == null || SaveSystem.Instance.CurrentSave == null)
            {
                return false;
            }

            List<GatherCellStateSaveData> savedCells =
                SaveSystem.Instance.CurrentSave.gatherCellStates;

            int index = FindCellIndex(savedCells, cellId);

            if (index < 0)
            {
                return false;
            }

            savedCells.RemoveAt(index);

            if (saveImmediately)
            {
                SaveSystem.Instance.Save();
            }

            Debug.Log("[GatherCellStateSaveSystem] 已删除采集格子库存：" + cellId);

            return true;
        }

        private static List<GatherCellStateSaveData> EnsureSavedCellList()
        {
            if (SaveSystem.Instance.CurrentSave.gatherCellStates == null)
            {
                SaveSystem.Instance.CurrentSave.gatherCellStates =
                    new List<GatherCellStateSaveData>();
            }

            return SaveSystem.Instance.CurrentSave.gatherCellStates;
        }

        private static int FindCellIndex(
            List<GatherCellStateSaveData> savedCells,
            string cellId)
        {
            if (savedCells == null)
            {
                return -1;
            }

            for (int i = 0; i < savedCells.Count; i++)
            {
                GatherCellStateSaveData savedCell = savedCells[i];

                if (savedCell == null)
                {
                    continue;
                }

                if (savedCell.cellId == cellId)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}