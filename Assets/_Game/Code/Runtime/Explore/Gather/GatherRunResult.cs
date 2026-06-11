using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 采集小游戏中消耗的道具记录。
    /// 
    /// 注意：
    /// 这里保存 itemId，而不是 ItemDefinition。
    /// 因为这个数据以后要写入 SaveSystem 的 JSON。
    /// </summary>
    [Serializable]
    public sealed class GatherConsumedItemRecord
    {
        [SerializeField] private string itemId;
        [SerializeField] private int amount;

        public string ItemId => itemId;
        public int Amount => amount;

        public GatherConsumedItemRecord()
        {
        }

        public GatherConsumedItemRecord(string itemId, int amount)
        {
            this.itemId = itemId;
            this.amount = Mathf.Max(0, amount);
        }

        public void AddAmount(int addAmount)
        {
            if (addAmount <= 0)
            {
                return;
            }

            amount += addAmount;
        }
    }

    /// <summary>
    /// 一次采集小游戏的运行结果。
    /// 
    /// 这个类只描述小游戏结果，不直接决定奖励。
    /// 奖励要由后面的 GatherHarvestCalculator 结算。
    /// </summary>
    [Serializable]
    public sealed class GatherRunResult
    {
        [SerializeField] private string toolId;
        [SerializeField] private GatherMiniGameType miniGameType;
        [SerializeField] private int score;
        [SerializeField] private GatherRating rating;
        [SerializeField] private bool completed;
        [SerializeField] private float durationSeconds;
        [SerializeField] private List<GatherConsumedItemRecord> consumedItems = new List<GatherConsumedItemRecord>();

        public string ToolId => toolId;
        public GatherMiniGameType MiniGameType => miniGameType;
        public int Score => score;
        public GatherRating Rating => rating;
        public bool Completed => completed;
        public float DurationSeconds => durationSeconds;
        public IReadOnlyList<GatherConsumedItemRecord> ConsumedItems => consumedItems;

        /// <summary>
        /// 本次小游戏一共消耗了多少个道具。
        /// 快捷结算记录会优先选择这个值更小的记录。
        /// </summary>
        public int TotalConsumedItemCount
        {
            get
            {
                int total = 0;

                for (int i = 0; i < consumedItems.Count; i++)
                {
                    total += consumedItems[i].Amount;
                }

                return total;
            }
        }

        /// <summary>
        /// 是否可以作为快捷结算记录。
        /// 失败、未完成、没有工具、没有评分的结果都不能记录。
        /// </summary>
        public bool CanBeShortcutRecord
        {
            get
            {
                return completed
                    && !string.IsNullOrWhiteSpace(toolId)
                    && rating != GatherRating.None;
            }
        }

        public GatherRunResult()
        {
        }

        public GatherRunResult(
            string toolId,
            GatherMiniGameType miniGameType,
            int score,
            GatherRating rating,
            bool completed,
            float durationSeconds)
        {
            this.toolId = toolId;
            this.miniGameType = miniGameType;
            this.score = Mathf.Max(0, score);
            this.rating = rating;
            this.completed = completed;
            this.durationSeconds = Mathf.Max(0f, durationSeconds);
            consumedItems = new List<GatherConsumedItemRecord>();
        }

        public void AddConsumedItem(string itemId, int amount)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            if (amount <= 0)
            {
                return;
            }

            GatherConsumedItemRecord existingRecord = FindConsumedItem(itemId);

            if (existingRecord != null)
            {
                existingRecord.AddAmount(amount);
                return;
            }

            consumedItems.Add(new GatherConsumedItemRecord(itemId, amount));
        }

        public int GetConsumedAmount(string itemId)
        {
            GatherConsumedItemRecord record = FindConsumedItem(itemId);

            if (record == null)
            {
                return 0;
            }

            return record.Amount;
        }

        public bool IsSameShortcutGroup(GatherRunResult other)
        {
            if (other == null)
            {
                return false;
            }

            return toolId == other.toolId
                   && miniGameType == other.miniGameType
                   && rating == other.rating;
        }

        /// <summary>
        /// 判断当前结果是否比旧记录更适合作为快捷结算记录。
        /// 
        /// 规则：
        /// 1. 必须是同一个工具、同一个小游戏、同一个评分
        /// 2. 优先选择道具消耗更少的记录
        /// 3. 如果道具消耗一样，选择分数更高的记录
        /// 4. 如果分数也一样，选择耗时更短的记录
        /// </summary>
        public bool IsBetterShortcutRecordThan(GatherRunResult oldRecord)
        {
            if (!CanBeShortcutRecord)
            {
                return false;
            }

            if (oldRecord == null)
            {
                return true;
            }

            if (!IsSameShortcutGroup(oldRecord))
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

        private GatherConsumedItemRecord FindConsumedItem(string itemId)
        {
            for (int i = 0; i < consumedItems.Count; i++)
            {
                if (consumedItems[i].ItemId == itemId)
                {
                    return consumedItems[i];
                }
            }

            return null;
        }
    }
}