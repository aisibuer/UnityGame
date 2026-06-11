using UnityEngine;

namespace PlantGame.Data
{
    [CreateAssetMenu(
        fileName = "NewToolDefinition",
        menuName = "Plant Game/Data/Tool Definition"
    )]
    public sealed class ToolDefinition : GameDefinition
    {
        [Header("Tool Identity")]
        [SerializeField] private ToolType toolType;
        [SerializeField, Min(1)] private int level = 1;

        [Header("Use Timing")]
        [SerializeField, Min(0f)] private float useDuration = 1f;

        [Header("Legacy Gather Amount")]
        [Tooltip("旧版直接采集数量下限。正式采集系统接入后，不再作为主要采集数量来源。")]
        [SerializeField, Min(0)] private int minGatherAmount = 1;

        [Tooltip("旧版直接采集数量上限。正式采集系统接入后，不再作为主要采集数量来源。")]
        [SerializeField, Min(0)] private int maxGatherAmount = 1;

        public ToolType ToolType => toolType;
        public int Level => level;
        public float UseDuration => useDuration;

        /// <summary>
        /// 旧版采集数量下限。
        /// 
        /// 注意：
        /// 正式采集系统接入后，采集数量会由：
        /// GatherCellResourceState
        /// GatherToolHarvestProfile
        /// GatherRatingHarvestModifier
        /// GatherHarvestCalculator
        /// 共同决定。
        /// </summary>
        public int MinGatherAmount => minGatherAmount;

        /// <summary>
        /// 旧版采集数量上限。
        /// 
        /// 现在先保留，避免旧版 ExploreController 或测试代码报错。
        /// 后面阶段 6-6 接入正式采集系统后，可以再考虑删除。
        /// </summary>
        public int MaxGatherAmount => maxGatherAmount;

        private void OnValidate()
        {
            level = Mathf.Max(1, level);
            useDuration = Mathf.Max(0f, useDuration);

            minGatherAmount = Mathf.Max(0, minGatherAmount);
            maxGatherAmount = Mathf.Max(minGatherAmount, maxGatherAmount);
        }
    }
}