using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 采集评分倍率配置。
    ///
    /// 它负责回答：
    /// C/B/A/S/SS 分别能采走多少资源？
    /// 每个评分对品质有什么影响？
    /// 每个评分对稀有形态有什么影响？
    /// </summary>
    [CreateAssetMenu(
        fileName = "GatherRatingHarvest_NewProfile",
        menuName = "Plant Game/Gather/Rating Harvest Profile")]
    public sealed class GatherRatingHarvestProfile : ScriptableObject
    {
        [Header("Rating Modifiers")]
        [SerializeField] private List<GatherRatingHarvestModifier> ratingModifiers = new List<GatherRatingHarvestModifier>();

        public IReadOnlyList<GatherRatingHarvestModifier> RatingModifiers => ratingModifiers;

        public GatherRatingHarvestModifier GetModifier(GatherRating rating)
        {
            if (ratingModifiers == null || ratingModifiers.Count <= 0)
            {
                FillDefaultModifiers();
            }

            for (int i = 0; i < ratingModifiers.Count; i++)
            {
                GatherRatingHarvestModifier modifier = ratingModifiers[i];

                if (modifier == null)
                {
                    continue;
                }

                if (modifier.Rating == rating)
                {
                    return modifier;
                }
            }

            return CreateFallbackModifier(rating);
        }

        public float CalculateFinalHarvestPercent(
            GatherRating rating,
            float toolEfficiencyMultiplier)
        {
            GatherRatingHarvestModifier modifier = GetModifier(rating);
            return modifier.CalculateFinalHarvestPercent(toolEfficiencyMultiplier);
        }

        public GatherItemQuality EvaluateQuality(
            GatherRating rating,
            float baseQuality,
            float toolQualityBonus)
        {
            GatherRatingHarvestModifier modifier = GetModifier(rating);
            float qualityScore = modifier.CalculateFinalQualityScore(baseQuality, toolQualityBonus);

            GatherItemQuality quality = ConvertQualityScoreToTier(qualityScore);

            if (quality < modifier.MinimumQuality)
            {
                quality = modifier.MinimumQuality;
            }

            return quality;
        }

        public float CalculateFinalIntactFormChance(
            GatherRating rating,
            float baseChance,
            float toolChanceBonus)
        {
            GatherRatingHarvestModifier modifier = GetModifier(rating);
            return modifier.CalculateFinalIntactFormChance(baseChance, toolChanceBonus);
        }

        /// <summary>
        /// 计算某个产物形态在指定评分下的最终权重。
        ///
        /// 例如：
        /// WholePlant / BuddedCutting / WholeInsect 属于稀有形态，
        /// S 和 SS 评分会提高它们的权重。
        /// </summary>
        public int CalculateOutputFormWeight(
            GatherRating rating,
            GatherOutputForm outputForm,
            int baseWeight)
        {
            if (baseWeight <= 0)
            {
                return 0;
            }

            GatherRatingHarvestModifier modifier = GetModifier(rating);

            if (!IsRareOutputForm(outputForm))
            {
                return baseWeight;
            }

            return Mathf.Max(
                0,
                Mathf.RoundToInt(baseWeight * modifier.RareOutputFormWeightMultiplier));
        }

        public bool ShouldTakeAtLeastOneIfAvailable(GatherRating rating)
        {
            GatherRatingHarvestModifier modifier = GetModifier(rating);
            return modifier.TakeAtLeastOneIfAvailable;
        }

        private static GatherItemQuality ConvertQualityScoreToTier(float qualityScore)
        {
            float safeScore = Mathf.Clamp01(qualityScore);

            if (safeScore >= 0.9f)
            {
                return GatherItemQuality.Perfect;
            }

            if (safeScore >= 0.7f)
            {
                return GatherItemQuality.Excellent;
            }

            if (safeScore >= 0.5f)
            {
                return GatherItemQuality.Good;
            }

            if (safeScore >= 0.25f)
            {
                return GatherItemQuality.Normal;
            }

            return GatherItemQuality.Damaged;
        }

        private static bool IsRareOutputForm(GatherOutputForm outputForm)
        {
            return outputForm == GatherOutputForm.WholePlant
                   || outputForm == GatherOutputForm.BuddedCutting
                   || outputForm == GatherOutputForm.WholeInsect;
        }

        private static GatherRatingHarvestModifier CreateFallbackModifier(GatherRating rating)
        {
            return new GatherRatingHarvestModifier(
                rating,
                0.2f,
                true,
                0f,
                GatherItemQuality.Damaged,
                1f,
                0f);
        }

        private void Reset()
        {
            FillDefaultModifiers();
        }

        private void OnValidate()
        {
            if (ratingModifiers == null)
            {
                ratingModifiers = new List<GatherRatingHarvestModifier>();
            }

            if (ratingModifiers.Count <= 0)
            {
                FillDefaultModifiers();
            }

            for (int i = 0; i < ratingModifiers.Count; i++)
            {
                if (ratingModifiers[i] != null)
                {
                    ratingModifiers[i].EditorValidate();
                }
            }
        }

        [ContextMenu("Fill Default Modifiers")]
        private void FillDefaultModifiers()
        {
            ratingModifiers = new List<GatherRatingHarvestModifier>
            {
                new GatherRatingHarvestModifier(
                    GatherRating.C,
                    0.20f,
                    true,
                    -0.15f,
                    GatherItemQuality.Damaged,
                    0.60f,
                    0f),

                new GatherRatingHarvestModifier(
                    GatherRating.B,
                    0.35f,
                    true,
                    -0.05f,
                    GatherItemQuality.Normal,
                    0.90f,
                    0.01f),

                new GatherRatingHarvestModifier(
                    GatherRating.A,
                    0.50f,
                    true,
                    0.05f,
                    GatherItemQuality.Normal,
                    1.20f,
                    0.02f),

                new GatherRatingHarvestModifier(
                    GatherRating.S,
                    0.70f,
                    true,
                    0.15f,
                    GatherItemQuality.Good,
                    1.80f,
                    0.04f),

                new GatherRatingHarvestModifier(
                    GatherRating.SS,
                    0.90f,
                    true,
                    0.25f,
                    GatherItemQuality.Excellent,
                    2.60f,
                    0.08f)
            };
        }
    }
}