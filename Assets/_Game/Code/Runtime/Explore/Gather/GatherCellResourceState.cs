using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 一个探索格子的资源库存状态。
    ///
    /// 这个类负责记录：
    /// 1. 格子 ID
    /// 2. 格子里有哪些资源
    /// 3. 每组资源剩余多少
    /// 4. 格子是否已经采空
    ///
    /// 它不负责：
    /// 1. 判断铲子能采多少
    /// 2. 判断镰刀能采多少
    /// 3. 判断 C/B/A/S/SS 的采集倍率
    /// 4. 判断最终获得哪个背包物品
    /// </summary>
    [Serializable]
    public sealed class GatherCellResourceState
    {
        [SerializeField] private string cellId;
        [SerializeField] private List<GatherCellResourceStack> resourceStacks = new List<GatherCellResourceStack>();

        public string CellId => cellId;
        public IReadOnlyList<GatherCellResourceStack> ResourceStacks => resourceStacks;

        public bool IsDepleted
        {
            get
            {
                if (resourceStacks == null || resourceStacks.Count <= 0)
                {
                    return true;
                }

                for (int i = 0; i < resourceStacks.Count; i++)
                {
                    GatherCellResourceStack stack = resourceStacks[i];

                    if (stack != null && stack.HasRemaining)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public int TotalRemainingAmount
        {
            get
            {
                int total = 0;

                if (resourceStacks == null)
                {
                    return total;
                }

                for (int i = 0; i < resourceStacks.Count; i++)
                {
                    GatherCellResourceStack stack = resourceStacks[i];

                    if (stack == null)
                    {
                        continue;
                    }

                    total += stack.RemainingAmount;
                }

                return total;
            }
        }

        public GatherCellResourceState()
        {
            resourceStacks = new List<GatherCellResourceStack>();
        }

        public GatherCellResourceState(string cellId)
        {
            this.cellId = cellId;
            resourceStacks = new List<GatherCellResourceStack>();
        }

        public void SetCellId(string newCellId)
        {
            cellId = newCellId;
        }

        public bool HasResource(GatherResourceType resourceType)
        {
            return GetTotalRemainingAmount(resourceType) > 0;
        }

        public bool HasResource(GatherResourceType resourceType, string resourceId)
        {
            return GetRemainingAmount(resourceType, resourceId) > 0;
        }

        public int GetTotalRemainingAmount(GatherResourceType resourceType)
        {
            int total = 0;

            if (resourceStacks == null)
            {
                return total;
            }

            for (int i = 0; i < resourceStacks.Count; i++)
            {
                GatherCellResourceStack stack = resourceStacks[i];

                if (stack == null)
                {
                    continue;
                }

                if (!stack.Matches(resourceType))
                {
                    continue;
                }

                total += stack.RemainingAmount;
            }

            return total;
        }

        public int GetRemainingAmount(GatherResourceType resourceType, string resourceId)
        {
            GatherCellResourceStack stack = FindStack(resourceType, resourceId);

            if (stack == null)
            {
                return 0;
            }

            return stack.RemainingAmount;
        }

        public GatherCellResourceStack FindStack(GatherResourceType resourceType, string resourceId)
        {
            if (resourceStacks == null)
            {
                return null;
            }

            for (int i = 0; i < resourceStacks.Count; i++)
            {
                GatherCellResourceStack stack = resourceStacks[i];

                if (stack == null)
                {
                    continue;
                }

                if (stack.Matches(resourceType, resourceId))
                {
                    return stack;
                }
            }

            return null;
        }

        public List<GatherCellResourceStack> FindStacks(GatherResourceType resourceType)
        {
            List<GatherCellResourceStack> results = new List<GatherCellResourceStack>();

            if (resourceStacks == null)
            {
                return results;
            }

            for (int i = 0; i < resourceStacks.Count; i++)
            {
                GatherCellResourceStack stack = resourceStacks[i];

                if (stack == null)
                {
                    continue;
                }

                if (stack.Matches(resourceType))
                {
                    results.Add(stack);
                }
            }

            return results;
        }

        public void AddStack(GatherCellResourceStack stack)
        {
            if (stack == null)
            {
                return;
            }

            if (resourceStacks == null)
            {
                resourceStacks = new List<GatherCellResourceStack>();
            }

            resourceStacks.Add(stack);
        }

        /// <summary>
        /// 从指定资源中扣除指定数量。
        /// 返回实际扣除数量。
        /// </summary>
        public int TakeAmount(GatherResourceType resourceType, string resourceId, int requestedAmount)
        {
            if (requestedAmount <= 0)
            {
                return 0;
            }

            GatherCellResourceStack stack = FindStack(resourceType, resourceId);

            if (stack == null)
            {
                return 0;
            }

            return stack.TakeAmount(requestedAmount);
        }

        /// <summary>
        /// 从指定资源中按百分比扣除。
        /// 返回实际扣除数量。
        /// </summary>
        public int TakePercent(
            GatherResourceType resourceType,
            string resourceId,
            float percent,
            bool takeAtLeastOneIfAvailable)
        {
            GatherCellResourceStack stack = FindStack(resourceType, resourceId);

            if (stack == null)
            {
                return 0;
            }

            return stack.TakePercent(percent, takeAtLeastOneIfAvailable);
        }

        /// <summary>
        /// 从某一类资源的所有库存中按百分比扣除。
        ///
        /// 例如：
        /// 这个格子有两种植物资源：
        /// rose_double_delight 剩余 6
        /// mint_common 剩余 4
        ///
        /// TakePercentFromAllStacks(Plant, 0.5)
        /// 会分别尝试从两组植物资源里扣除 50%。
        /// </summary>
        public int TakePercentFromAllStacks(
            GatherResourceType resourceType,
            float percent,
            bool takeAtLeastOneIfAvailable)
        {
            if (resourceStacks == null)
            {
                return 0;
            }

            int totalTaken = 0;

            for (int i = 0; i < resourceStacks.Count; i++)
            {
                GatherCellResourceStack stack = resourceStacks[i];

                if (stack == null)
                {
                    continue;
                }

                if (!stack.Matches(resourceType))
                {
                    continue;
                }

                totalTaken += stack.TakePercent(percent, takeAtLeastOneIfAvailable);
            }

            return totalTaken;
        }

        /// <summary>
        /// 重置这个格子的所有资源。
        /// 测试、重新生成地图、每日刷新时可以用。
        /// </summary>
        public void ResetAllToFull()
        {
            if (resourceStacks == null)
            {
                return;
            }

            for (int i = 0; i < resourceStacks.Count; i++)
            {
                if (resourceStacks[i] != null)
                {
                    resourceStacks[i].ResetToFull();
                }
            }
        }

        /// <summary>
        /// 删除已经采空的资源组。
        /// 注意：
        /// 正式存档里未必需要删除空资源。
        /// 保留空资源可以让 UI 显示“这里曾经有，但已经采完”。
        /// </summary>
        public void RemoveEmptyStacks()
        {
            if (resourceStacks == null)
            {
                return;
            }

            for (int i = resourceStacks.Count - 1; i >= 0; i--)
            {
                GatherCellResourceStack stack = resourceStacks[i];

                if (stack == null || stack.IsEmpty)
                {
                    resourceStacks.RemoveAt(i);
                }
            }
        }

        public void EditorValidate()
        {
            if (resourceStacks == null)
            {
                resourceStacks = new List<GatherCellResourceStack>();
            }

            for (int i = 0; i < resourceStacks.Count; i++)
            {
                if (resourceStacks[i] != null)
                {
                    resourceStacks[i].EditorValidate();
                }
            }
        }
    }
}