using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    [Serializable]
    public sealed class GatherShortcutConsumedItemSaveData
    {
        public string itemId;
        public int amount;

        public GatherShortcutConsumedItemSaveData()
        {
        }

        public GatherShortcutConsumedItemSaveData(string itemId, int amount)
        {
            this.itemId = itemId;
            this.amount = Mathf.Max(0, amount);
        }
    }

    [Serializable]
    public sealed class GatherShortcutSaveData
    {
        public string toolId;
        public GatherMiniGameType miniGameType;
        public GatherRating rating;
        public int score;
        public float durationSeconds;
        public List<GatherShortcutConsumedItemSaveData> consumedItems = new List<GatherShortcutConsumedItemSaveData>();

        public int TotalConsumedItemCount
        {
            get
            {
                int total = 0;

                if (consumedItems == null)
                {
                    return total;
                }

                for (int i = 0; i < consumedItems.Count; i++)
                {
                    GatherShortcutConsumedItemSaveData item = consumedItems[i];

                    if (item != null)
                    {
                        total += item.amount;
                    }
                }

                return total;
            }
        }

        public bool IsValid
        {
            get
            {
                return !string.IsNullOrWhiteSpace(toolId)
                       && rating != GatherRating.None;
            }
        }

        public bool IsSameGroup(
            string targetToolId,
            GatherMiniGameType targetMiniGameType,
            GatherRating targetRating)
        {
            return toolId == targetToolId
                   && miniGameType == targetMiniGameType
                   && rating == targetRating;
        }

        public bool IsBetterThan(GatherShortcutSaveData oldRecord)
        {
            if (!IsValid)
            {
                return false;
            }

            if (oldRecord == null)
            {
                return true;
            }

            if (!IsSameGroup(oldRecord.toolId, oldRecord.miniGameType, oldRecord.rating))
            {
                return false;
            }

            if (TotalConsumedItemCount < oldRecord.TotalConsumedItemCount)
            {
                return true;
            }

            if (TotalConsumedItemCount > oldRecord.TotalConsumedItemCount)
            {
                return false;
            }

            if (score > oldRecord.score)
            {
                return true;
            }

            if (score < oldRecord.score)
            {
                return false;
            }

            return durationSeconds < oldRecord.durationSeconds;
        }

        public static GatherShortcutSaveData FromRunResult(GatherRunResult runResult)
        {
            if (runResult == null)
            {
                return null;
            }

            GatherShortcutSaveData saveData = new GatherShortcutSaveData
            {
                toolId = runResult.ToolId,
                miniGameType = runResult.MiniGameType,
                rating = runResult.Rating,
                score = runResult.Score,
                durationSeconds = runResult.DurationSeconds,
                consumedItems = new List<GatherShortcutConsumedItemSaveData>()
            };

            for (int i = 0; i < runResult.ConsumedItems.Count; i++)
            {
                GatherConsumedItemRecord consumedItem = runResult.ConsumedItems[i];

                if (consumedItem == null)
                {
                    continue;
                }

                saveData.consumedItems.Add(new GatherShortcutConsumedItemSaveData(
                    consumedItem.ItemId,
                    consumedItem.Amount));
            }

            return saveData;
        }

        public GatherRunResult ToRunResult(bool completed)
        {
            GatherRunResult runResult = new GatherRunResult(
                toolId,
                miniGameType,
                score,
                rating,
                completed,
                durationSeconds);

            if (consumedItems == null)
            {
                return runResult;
            }

            for (int i = 0; i < consumedItems.Count; i++)
            {
                GatherShortcutConsumedItemSaveData consumedItem = consumedItems[i];

                if (consumedItem == null)
                {
                    continue;
                }

                runResult.AddConsumedItem(consumedItem.itemId, consumedItem.amount);
            }

            return runResult;
        }
    }
}