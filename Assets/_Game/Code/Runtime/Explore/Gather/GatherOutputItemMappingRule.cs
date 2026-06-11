using System;
using UnityEngine;
using PlantGame.Data;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 一条“采集结果 → 背包物品”的映射规则。
    ///
    /// 例如：
    /// Plant / rose_double_delight / PlantCutting
    /// → Item_Rose_DoubleDelight
    /// </summary>
    [Serializable]
    public sealed class GatherOutputItemMappingRule
    {
        [Header("Gather Result Match")]
        [SerializeField] private GatherResourceType resourceType = GatherResourceType.None;
        [SerializeField] private string resourceId;
        [SerializeField] private GatherOutputForm outputForm = GatherOutputForm.None;
        [SerializeField] private GatherItemQuality minimumQuality = GatherItemQuality.Damaged;

        [Header("Inventory Item")]
        [SerializeField] private ItemDefinition itemDefinition;

        [Header("Priority")]
        [Tooltip("多条规则同时匹配时，优先使用 Priority 更高的规则。")]
        [SerializeField] private int priority;

        public GatherResourceType ResourceType => resourceType;
        public string ResourceId => resourceId;
        public GatherOutputForm OutputForm => outputForm;
        public GatherItemQuality MinimumQuality => minimumQuality;
        public ItemDefinition ItemDefinition => itemDefinition;
        public int Priority => priority;

        public bool IsValid
        {
            get
            {
                return itemDefinition != null
                       && resourceType != GatherResourceType.None
                       && outputForm != GatherOutputForm.None;
            }
        }

        public GatherOutputItemMappingRule()
        {
        }

        public GatherOutputItemMappingRule(
            GatherResourceType resourceType,
            string resourceId,
            GatherOutputForm outputForm,
            GatherItemQuality minimumQuality,
            ItemDefinition itemDefinition,
            int priority)
        {
            this.resourceType = resourceType;
            this.resourceId = resourceId;
            this.outputForm = outputForm;
            this.minimumQuality = minimumQuality;
            this.itemDefinition = itemDefinition;
            this.priority = priority;

            EditorValidate();
        }

        public bool Matches(GatherHarvestRewardResult reward)
        {
            if (!IsValid)
            {
                return false;
            }

            if (reward == null)
            {
                return false;
            }

            if (reward.ResourceType != resourceType)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(resourceId)
                && reward.ResourceId != resourceId)
            {
                return false;
            }

            if (reward.OutputForm != outputForm)
            {
                return false;
            }

            if (reward.Quality < minimumQuality)
            {
                return false;
            }

            return true;
        }

        public int GetMatchScore()
        {
            int score = 0;

            if (resourceType != GatherResourceType.None)
            {
                score += 100;
            }

            if (!string.IsNullOrWhiteSpace(resourceId))
            {
                score += 100;
            }

            if (outputForm != GatherOutputForm.None)
            {
                score += 100;
            }

            score += (int)minimumQuality;
            score += priority;

            return score;
        }

        public void EditorValidate()
        {
            if (resourceId != null)
            {
                resourceId = resourceId.Trim();
            }
        }
    }

    /// <summary>
    /// 映射完成后的背包奖励。
    ///
    /// 这一步已经从：
    /// resourceId + outputForm + quality
    /// 转成：
    /// ItemDefinition + amount
    /// </summary>
    [Serializable]
    public sealed class GatherResolvedItemReward
    {
        [SerializeField] private ItemDefinition itemDefinition;
        [SerializeField] private int amount;

        [Header("Source Info")]
        [SerializeField] private GatherResourceType sourceResourceType;
        [SerializeField] private string sourceResourceId;
        [SerializeField] private GatherOutputForm sourceOutputForm;
        [SerializeField] private GatherItemQuality sourceQuality;

        public ItemDefinition ItemDefinition => itemDefinition;
        public int Amount => amount;
        public GatherResourceType SourceResourceType => sourceResourceType;
        public string SourceResourceId => sourceResourceId;
        public GatherOutputForm SourceOutputForm => sourceOutputForm;
        public GatherItemQuality SourceQuality => sourceQuality;

        public GatherResolvedItemReward()
        {
        }

        public GatherResolvedItemReward(
            ItemDefinition itemDefinition,
            int amount,
            GatherResourceType sourceResourceType,
            string sourceResourceId,
            GatherOutputForm sourceOutputForm,
            GatherItemQuality sourceQuality)
        {
            this.itemDefinition = itemDefinition;
            this.amount = Mathf.Max(0, amount);
            this.sourceResourceType = sourceResourceType;
            this.sourceResourceId = sourceResourceId;
            this.sourceOutputForm = sourceOutputForm;
            this.sourceQuality = sourceQuality;
        }
    }
}