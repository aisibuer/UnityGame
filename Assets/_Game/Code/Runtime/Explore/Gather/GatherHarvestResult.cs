using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 正式采集失败原因。
    /// </summary>
    public enum GatherHarvestFailureReason
    {
        None = 0,

        MissingCellState = 10,
        MissingToolProfile = 20,
        MissingRatingProfile = 30,
        MissingRunResult = 40,

        RunNotCompleted = 50,
        RatingNone = 60,
        MiniGameMismatch = 70,

        CellDepleted = 80,
        NoHarvestableResource = 90
    }

    /// <summary>
    /// 一条采集奖励结果。
    ///
    /// 注意：
    /// 这里还不是最终背包 Item。
    /// 它描述的是：
    /// 某个格子资源，以某种形态、某种品质，被采出了多少。
    /// </summary>
    [Serializable]
    public sealed class GatherHarvestRewardResult
    {
        [SerializeField] private GatherResourceType resourceType;
        [SerializeField] private string resourceId;
        [SerializeField] private GatherOutputForm outputForm;
        [SerializeField] private GatherItemQuality quality;
        [SerializeField] private int amount;

        public GatherResourceType ResourceType => resourceType;
        public string ResourceId => resourceId;
        public GatherOutputForm OutputForm => outputForm;
        public GatherItemQuality Quality => quality;
        public int Amount => amount;

        public GatherHarvestRewardResult()
        {
        }

        public GatherHarvestRewardResult(
            GatherResourceType resourceType,
            string resourceId,
            GatherOutputForm outputForm,
            GatherItemQuality quality,
            int amount)
        {
            this.resourceType = resourceType;
            this.resourceId = resourceId;
            this.outputForm = outputForm;
            this.quality = quality;
            this.amount = Mathf.Max(0, amount);
        }

        public bool CanMergeWith(GatherHarvestRewardResult other)
        {
            if (other == null)
            {
                return false;
            }

            return resourceType == other.resourceType
                   && resourceId == other.resourceId
                   && outputForm == other.outputForm
                   && quality == other.quality;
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
    /// 一次正式采集结算结果。
    /// </summary>
    [Serializable]
    public sealed class GatherHarvestResult
    {
        [Header("State")]
        [SerializeField] private bool success;
        [SerializeField] private GatherHarvestFailureReason failureReason;
        [SerializeField] private string failureMessage;

        [Header("Context")]
        [SerializeField] private string cellId;
        [SerializeField] private string toolId;
        [SerializeField] private GatherMiniGameType miniGameType;
        [SerializeField] private GatherRating rating;
        [SerializeField] private int score;
        [SerializeField] private int fuelCost;

        [Header("Result")]
        [SerializeField] private bool cellDepletedAfterHarvest;
        [SerializeField] private List<GatherHarvestRewardResult> rewards = new List<GatherHarvestRewardResult>();

        public bool Success => success;
        public GatherHarvestFailureReason FailureReason => failureReason;
        public string FailureMessage => failureMessage;

        public string CellId => cellId;
        public string ToolId => toolId;
        public GatherMiniGameType MiniGameType => miniGameType;
        public GatherRating Rating => rating;
        public int Score => score;
        public int FuelCost => fuelCost;

        public bool CellDepletedAfterHarvest => cellDepletedAfterHarvest;
        public IReadOnlyList<GatherHarvestRewardResult> Rewards => rewards;

        public int TotalRewardAmount
        {
            get
            {
                int total = 0;

                if (rewards == null)
                {
                    return total;
                }

                for (int i = 0; i < rewards.Count; i++)
                {
                    if (rewards[i] != null)
                    {
                        total += rewards[i].Amount;
                    }
                }

                return total;
            }
        }

        public GatherHarvestResult()
        {
            rewards = new List<GatherHarvestRewardResult>();
        }

        public static GatherHarvestResult CreateFailure(
            GatherHarvestFailureReason failureReason,
            string failureMessage)
        {
            GatherHarvestResult result = new GatherHarvestResult
            {
                success = false,
                failureReason = failureReason,
                failureMessage = failureMessage,
                rewards = new List<GatherHarvestRewardResult>()
            };

            return result;
        }

        public static GatherHarvestResult CreateSuccess(
            string cellId,
            string toolId,
            GatherMiniGameType miniGameType,
            GatherRating rating,
            int score,
            int fuelCost)
        {
            GatherHarvestResult result = new GatherHarvestResult
            {
                success = true,
                failureReason = GatherHarvestFailureReason.None,
                failureMessage = string.Empty,
                cellId = cellId,
                toolId = toolId,
                miniGameType = miniGameType,
                rating = rating,
                score = Mathf.Max(0, score),
                fuelCost = Mathf.Max(0, fuelCost),
                rewards = new List<GatherHarvestRewardResult>()
            };

            return result;
        }

        public void SetCellDepletedAfterHarvest(bool depleted)
        {
            cellDepletedAfterHarvest = depleted;
        }

        public void AddReward(GatherHarvestRewardResult reward)
        {
            if (reward == null)
            {
                return;
            }

            if (reward.Amount <= 0)
            {
                return;
            }

            if (rewards == null)
            {
                rewards = new List<GatherHarvestRewardResult>();
            }

            for (int i = 0; i < rewards.Count; i++)
            {
                if (rewards[i].CanMergeWith(reward))
                {
                    rewards[i].AddAmount(reward.Amount);
                    return;
                }
            }

            rewards.Add(reward);
        }
    }
}