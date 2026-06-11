using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 单个评分的最低分数规则。
    /// 
    /// 例如：
    /// A 的 minimumScore = 600
    /// 表示分数 >= 600 时，至少可以获得 A 评分。
    /// </summary>
    [Serializable]
    public sealed class GatherScoreRatingRule
    {
        [SerializeField] private GatherRating rating = GatherRating.C;
        [SerializeField, Min(0)] private int minimumScore;

        public GatherRating Rating => rating;
        public int MinimumScore => minimumScore;

        public GatherScoreRatingRule()
        {
        }

        public GatherScoreRatingRule(GatherRating rating, int minimumScore)
        {
            this.rating = rating;
            this.minimumScore = Mathf.Max(0, minimumScore);
        }

        public void EditorValidate()
        {
            minimumScore = Mathf.Max(0, minimumScore);
        }
    }

    /// <summary>
    /// 小游戏分数转评分表。
    /// 
    /// 每一种小游戏都可以单独创建一张评分表。
    /// 例如：
    /// RatingTable_Match3Mining
    /// RatingTable_SliceHarvest
    /// </summary>
    [CreateAssetMenu(
        fileName = "RatingTable_NewGatherMiniGame",
        menuName = "Plant Game/Gather/Rating Score Table")]
    public sealed class GatherRatingScoreTable : ScriptableObject
    {
        [Header("Mini Game")]
        [SerializeField] private GatherMiniGameType miniGameType = GatherMiniGameType.None;

        [Header("Score Rules")]
        [SerializeField] private List<GatherScoreRatingRule> scoreRules = new List<GatherScoreRatingRule>();

        public GatherMiniGameType MiniGameType => miniGameType;
        public IReadOnlyList<GatherScoreRatingRule> ScoreRules => scoreRules;

        /// <summary>
        /// 根据分数计算评分。
        /// 
        /// 规则：
        /// 从所有满足 minimumScore 的规则里，选择评分最高的那个。
        /// </summary>
        public GatherRating EvaluateRating(int score)
        {
            int safeScore = Mathf.Max(0, score);
            GatherRating bestRating = GatherRating.None;

            for (int i = 0; i < scoreRules.Count; i++)
            {
                GatherScoreRatingRule rule = scoreRules[i];

                if (rule == null)
                {
                    continue;
                }

                if (rule.Rating == GatherRating.None)
                {
                    continue;
                }

                if (safeScore < rule.MinimumScore)
                {
                    continue;
                }

                if (rule.Rating > bestRating)
                {
                    bestRating = rule.Rating;
                }
            }

            return bestRating;
        }

        public bool MatchesMiniGame(GatherMiniGameType targetMiniGameType)
        {
            return miniGameType == targetMiniGameType;
        }

        private void Reset()
        {
            FillDefaultRules();
        }

        private void OnValidate()
        {
            if (scoreRules == null)
            {
                scoreRules = new List<GatherScoreRatingRule>();
            }

            for (int i = 0; i < scoreRules.Count; i++)
            {
                if (scoreRules[i] != null)
                {
                    scoreRules[i].EditorValidate();
                }
            }
        }

        [ContextMenu("Fill Default Rules")]
        private void FillDefaultRules()
        {
            scoreRules = new List<GatherScoreRatingRule>
            {
                new GatherScoreRatingRule(GatherRating.C, 0),
                new GatherScoreRatingRule(GatherRating.B, 300),
                new GatherScoreRatingRule(GatherRating.A, 600),
                new GatherScoreRatingRule(GatherRating.S, 850),
                new GatherScoreRatingRule(GatherRating.SS, 1000)
            };
        }
    }
}