using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 工具把某种资源结算成某种产物形态的规则。
    ///
    /// 例子：
    /// 镰刀采 Plant 资源时：
    /// PlantCutting 权重 900
    /// BuddedCutting 权重 100
    ///
    /// 铲子采 Plant 资源时：
    /// WholePlant 权重 30
    /// PlantCutting 权重 70
    /// </summary>
    [Serializable]
    public sealed class GatherToolOutputFormRule
    {
        [SerializeField] private GatherOutputForm outputForm = GatherOutputForm.None;
        [SerializeField, Min(0)] private int weight = 100;

        [Header("Form / Quality Bonus")]
        [SerializeField, Range(-1f, 1f)] private float qualityBonus;
        [SerializeField, Range(0f, 1f)] private float intactFormChanceBonus;

        public GatherOutputForm OutputForm => outputForm;
        public int Weight => weight;
        public float QualityBonus => qualityBonus;
        public float IntactFormChanceBonus => intactFormChanceBonus;

        public bool IsValid
        {
            get
            {
                return outputForm != GatherOutputForm.None && weight > 0;
            }
        }

        public GatherToolOutputFormRule()
        {
        }

        public GatherToolOutputFormRule(
            GatherOutputForm outputForm,
            int weight,
            float qualityBonus,
            float intactFormChanceBonus)
        {
            this.outputForm = outputForm;
            this.weight = Mathf.Max(0, weight);
            this.qualityBonus = Mathf.Clamp(qualityBonus, -1f, 1f);
            this.intactFormChanceBonus = Mathf.Clamp01(intactFormChanceBonus);
        }

        public void EditorValidate()
        {
            weight = Mathf.Max(0, weight);
            qualityBonus = Mathf.Clamp(qualityBonus, -1f, 1f);
            intactFormChanceBonus = Mathf.Clamp01(intactFormChanceBonus);
        }
    }

    /// <summary>
    /// 工具针对某一类格子资源的采集规则。
    ///
    /// 例子：
    /// 铲子对 Soil 的效率高。
    /// 镰刀对 Plant 的效率高。
    /// 镰刀对 Soil 的效率为 0，表示不能有效采土。
    /// </summary>
    [Serializable]
    public sealed class GatherToolResourceHarvestRule
    {
        [Header("Resource")]
        [SerializeField] private GatherResourceType resourceType = GatherResourceType.None;
        [SerializeField] private bool canHarvest = true;

        [Header("Efficiency")]
        [SerializeField, Min(0f)] private float harvestEfficiencyMultiplier = 1f;

        [Header("Output Forms")]
        [SerializeField] private List<GatherToolOutputFormRule> outputFormRules = new List<GatherToolOutputFormRule>();

        public GatherResourceType ResourceType => resourceType;
        public bool CanHarvest => canHarvest && resourceType != GatherResourceType.None && harvestEfficiencyMultiplier > 0f;
        public float HarvestEfficiencyMultiplier => harvestEfficiencyMultiplier;
        public IReadOnlyList<GatherToolOutputFormRule> OutputFormRules => outputFormRules;

        public GatherToolResourceHarvestRule()
        {
        }

        public GatherToolResourceHarvestRule(
            GatherResourceType resourceType,
            bool canHarvest,
            float harvestEfficiencyMultiplier)
        {
            this.resourceType = resourceType;
            this.canHarvest = canHarvest;
            this.harvestEfficiencyMultiplier = Mathf.Max(0f, harvestEfficiencyMultiplier);
            outputFormRules = new List<GatherToolOutputFormRule>();
        }

        public void AddOutputFormRule(GatherToolOutputFormRule rule)
        {
            if (rule == null)
            {
                return;
            }

            if (outputFormRules == null)
            {
                outputFormRules = new List<GatherToolOutputFormRule>();
            }

            outputFormRules.Add(rule);
        }

        public GatherToolOutputFormRule GetBestOutputFormRule()
        {
            if (outputFormRules == null || outputFormRules.Count <= 0)
            {
                return null;
            }

            GatherToolOutputFormRule bestRule = null;

            for (int i = 0; i < outputFormRules.Count; i++)
            {
                GatherToolOutputFormRule rule = outputFormRules[i];

                if (rule == null || !rule.IsValid)
                {
                    continue;
                }

                if (bestRule == null || rule.Weight > bestRule.Weight)
                {
                    bestRule = rule;
                }
            }

            return bestRule;
        }

        /// <summary>
        /// 按权重随机选择一种产物形态。
        /// 正式调用会放在阶段 6-5 的 GatherHarvestCalculator 里。
        /// </summary>
        public GatherToolOutputFormRule RollOutputFormRule(System.Random random)
        {
            if (outputFormRules == null || outputFormRules.Count <= 0)
            {
                return null;
            }

            if (random == null)
            {
                random = new System.Random();
            }

            int totalWeight = 0;

            for (int i = 0; i < outputFormRules.Count; i++)
            {
                GatherToolOutputFormRule rule = outputFormRules[i];

                if (rule == null || !rule.IsValid)
                {
                    continue;
                }

                totalWeight += rule.Weight;
            }

            if (totalWeight <= 0)
            {
                return null;
            }

            int roll = random.Next(0, totalWeight);
            int currentWeight = 0;

            for (int i = 0; i < outputFormRules.Count; i++)
            {
                GatherToolOutputFormRule rule = outputFormRules[i];

                if (rule == null || !rule.IsValid)
                {
                    continue;
                }

                currentWeight += rule.Weight;

                if (roll < currentWeight)
                {
                    return rule;
                }
            }

            return null;
        }

        public void EditorValidate()
        {
            harvestEfficiencyMultiplier = Mathf.Max(0f, harvestEfficiencyMultiplier);

            if (outputFormRules == null)
            {
                outputFormRules = new List<GatherToolOutputFormRule>();
            }

            for (int i = 0; i < outputFormRules.Count; i++)
            {
                if (outputFormRules[i] != null)
                {
                    outputFormRules[i].EditorValidate();
                }
            }
        }
    }
}