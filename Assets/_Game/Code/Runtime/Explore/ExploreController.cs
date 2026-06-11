using System.Collections.Generic;
using TMPro;
using UnityEngine;
using PlantGame.Data;
using PlantGame.Inventory;
using PlantGame.Runtime.Explore.Gather;
using PlantGame.Runtime.Map;

namespace PlantGame.Runtime.Explore
{
    public sealed class ExploreController : MonoBehaviour
    {
        [Header("Current Map Cell")]
        [SerializeField] private MapCellDefinition currentMapCellDefinition;
        [SerializeField] private string fallbackCellId = "dalian_south_A01";

        [Header("Formal Gather Test")]
        [SerializeField] private GatherToolHarvestProfile gatherToolProfile;
        [SerializeField] private GatherRatingHarvestProfile ratingHarvestProfile;
        [SerializeField] private GatherOutputItemMappingProfile outputItemMappingProfile;

        [Header("Formal Gather Debug")]
        [SerializeField] private GatherRating debugRating = GatherRating.A;
        [SerializeField] private int debugScore = 600;

        [Header("Shortcut Debug")]
        [SerializeField] private bool recordShortcutAfterGather = true;
        [SerializeField] private GatherRating debugShortcutRating = GatherRating.A;

        [Header("UI")]
        [SerializeField] private TextMeshProUGUI inventoryText;

        private GatherCellResourceState currentCellState;

        private void Start()
        {
            LogCurrentCellInfo();
            LoadOrCreateCurrentGatherCell();
            RefreshInventoryText();
        }

        public void HandleGatherClicked()
        {
            if (currentCellState == null)
            {
                CreateCurrentGatherCell();
            }

            if (!ValidateGatherCommonInputs())
            {
                return;
            }

            if (!CanCurrentToolGatherThisCell())
            {
                Debug.LogWarning(
                    "[ExploreController] 当前工具不能在这个格子采集：" +
                    GetToolId(gatherToolProfile) +
                    " / " +
                    GetCurrentCellId());

                return;
            }

            GatherRunResult runResult = new GatherRunResult(
                GetToolId(gatherToolProfile),
                gatherToolProfile.MiniGameType,
                debugScore,
                debugRating,
                true,
                1f);

            GatherHarvestResult harvestResult = GatherHarvestCalculator.CalculateAndApply(
                currentCellState,
                gatherToolProfile,
                ratingHarvestProfile,
                runResult);

            if (!harvestResult.Success)
            {
                Debug.LogWarning(
                    "[ExploreController] 采集失败：" +
                    harvestResult.FailureReason +
                    " / " +
                    harvestResult.FailureMessage);

                return;
            }

            Debug.Log(
                "[ExploreController] 准备记录快捷结算：" +
                "recordShortcutAfterGather=" + recordShortcutAfterGather +
                "，toolId=" + runResult.ToolId +
                "，miniGameType=" + runResult.MiniGameType +
                "，rating=" + runResult.Rating +
                "，completed=" + runResult.Completed +
                "，canRecord=" + runResult.CanBeShortcutRecord);

            if (recordShortcutAfterGather)
            {
                bool shortcutRecorded = GatherShortcutRecordSystem.TryRecord(runResult);

                Debug.Log(
                    "[ExploreController] 快捷结算记录结果：" +
                    shortcutRecorded);
            }

            GatherCellStateSaveSystem.SaveCell(currentCellState);

            AddHarvestRewardsToInventory(harvestResult);

            Debug.Log(
                "[ExploreController] 采集成功：" +
                "评分=" + harvestResult.Rating +
                "，奖励总数=" + harvestResult.TotalRewardAmount +
                "，格子是否采空=" + harvestResult.CellDepletedAfterHarvest);
        }

        public void HandleQuickGatherClicked()
        {
            if (currentCellState == null)
            {
                CreateCurrentGatherCell();
            }

            if (!ValidateGatherCommonInputs())
            {
                return;
            }

            if (!CanCurrentToolGatherThisCell())
            {
                Debug.LogWarning(
                    "[ExploreController] 当前工具不能在这个格子快捷结算：" +
                    GetToolId(gatherToolProfile) +
                    " / " +
                    GetCurrentCellId());

                return;
            }

            string toolId = GetToolId(gatherToolProfile);

            bool hasRecord = GatherShortcutRecordSystem.TryGetRecord(
                toolId,
                gatherToolProfile.MiniGameType,
                debugShortcutRating,
                out GatherShortcutSaveData shortcutRecord);

            if (!hasRecord || shortcutRecord == null)
            {
                Debug.LogWarning(
                    "[ExploreController] 没有可用的快捷结算记录：" +
                    toolId +
                    " / " +
                    gatherToolProfile.MiniGameType +
                    " / " +
                    debugShortcutRating);

                return;
            }

            GatherRunResult shortcutRunResult = shortcutRecord.ToRunResult(true);

            GatherHarvestResult harvestResult = GatherHarvestCalculator.CalculateAndApply(
                currentCellState,
                gatherToolProfile,
                ratingHarvestProfile,
                shortcutRunResult);

            if (!harvestResult.Success)
            {
                Debug.LogWarning(
                    "[ExploreController] 快捷结算失败：" +
                    harvestResult.FailureReason +
                    " / " +
                    harvestResult.FailureMessage);

                return;
            }

            GatherCellStateSaveSystem.SaveCell(currentCellState);

            AddHarvestRewardsToInventory(harvestResult);

            Debug.Log(
                "[ExploreController] 快捷结算成功：" +
                "评分=" + harvestResult.Rating +
                "，历史最低道具消耗=" + shortcutRecord.TotalConsumedItemCount +
                "，奖励总数=" + harvestResult.TotalRewardAmount +
                "，格子是否采空=" + harvestResult.CellDepletedAfterHarvest);
        }

        public void ResetDebugGatherCell()
        {
            string currentCellId = GetCurrentCellId();

            currentCellState = CreateDefaultGatherCell(currentCellId);

            GatherCellStateSaveSystem.SaveCell(currentCellState);

            Debug.Log(
                "[ExploreController] 采集格子已重置并保存：" +
                currentCellId);

            RefreshInventoryText();
        }

        private bool ValidateGatherCommonInputs()
        {
            if (gatherToolProfile == null)
            {
                Debug.LogWarning("[ExploreController] 缺少 GatherToolHarvestProfile。");
                return false;
            }

            if (ratingHarvestProfile == null)
            {
                Debug.LogWarning("[ExploreController] 缺少 GatherRatingHarvestProfile。");
                return false;
            }

            if (outputItemMappingProfile == null)
            {
                Debug.LogWarning("[ExploreController] 缺少 GatherOutputItemMappingProfile。");
                return false;
            }

            return true;
        }

        private void LoadOrCreateCurrentGatherCell()
        {
            string currentCellId = GetCurrentCellId();

            if (GatherCellStateSaveSystem.TryLoadCell(
                    currentCellId,
                    out GatherCellResourceState loadedCellState))
            {
                currentCellState = loadedCellState;

                Debug.Log(
                    "[ExploreController] 已从存档读取采集格子：" +
                    currentCellId +
                    "，剩余资源总量=" +
                    currentCellState.TotalRemainingAmount);

                return;
            }

            currentCellState = CreateDefaultGatherCell(currentCellId);

            GatherCellStateSaveSystem.SaveCell(currentCellState);

            Debug.Log(
                "[ExploreController] 没有找到采集格子存档，已创建新格子：" +
                currentCellId);
        }

        private void CreateCurrentGatherCell()
        {
            currentCellState = CreateDefaultGatherCell(GetCurrentCellId());
        }

        private GatherCellResourceState CreateDefaultGatherCell(string cellId)
        {
            GatherCellResourceState cellState = new GatherCellResourceState(cellId);

            cellState.AddStack(new GatherCellResourceStack(
                GatherResourceType.Plant,
                "rose_double_delight",
                6,
                0.65f,
                0.03f));

            cellState.AddStack(new GatherCellResourceStack(
                GatherResourceType.Insect,
                "beetle_common",
                2,
                0.5f,
                0.05f));

            cellState.AddStack(new GatherCellResourceStack(
                GatherResourceType.Soil,
                "soil_common",
                40,
                0.45f,
                0f));

            cellState.AddStack(new GatherCellResourceStack(
                GatherResourceType.Impurity,
                "trash_common",
                10,
                0.3f,
                0f));

            return cellState;
        }

        private void AddHarvestRewardsToInventory(GatherHarvestResult harvestResult)
        {
            if (harvestResult == null || !harvestResult.Success)
            {
                return;
            }

            if (outputItemMappingProfile == null)
            {
                Debug.LogWarning("[ExploreController] 缺少采集结果到物品的映射表。");
                return;
            }

            List<GatherResolvedItemReward> resolvedRewards =
                outputItemMappingProfile.ResolveHarvestResult(harvestResult, true);

            if (resolvedRewards.Count <= 0)
            {
                Debug.LogWarning("[ExploreController] 本次采集没有任何结果被映射到背包物品。");
                RefreshInventoryText();
                return;
            }

            for (int i = 0; i < resolvedRewards.Count; i++)
            {
                GatherResolvedItemReward resolvedReward = resolvedRewards[i];

                if (resolvedReward == null)
                {
                    continue;
                }

                if (resolvedReward.ItemDefinition == null)
                {
                    continue;
                }

                if (resolvedReward.Amount <= 0)
                {
                    continue;
                }

                Debug.Log(
                    "[ExploreController] 采集结果映射到背包：" +
                    resolvedReward.SourceResourceType +
                    " / " +
                    resolvedReward.SourceResourceId +
                    " / " +
                    resolvedReward.SourceOutputForm +
                    " / " +
                    resolvedReward.SourceQuality +
                    " → " +
                    resolvedReward.ItemDefinition.DisplayName +
                    " x" +
                    resolvedReward.Amount);

                AddItemToInventory(resolvedReward.ItemDefinition, resolvedReward.Amount);
            }

            RefreshInventoryText();
        }

        private void AddItemToInventory(ItemDefinition item, int amount)
        {
            if (item == null || amount <= 0)
            {
                return;
            }

            if (InventoryManager.Instance == null)
            {
                Debug.LogWarning("[ExploreController] InventoryManager.Instance is null.");
                return;
            }

            InventoryManager.Instance.AddItem(item, amount);
        }

        private void RefreshInventoryText()
        {
            if (inventoryText == null)
            {
                Debug.LogWarning("[ExploreController] inventoryText 没有绑定，无法刷新背包显示。");
                return;
            }

            if (InventoryManager.Instance == null)
            {
                inventoryText.text = "背包系统未初始化";
                Debug.LogWarning("[ExploreController] InventoryManager.Instance is null.");
                return;
            }

            inventoryText.text = InventoryManager.Instance.GetInventoryText();

            Debug.Log("[ExploreController] 背包 UI 已刷新：\n" + inventoryText.text);
        }

        private string GetToolId(GatherToolHarvestProfile profile)
        {
            if (profile == null || profile.Tool == null)
            {
                return string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(profile.Tool.Id))
            {
                return profile.Tool.Id;
            }

            return profile.Tool.name;
        }

        private string GetCurrentCellId()
        {
            if (currentMapCellDefinition != null &&
                !string.IsNullOrWhiteSpace(currentMapCellDefinition.CellId))
            {
                return currentMapCellDefinition.CellId;
            }

            return fallbackCellId;
        }

        private void LogCurrentCellInfo()
        {
            if (currentMapCellDefinition == null)
            {
                Debug.LogWarning(
                    "[ExploreController] 当前没有绑定 MapCellDefinition，使用 fallbackCellId：" +
                    fallbackCellId);

                return;
            }

            string relicText = currentMapCellDefinition.HasRelic ? "有遗迹" : "无遗迹";

            Debug.Log(
                "[ExploreController] 当前探索格子：" +
                currentMapCellDefinition.CellId +
                " / " +
                currentMapCellDefinition.DisplayName +
                "，地形=" +
                currentMapCellDefinition.TerrainType +
                "，" +
                relicText +
                "，海拔=" +
                currentMapCellDefinition.AltitudeMeters);
        }

        private bool CanCurrentToolGatherThisCell()
        {
            if (currentMapCellDefinition == null)
            {
                return true;
            }

            if (gatherToolProfile == null)
            {
                return false;
            }

            return currentMapCellDefinition.IsToolAllowed(gatherToolProfile.Tool);
        }
    }
}