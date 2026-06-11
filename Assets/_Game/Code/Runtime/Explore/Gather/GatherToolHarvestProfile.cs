using System.Collections.Generic;
using UnityEngine;
using PlantGame.Data;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 一个工具的正式采集规则配置。
    ///
    /// 例如：
    /// Tool_BasicShovel 对应 GatherProfile_BasicShovel
    /// Tool_BasicSickle 对应 GatherProfile_BasicSickle
    /// Tool_BasicHand 对应 GatherProfile_BasicHand
    /// </summary>
    [CreateAssetMenu(
        fileName = "GatherProfile_NewTool",
        menuName = "Plant Game/Gather/Tool Harvest Profile")]
    public sealed class GatherToolHarvestProfile : ScriptableObject
    {
        [Header("Tool")]
        [SerializeField] private ToolDefinition tool;

        [Header("Mini Game")]
        [SerializeField] private GatherMiniGameType miniGameType = GatherMiniGameType.None;

        [Header("Cost")]
        [SerializeField, Min(0)] private int baseFuelCost = 1;

        [Header("Resource Rules")]
        [SerializeField] private List<GatherToolResourceHarvestRule> resourceRules = new List<GatherToolResourceHarvestRule>();

        public ToolDefinition Tool => tool;
        public GatherMiniGameType MiniGameType => miniGameType;
        public int BaseFuelCost => baseFuelCost;
        public IReadOnlyList<GatherToolResourceHarvestRule> ResourceRules => resourceRules;

        public bool MatchesTool(ToolDefinition candidateTool)
        {
            return candidateTool != null && tool == candidateTool;
        }

        public bool CanHarvest(GatherResourceType resourceType)
        {
            GatherToolResourceHarvestRule rule = GetResourceRule(resourceType);

            return rule != null && rule.CanHarvest;
        }

        public float GetHarvestEfficiencyMultiplier(GatherResourceType resourceType)
        {
            GatherToolResourceHarvestRule rule = GetResourceRule(resourceType);

            if (rule == null)
            {
                return 0f;
            }

            if (!rule.CanHarvest)
            {
                return 0f;
            }

            return rule.HarvestEfficiencyMultiplier;
        }

        public GatherToolResourceHarvestRule GetResourceRule(GatherResourceType resourceType)
        {
            if (resourceRules == null)
            {
                return null;
            }

            for (int i = 0; i < resourceRules.Count; i++)
            {
                GatherToolResourceHarvestRule rule = resourceRules[i];

                if (rule == null)
                {
                    continue;
                }

                if (rule.ResourceType == resourceType)
                {
                    return rule;
                }
            }

            return null;
        }

        public GatherToolOutputFormRule RollOutputFormRule(
            GatherResourceType resourceType,
            System.Random random)
        {
            GatherToolResourceHarvestRule resourceRule = GetResourceRule(resourceType);

            if (resourceRule == null)
            {
                return null;
            }

            if (!resourceRule.CanHarvest)
            {
                return null;
            }

            return resourceRule.RollOutputFormRule(random);
        }

        public GatherToolOutputFormRule GetBestOutputFormRule(GatherResourceType resourceType)
        {
            GatherToolResourceHarvestRule resourceRule = GetResourceRule(resourceType);

            if (resourceRule == null)
            {
                return null;
            }

            if (!resourceRule.CanHarvest)
            {
                return null;
            }

            return resourceRule.GetBestOutputFormRule();
        }

        private void Reset()
        {
            FillBasicHandDefaults();
        }

        private void OnValidate()
        {
            baseFuelCost = Mathf.Max(0, baseFuelCost);

            if (resourceRules == null)
            {
                resourceRules = new List<GatherToolResourceHarvestRule>();
            }

            for (int i = 0; i < resourceRules.Count; i++)
            {
                if (resourceRules[i] != null)
                {
                    resourceRules[i].EditorValidate();
                }
            }
        }

        [ContextMenu("Fill Basic Hand Defaults")]
        private void FillBasicHandDefaults()
        {
            miniGameType = GatherMiniGameType.None;
            baseFuelCost = 1;

            resourceRules = new List<GatherToolResourceHarvestRule>();

            GatherToolResourceHarvestRule plantRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Plant,
                true,
                0.25f);

            plantRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.PlantCutting,
                100,
                -0.05f,
                0f));

            resourceRules.Add(plantRule);

            GatherToolResourceHarvestRule impurityRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Impurity,
                true,
                0.15f);

            impurityRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.Impurity,
                100,
                -0.1f,
                0f));

            resourceRules.Add(impurityRule);
        }

        [ContextMenu("Fill Shovel Defaults")]
        private void FillShovelDefaults()
        {
            miniGameType = GatherMiniGameType.Match3Mining;
            baseFuelCost = 1;

            resourceRules = new List<GatherToolResourceHarvestRule>();

            GatherToolResourceHarvestRule soilRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Soil,
                true,
                1f);

            soilRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.Soil,
                100,
                0f,
                0f));

            resourceRules.Add(soilRule);

            GatherToolResourceHarvestRule impurityRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Impurity,
                true,
                0.65f);

            impurityRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.Impurity,
                100,
                -0.05f,
                0f));

            resourceRules.Add(impurityRule);

            GatherToolResourceHarvestRule plantRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Plant,
                true,
                0.08f);

            plantRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.PlantCutting,
                70,
                -0.15f,
                0f));

            plantRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.WholePlant,
                30,
                0.15f,
                0.03f));

            resourceRules.Add(plantRule);

            GatherToolResourceHarvestRule insectRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Insect,
                false,
                0f);

            resourceRules.Add(insectRule);
        }

        [ContextMenu("Fill Sickle Defaults")]
        private void FillSickleDefaults()
        {
            miniGameType = GatherMiniGameType.SliceHarvest;
            baseFuelCost = 1;

            resourceRules = new List<GatherToolResourceHarvestRule>();

            GatherToolResourceHarvestRule plantRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Plant,
                true,
                1f);

            plantRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.PlantCutting,
                850,
                0f,
                0f));

            plantRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.BuddedCutting,
                150,
                0.2f,
                0f));

            resourceRules.Add(plantRule);

            GatherToolResourceHarvestRule insectRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Insect,
                true,
                0.25f);

            insectRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.InsectPart,
                900,
                -0.05f,
                0f));

            insectRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.WholeInsect,
                100,
                0.15f,
                0.05f));

            resourceRules.Add(insectRule);

            GatherToolResourceHarvestRule impurityRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Impurity,
                true,
                0.2f);

            impurityRule.AddOutputFormRule(new GatherToolOutputFormRule(
                GatherOutputForm.Impurity,
                100,
                -0.05f,
                0f));

            resourceRules.Add(impurityRule);

            GatherToolResourceHarvestRule soilRule = new GatherToolResourceHarvestRule(
                GatherResourceType.Soil,
                false,
                0f);

            resourceRules.Add(soilRule);
        }
    }
}