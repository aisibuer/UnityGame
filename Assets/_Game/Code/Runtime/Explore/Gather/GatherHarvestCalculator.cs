using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 正式采集结算器。
    ///
    /// 它会直接从 GatherCellResourceState 中扣除资源，
    /// 并返回本次采集结果。
    /// </summary>
    public static class GatherHarvestCalculator
    {
        public static GatherHarvestResult CalculateAndApply(
            GatherCellResourceState cellState,
            GatherToolHarvestProfile toolProfile,
            GatherRatingHarvestProfile ratingProfile,
            GatherRunResult runResult,
            int? seed = null)
        {
            GatherHarvestResult validationFailure = ValidateInputs(
                cellState,
                toolProfile,
                ratingProfile,
                runResult);

            if (validationFailure != null)
            {
                return validationFailure;
            }

            System.Random random = seed.HasValue
                ? new System.Random(seed.Value)
                : new System.Random();

            GatherHarvestResult result = GatherHarvestResult.CreateSuccess(
                cellState.CellId,
                runResult.ToolId,
                runResult.MiniGameType,
                runResult.Rating,
                runResult.Score,
                toolProfile.BaseFuelCost);

            int totalTakenAmount = 0;

            IReadOnlyList<GatherCellResourceStack> stacks = cellState.ResourceStacks;

            for (int i = 0; i < stacks.Count; i++)
            {
                GatherCellResourceStack stack = stacks[i];

                if (stack == null || stack.IsEmpty)
                {
                    continue;
                }

                GatherToolResourceHarvestRule resourceRule = toolProfile.GetResourceRule(stack.ResourceType);

                if (resourceRule == null || !resourceRule.CanHarvest)
                {
                    continue;
                }

                float finalHarvestPercent = ratingProfile.CalculateFinalHarvestPercent(
                    runResult.Rating,
                    resourceRule.HarvestEfficiencyMultiplier);

                if (finalHarvestPercent <= 0f)
                {
                    continue;
                }

                GatherToolOutputFormRule outputFormRule = RollOutputFormRuleWithRating(
                    resourceRule,
                    ratingProfile,
                    runResult.Rating,
                    random);

                outputFormRule = ResolveIntactOutputFormRule(
                    stack,
                    resourceRule,
                    outputFormRule,
                    ratingProfile,
                    runResult.Rating,
                    random);

                if (outputFormRule == null)
                {
                    continue;
                }

                bool takeAtLeastOne = ratingProfile.ShouldTakeAtLeastOneIfAvailable(runResult.Rating);

                int takenAmount = stack.TakePercent(
                    finalHarvestPercent,
                    takeAtLeastOne);

                if (takenAmount <= 0)
                {
                    continue;
                }

                GatherItemQuality finalQuality = ratingProfile.EvaluateQuality(
                    runResult.Rating,
                    stack.BaseQuality,
                    outputFormRule.QualityBonus);

                GatherHarvestRewardResult reward = new GatherHarvestRewardResult(
                    stack.ResourceType,
                    stack.ResourceId,
                    outputFormRule.OutputForm,
                    finalQuality,
                    takenAmount);

                result.AddReward(reward);
                totalTakenAmount += takenAmount;
            }

            if (totalTakenAmount <= 0)
            {
                return GatherHarvestResult.CreateFailure(
                    GatherHarvestFailureReason.NoHarvestableResource,
                    "当前工具无法从这个格子中采集到有效资源。");
            }

            result.SetCellDepletedAfterHarvest(cellState.IsDepleted);

            return result;
        }

        private static GatherHarvestResult ValidateInputs(
            GatherCellResourceState cellState,
            GatherToolHarvestProfile toolProfile,
            GatherRatingHarvestProfile ratingProfile,
            GatherRunResult runResult)
        {
            if (cellState == null)
            {
                return GatherHarvestResult.CreateFailure(
                    GatherHarvestFailureReason.MissingCellState,
                    "缺少格子资源状态。");
            }

            if (toolProfile == null)
            {
                return GatherHarvestResult.CreateFailure(
                    GatherHarvestFailureReason.MissingToolProfile,
                    "缺少工具采集配置。");
            }

            if (ratingProfile == null)
            {
                return GatherHarvestResult.CreateFailure(
                    GatherHarvestFailureReason.MissingRatingProfile,
                    "缺少评分采集倍率配置。");
            }

            if (runResult == null)
            {
                return GatherHarvestResult.CreateFailure(
                    GatherHarvestFailureReason.MissingRunResult,
                    "缺少小游戏运行结果。");
            }

            if (!runResult.Completed)
            {
                return GatherHarvestResult.CreateFailure(
                    GatherHarvestFailureReason.RunNotCompleted,
                    "小游戏没有完成，不能结算采集奖励。");
            }

            if (runResult.Rating == GatherRating.None)
            {
                return GatherHarvestResult.CreateFailure(
                    GatherHarvestFailureReason.RatingNone,
                    "小游戏评分为空，不能结算采集奖励。");
            }

            if (!IsMiniGameCompatible(toolProfile.MiniGameType, runResult.MiniGameType))
            {
                return GatherHarvestResult.CreateFailure(
                    GatherHarvestFailureReason.MiniGameMismatch,
                    "工具配置的小游戏类型与本次小游戏结果不一致。");
            }

            if (cellState.IsDepleted)
            {
                return GatherHarvestResult.CreateFailure(
                    GatherHarvestFailureReason.CellDepleted,
                    "这个格子的资源已经被采空。");
            }

            return null;
        }

        private static bool IsMiniGameCompatible(
            GatherMiniGameType toolMiniGameType,
            GatherMiniGameType runMiniGameType)
        {
            if (toolMiniGameType == GatherMiniGameType.None)
            {
                return true;
            }

            return toolMiniGameType == runMiniGameType;
        }

        private static GatherToolOutputFormRule RollOutputFormRuleWithRating(
            GatherToolResourceHarvestRule resourceRule,
            GatherRatingHarvestProfile ratingProfile,
            GatherRating rating,
            System.Random random)
        {
            if (resourceRule == null)
            {
                return null;
            }

            IReadOnlyList<GatherToolOutputFormRule> outputRules = resourceRule.OutputFormRules;

            if (outputRules == null || outputRules.Count <= 0)
            {
                return null;
            }

            int totalWeight = 0;

            for (int i = 0; i < outputRules.Count; i++)
            {
                GatherToolOutputFormRule rule = outputRules[i];

                if (rule == null || !rule.IsValid)
                {
                    continue;
                }

                totalWeight += ratingProfile.CalculateOutputFormWeight(
                    rating,
                    rule.OutputForm,
                    rule.Weight);
            }

            if (totalWeight <= 0)
            {
                return null;
            }

            int roll = random.Next(0, totalWeight);
            int currentWeight = 0;

            for (int i = 0; i < outputRules.Count; i++)
            {
                GatherToolOutputFormRule rule = outputRules[i];

                if (rule == null || !rule.IsValid)
                {
                    continue;
                }

                int adjustedWeight = ratingProfile.CalculateOutputFormWeight(
                    rating,
                    rule.OutputForm,
                    rule.Weight);

                currentWeight += adjustedWeight;

                if (roll < currentWeight)
                {
                    return rule;
                }
            }

            return null;
        }

        private static GatherToolOutputFormRule ResolveIntactOutputFormRule(
            GatherCellResourceStack stack,
            GatherToolResourceHarvestRule resourceRule,
            GatherToolOutputFormRule selectedRule,
            GatherRatingHarvestProfile ratingProfile,
            GatherRating rating,
            System.Random random)
        {
            if (selectedRule == null)
            {
                return null;
            }

            if (!IsIntactOutputForm(selectedRule.OutputForm))
            {
                return selectedRule;
            }

            float finalIntactChance = ratingProfile.CalculateFinalIntactFormChance(
                rating,
                stack.BaseIntactFormChance,
                selectedRule.IntactFormChanceBonus);

            double roll = random.NextDouble();

            if (roll <= finalIntactChance)
            {
                return selectedRule;
            }

            return RollFallbackNonIntactOutputFormRule(
                resourceRule,
                ratingProfile,
                rating,
                random);
        }

        private static GatherToolOutputFormRule RollFallbackNonIntactOutputFormRule(
            GatherToolResourceHarvestRule resourceRule,
            GatherRatingHarvestProfile ratingProfile,
            GatherRating rating,
            System.Random random)
        {
            if (resourceRule == null)
            {
                return null;
            }

            IReadOnlyList<GatherToolOutputFormRule> outputRules = resourceRule.OutputFormRules;

            if (outputRules == null || outputRules.Count <= 0)
            {
                return null;
            }

            int totalWeight = 0;

            for (int i = 0; i < outputRules.Count; i++)
            {
                GatherToolOutputFormRule rule = outputRules[i];

                if (rule == null || !rule.IsValid)
                {
                    continue;
                }

                if (IsIntactOutputForm(rule.OutputForm))
                {
                    continue;
                }

                totalWeight += ratingProfile.CalculateOutputFormWeight(
                    rating,
                    rule.OutputForm,
                    rule.Weight);
            }

            if (totalWeight <= 0)
            {
                return null;
            }

            int roll = random.Next(0, totalWeight);
            int currentWeight = 0;

            for (int i = 0; i < outputRules.Count; i++)
            {
                GatherToolOutputFormRule rule = outputRules[i];

                if (rule == null || !rule.IsValid)
                {
                    continue;
                }

                if (IsIntactOutputForm(rule.OutputForm))
                {
                    continue;
                }

                int adjustedWeight = ratingProfile.CalculateOutputFormWeight(
                    rating,
                    rule.OutputForm,
                    rule.Weight);

                currentWeight += adjustedWeight;

                if (roll < currentWeight)
                {
                    return rule;
                }
            }

            return null;
        }

        private static bool IsIntactOutputForm(GatherOutputForm outputForm)
        {
            return outputForm == GatherOutputForm.WholePlant
                   || outputForm == GatherOutputForm.WholeInsect;
        }
    }
}