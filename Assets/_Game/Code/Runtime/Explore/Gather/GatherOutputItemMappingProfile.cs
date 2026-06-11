using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    [CreateAssetMenu(
        fileName = "GatherOutputItemMapping_NewProfile",
        menuName = "Plant Game/Gather/Output Item Mapping Profile")]
    public sealed class GatherOutputItemMappingProfile : ScriptableObject
    {
        [Header("Mapping Rules")]
        [SerializeField] private List<GatherOutputItemMappingRule> mappingRules = new List<GatherOutputItemMappingRule>();

        public IReadOnlyList<GatherOutputItemMappingRule> MappingRules => mappingRules;

        public void ReplaceRules(List<GatherOutputItemMappingRule> newRules)
        {
            if (newRules == null)
            {
                mappingRules = new List<GatherOutputItemMappingRule>();
                return;
            }

            mappingRules = new List<GatherOutputItemMappingRule>(newRules);
        }

        public GatherResolvedItemReward ResolveReward(
            GatherHarvestRewardResult reward,
            bool logMissingMapping)
        {
            if (reward == null)
            {
                return null;
            }

            GatherOutputItemMappingRule rule = FindBestRule(reward);

            if (rule == null)
            {
                if (logMissingMapping)
                {
                    Debug.LogWarning(
                        "[GatherOutputItemMappingProfile] 没有找到采集结果对应的 ItemDefinition 映射：" +
                        reward.ResourceType +
                        " / " +
                        reward.ResourceId +
                        " / " +
                        reward.OutputForm +
                        " / " +
                        reward.Quality +
                        " / x" +
                        reward.Amount);
                }

                return null;
            }

            return new GatherResolvedItemReward(
                rule.ItemDefinition,
                reward.Amount,
                reward.ResourceType,
                reward.ResourceId,
                reward.OutputForm,
                reward.Quality);
        }

        public List<GatherResolvedItemReward> ResolveHarvestResult(
            GatherHarvestResult harvestResult,
            bool logMissingMapping)
        {
            List<GatherResolvedItemReward> resolvedRewards = new List<GatherResolvedItemReward>();

            if (harvestResult == null || !harvestResult.Success)
            {
                return resolvedRewards;
            }

            for (int i = 0; i < harvestResult.Rewards.Count; i++)
            {
                GatherResolvedItemReward resolvedReward = ResolveReward(
                    harvestResult.Rewards[i],
                    logMissingMapping);

                if (resolvedReward == null)
                {
                    continue;
                }

                if (resolvedReward.ItemDefinition == null || resolvedReward.Amount <= 0)
                {
                    continue;
                }

                resolvedRewards.Add(resolvedReward);
            }

            return resolvedRewards;
        }

        private GatherOutputItemMappingRule FindBestRule(GatherHarvestRewardResult reward)
        {
            if (mappingRules == null || mappingRules.Count <= 0)
            {
                return null;
            }

            GatherOutputItemMappingRule bestRule = null;
            int bestScore = int.MinValue;

            for (int i = 0; i < mappingRules.Count; i++)
            {
                GatherOutputItemMappingRule rule = mappingRules[i];

                if (rule == null)
                {
                    continue;
                }

                if (!rule.Matches(reward))
                {
                    continue;
                }

                int score = rule.GetMatchScore();

                if (bestRule == null || score > bestScore)
                {
                    bestRule = rule;
                    bestScore = score;
                }
            }

            return bestRule;
        }

        private void OnValidate()
        {
            if (mappingRules == null)
            {
                mappingRules = new List<GatherOutputItemMappingRule>();
            }

            for (int i = 0; i < mappingRules.Count; i++)
            {
                if (mappingRules[i] != null)
                {
                    mappingRules[i].EditorValidate();
                }
            }
        }
    }
}