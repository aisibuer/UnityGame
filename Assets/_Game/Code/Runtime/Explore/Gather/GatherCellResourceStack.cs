using System;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 一个探索格子中的一组资源库存。
    ///
    /// 例子：
    /// resourceType = Plant
    /// resourceId = rose_double_delight
    /// totalAmount = 6
    /// remainingAmount = 6
    ///
    /// 注意：
    /// 这里的 resourceId 是“资源 ID”，不一定等于 ItemDefinition 的 itemId。
    /// 例如：
    /// Plant 类型可以使用 plantId。
    /// Soil 类型可以使用 soil_common。
    /// Insect 类型以后可以使用 insectId。
    /// 最终转换成背包物品，要等阶段 6-5 的结算器处理。
    /// </summary>
    [Serializable]
    public sealed class GatherCellResourceStack
    {
        [Header("Resource")]
        [SerializeField] private GatherResourceType resourceType = GatherResourceType.None;
        [SerializeField] private string resourceId;

        [Header("Amount")]
        [SerializeField, Min(0)] private int totalAmount;
        [SerializeField, Min(0)] private int remainingAmount;

        [Header("Base Quality")]
        [SerializeField, Range(0f, 1f)] private float baseQuality = 0.5f;

        [Header("Base Form Chance")]
        [SerializeField, Range(0f, 1f)] private float baseIntactFormChance;

        public GatherResourceType ResourceType => resourceType;
        public string ResourceId => resourceId;
        public int TotalAmount => totalAmount;
        public int RemainingAmount => remainingAmount;
        public float BaseQuality => baseQuality;
        public float BaseIntactFormChance => baseIntactFormChance;

        public bool IsEmpty => remainingAmount <= 0;
        public bool HasRemaining => remainingAmount > 0;

        public float RemainingRatio
        {
            get
            {
                if (totalAmount <= 0)
                {
                    return 0f;
                }

                return Mathf.Clamp01((float)remainingAmount / totalAmount);
            }
        }

        public GatherCellResourceStack()
        {
        }

        public GatherCellResourceStack(
            GatherResourceType resourceType,
            string resourceId,
            int totalAmount,
            float baseQuality,
            float baseIntactFormChance)
        {
            this.resourceType = resourceType;
            this.resourceId = resourceId;
            this.totalAmount = Mathf.Max(0, totalAmount);
            this.remainingAmount = this.totalAmount;
            this.baseQuality = Mathf.Clamp01(baseQuality);
            this.baseIntactFormChance = Mathf.Clamp01(baseIntactFormChance);
        }

        public bool Matches(GatherResourceType targetResourceType)
        {
            return resourceType == targetResourceType;
        }

        public bool Matches(GatherResourceType targetResourceType, string targetResourceId)
        {
            if (resourceType != targetResourceType)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(targetResourceId))
            {
                return true;
            }

            return resourceId == targetResourceId;
        }

        /// <summary>
        /// 从这组资源中取走指定数量。
        /// 返回实际取走的数量。
        /// </summary>
        public int TakeAmount(int requestedAmount)
        {
            if (requestedAmount <= 0)
            {
                return 0;
            }

            if (remainingAmount <= 0)
            {
                return 0;
            }

            int takenAmount = Mathf.Min(requestedAmount, remainingAmount);
            remainingAmount -= takenAmount;

            return takenAmount;
        }

        /// <summary>
        /// 按百分比从这组资源中取走。
        ///
        /// 例如：
        /// remainingAmount = 40
        /// percent = 0.5
        /// 返回 20，并把 remainingAmount 扣到 20。
        /// </summary>
        public int TakePercent(float percent, bool takeAtLeastOneIfAvailable)
        {
            if (remainingAmount <= 0)
            {
                return 0;
            }

            float safePercent = Mathf.Clamp01(percent);
            int requestedAmount = Mathf.FloorToInt(remainingAmount * safePercent);

            if (takeAtLeastOneIfAvailable && requestedAmount <= 0 && safePercent > 0f)
            {
                requestedAmount = 1;
            }

            return TakeAmount(requestedAmount);
        }

        /// <summary>
        /// 恢复指定数量。
        /// 以后如果有“撤销采集”“测试重置”可以用。
        /// </summary>
        public int RestoreAmount(int restoreAmount)
        {
            if (restoreAmount <= 0)
            {
                return 0;
            }

            int before = remainingAmount;
            remainingAmount = Mathf.Min(totalAmount, remainingAmount + restoreAmount);

            return remainingAmount - before;
        }

        /// <summary>
        /// 把这组资源恢复到满库存。
        /// </summary>
        public void ResetToFull()
        {
            remainingAmount = totalAmount;
        }

        /// <summary>
        /// 直接设置剩余数量。
        /// 以后读取存档时会用到。
        /// </summary>
        public void SetRemainingAmount(int newRemainingAmount)
        {
            remainingAmount = Mathf.Clamp(newRemainingAmount, 0, totalAmount);
        }

        public void EditorValidate()
        {
            totalAmount = Mathf.Max(0, totalAmount);
            remainingAmount = Mathf.Clamp(remainingAmount, 0, totalAmount);
            baseQuality = Mathf.Clamp01(baseQuality);
            baseIntactFormChance = Mathf.Clamp01(baseIntactFormChance);
        }
    }
}