using System;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 一个评分对应的采集修正。
    ///
    /// 例子：
    /// C 评分采走 20% 资源。
    /// A 评分采走 50% 资源。
    /// SS 评分采走 90% 资源。
    /// </summary>
    [Serializable]
    public sealed class GatherRatingHarvestModifier
    {
        [Header("Rating")]
        [SerializeField] private GatherRating rating = GatherRating.C;

        [Header("Harvest Amount")]
        [Tooltip("这个评分能从目标资源里采走的基础百分比。0.5 表示 50%。")]
        [SerializeField, Range(0f, 1f)] private float harvestPercent = 0.2f;

        [Tooltip("如果计算出来不足 1 个，但格子里还有资源，是否至少采 1 个。")]
        [SerializeField] private bool takeAtLeastOneIfAvailable = true;

        [Header("Quality")]
        [Tooltip("品质修正。会加到格子资源的 baseQuality 上。")]
        [SerializeField, Range(-1f, 1f)] private float qualityBonus;

        [Tooltip("这个评分最低可以结算出的品质。")]
        [SerializeField] private GatherItemQuality minimumQuality = GatherItemQuality.Damaged;

        [Header("Rare / Intact Form")]
        [Tooltip("稀有形态权重倍率。影响整株植物、带花苞枝条、完整昆虫等形态。")]
        [SerializeField, Min(0f)] private float rareOutputFormWeightMultiplier = 1f;

        [Tooltip("完整形态概率额外加成。用于整株植物、完整昆虫这类结果。")]
        [SerializeField, Range(0f, 1f)] private float intactFormChanceBonus;

        public GatherRating Rating => rating;
        public float HarvestPercent => harvestPercent;
        public bool TakeAtLeastOneIfAvailable => takeAtLeastOneIfAvailable;
        public float QualityBonus => qualityBonus;
        public GatherItemQuality MinimumQuality => minimumQuality;
        public float RareOutputFormWeightMultiplier => rareOutputFormWeightMultiplier;
        public float IntactFormChanceBonus => intactFormChanceBonus;

        public GatherRatingHarvestModifier()
        {
        }

        public GatherRatingHarvestModifier(
            GatherRating rating,
            float harvestPercent,
            bool takeAtLeastOneIfAvailable,
            float qualityBonus,
            GatherItemQuality minimumQuality,
            float rareOutputFormWeightMultiplier,
            float intactFormChanceBonus)
        {
            this.rating = rating;
            this.harvestPercent = Mathf.Clamp01(harvestPercent);
            this.takeAtLeastOneIfAvailable = takeAtLeastOneIfAvailable;
            this.qualityBonus = Mathf.Clamp(qualityBonus, -1f, 1f);
            this.minimumQuality = minimumQuality;
            this.rareOutputFormWeightMultiplier = Mathf.Max(0f, rareOutputFormWeightMultiplier);
            this.intactFormChanceBonus = Mathf.Clamp01(intactFormChanceBonus);
        }

        public float CalculateFinalHarvestPercent(float toolEfficiencyMultiplier)
        {
            float safeToolEfficiency = Mathf.Max(0f, toolEfficiencyMultiplier);
            return Mathf.Clamp01(harvestPercent * safeToolEfficiency);
        }

        public float CalculateFinalQualityScore(float baseQuality, float toolQualityBonus)
        {
            return Mathf.Clamp01(baseQuality + toolQualityBonus + qualityBonus);
        }

        public float CalculateFinalIntactFormChance(float baseChance, float toolChanceBonus)
        {
            return Mathf.Clamp01(baseChance + toolChanceBonus + intactFormChanceBonus);
        }

        public void EditorValidate()
        {
            harvestPercent = Mathf.Clamp01(harvestPercent);
            qualityBonus = Mathf.Clamp(qualityBonus, -1f, 1f);
            rareOutputFormWeightMultiplier = Mathf.Max(0f, rareOutputFormWeightMultiplier);
            intactFormChanceBonus = Mathf.Clamp01(intactFormChanceBonus);
        }
    }
}