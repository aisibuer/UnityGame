using System.Collections.Generic;
using PlantGame.Save;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    public static class GatherShortcutRecordSystem
    {
        public static bool TryRecord(GatherRunResult runResult)
        {
            if (runResult == null)
            {
                return false;
            }

            if (!runResult.CanBeShortcutRecord)
            {
                return false;
            }

            if (SaveSystem.Instance == null || SaveSystem.Instance.CurrentSave == null)
            {
                Debug.LogWarning("[GatherShortcutRecordSystem] SaveSystem 不存在，无法记录快捷结算。");
                return false;
            }

            List<GatherShortcutSaveData> records = SaveSystem.Instance.CurrentSave.gatherShortcutRecords;

            if (records == null)
            {
                records = new List<GatherShortcutSaveData>();
                SaveSystem.Instance.CurrentSave.gatherShortcutRecords = records;
            }

            GatherShortcutSaveData newRecord = GatherShortcutSaveData.FromRunResult(runResult);

            if (newRecord == null || !newRecord.IsValid)
            {
                return false;
            }

            int existingIndex = FindRecordIndex(
                records,
                newRecord.toolId,
                newRecord.miniGameType,
                newRecord.rating);

            if (existingIndex < 0)
            {
                records.Add(newRecord);
                SaveSystem.Instance.Save();

                Debug.Log(
                    "[GatherShortcutRecordSystem] 新增快捷结算记录：" +
                    newRecord.toolId +
                    " / " +
                    newRecord.miniGameType +
                    " / " +
                    newRecord.rating +
                    " / 道具消耗=" +
                    newRecord.TotalConsumedItemCount);

                return true;
            }

            GatherShortcutSaveData oldRecord = records[existingIndex];

            if (!newRecord.IsBetterThan(oldRecord))
            {
                Debug.Log(
                    "[GatherShortcutRecordSystem] 当前成绩没有刷新快捷结算记录：" +
                    newRecord.toolId +
                    " / " +
                    newRecord.rating);

                return false;
            }

            records[existingIndex] = newRecord;
            SaveSystem.Instance.Save();

            Debug.Log(
                "[GatherShortcutRecordSystem] 已刷新快捷结算记录：" +
                newRecord.toolId +
                " / " +
                newRecord.miniGameType +
                " / " +
                newRecord.rating +
                " / 道具消耗=" +
                newRecord.TotalConsumedItemCount);

            return true;
        }

        public static bool TryGetRecord(
            string toolId,
            GatherMiniGameType miniGameType,
            GatherRating rating,
            out GatherShortcutSaveData record)
        {
            record = null;

            if (SaveSystem.Instance == null || SaveSystem.Instance.CurrentSave == null)
            {
                return false;
            }

            List<GatherShortcutSaveData> records = SaveSystem.Instance.CurrentSave.gatherShortcutRecords;

            if (records == null)
            {
                return false;
            }

            int index = FindRecordIndex(records, toolId, miniGameType, rating);

            if (index < 0)
            {
                return false;
            }

            record = records[index];
            return record != null && record.IsValid;
        }

        public static bool HasRecord(
            string toolId,
            GatherMiniGameType miniGameType,
            GatherRating rating)
        {
            return TryGetRecord(toolId, miniGameType, rating, out _);
        }

        private static int FindRecordIndex(
            List<GatherShortcutSaveData> records,
            string toolId,
            GatherMiniGameType miniGameType,
            GatherRating rating)
        {
            if (records == null)
            {
                return -1;
            }

            for (int i = 0; i < records.Count; i++)
            {
                GatherShortcutSaveData record = records[i];

                if (record == null)
                {
                    continue;
                }

                if (record.IsSameGroup(toolId, miniGameType, rating))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}