using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    [Serializable]
    public sealed class GatherCellResourceStackSaveData
    {
        public GatherResourceType resourceType;
        public string resourceId;
        public int totalAmount;
        public int remainingAmount;
        public float baseQuality;
        public float baseIntactFormChance;

        public GatherCellResourceStackSaveData()
        {
        }

        public GatherCellResourceStackSaveData(
            GatherResourceType resourceType,
            string resourceId,
            int totalAmount,
            int remainingAmount,
            float baseQuality,
            float baseIntactFormChance)
        {
            this.resourceType = resourceType;
            this.resourceId = resourceId;
            this.totalAmount = Mathf.Max(0, totalAmount);
            this.remainingAmount = Mathf.Clamp(remainingAmount, 0, this.totalAmount);
            this.baseQuality = Mathf.Clamp01(baseQuality);
            this.baseIntactFormChance = Mathf.Clamp01(baseIntactFormChance);
        }

        public bool IsValid
        {
            get
            {
                return resourceType != GatherResourceType.None
                       && !string.IsNullOrWhiteSpace(resourceId)
                       && totalAmount > 0;
            }
        }

        public static GatherCellResourceStackSaveData FromRuntimeStack(GatherCellResourceStack stack)
        {
            if (stack == null)
            {
                return null;
            }

            return new GatherCellResourceStackSaveData(
                stack.ResourceType,
                stack.ResourceId,
                stack.TotalAmount,
                stack.RemainingAmount,
                stack.BaseQuality,
                stack.BaseIntactFormChance);
        }

        public GatherCellResourceStack ToRuntimeStack()
        {
            GatherCellResourceStack stack = new GatherCellResourceStack(
                resourceType,
                resourceId,
                totalAmount,
                baseQuality,
                baseIntactFormChance);

            stack.SetRemainingAmount(remainingAmount);

            return stack;
        }
    }

    [Serializable]
    public sealed class GatherCellStateSaveData
    {
        public string cellId;
        public List<GatherCellResourceStackSaveData> resourceStacks = new List<GatherCellResourceStackSaveData>();

        public GatherCellStateSaveData()
        {
        }

        public GatherCellStateSaveData(string cellId)
        {
            this.cellId = cellId;
            resourceStacks = new List<GatherCellResourceStackSaveData>();
        }

        public bool IsValid
        {
            get
            {
                return !string.IsNullOrWhiteSpace(cellId);
            }
        }

        public static GatherCellStateSaveData FromRuntimeState(GatherCellResourceState state)
        {
            if (state == null)
            {
                return null;
            }

            GatherCellStateSaveData saveData = new GatherCellStateSaveData(state.CellId);

            IReadOnlyList<GatherCellResourceStack> stacks = state.ResourceStacks;

            for (int i = 0; i < stacks.Count; i++)
            {
                GatherCellResourceStackSaveData stackSaveData =
                    GatherCellResourceStackSaveData.FromRuntimeStack(stacks[i]);

                if (stackSaveData == null || !stackSaveData.IsValid)
                {
                    continue;
                }

                saveData.resourceStacks.Add(stackSaveData);
            }

            return saveData;
        }

        public GatherCellResourceState ToRuntimeState()
        {
            GatherCellResourceState state = new GatherCellResourceState(cellId);

            if (resourceStacks == null)
            {
                return state;
            }

            for (int i = 0; i < resourceStacks.Count; i++)
            {
                GatherCellResourceStackSaveData stackSaveData = resourceStacks[i];

                if (stackSaveData == null || !stackSaveData.IsValid)
                {
                    continue;
                }

                state.AddStack(stackSaveData.ToRuntimeStack());
            }

            return state;
        }
    }
}