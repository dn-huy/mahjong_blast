using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public static class DifficultyEvaluator
    {
        public static float EvaluateAfterMove(
            List<Tile> tiles,
            bool[] removed,
            List<int> previousFree,
            List<int> currentFree)
        {
            int remaining = 0;
            for (int i = 0; i < removed.Length; i++)
                if (!removed[i]) remaining++;

            if (remaining <= 1)
                return 0f;

            int freeCount = currentFree.Count;
            int possiblePairs = freeCount * (freeCount - 1) / 2;
            int maxPairs = remaining * (remaining - 1) / 2;

            float branchingRatio = maxPairs > 0
                ? Mathf.Clamp01((float)possiblePairs / maxPairs)
                : 0f;

            // Both free lists are ordered by tile index. Count newly unlocked
            // entries with two pointers; no HashSet allocation is needed.
            int newlyUnlocked = 0;
            int previousIndex = 0;

            for (int i = 0; i < currentFree.Count; i++)
            {
                int currentTile = currentFree[i];

                while (previousIndex < previousFree.Count &&
                       previousFree[previousIndex] < currentTile)
                    previousIndex++;

                if (previousIndex >= previousFree.Count ||
                    previousFree[previousIndex] != currentTile)
                    newlyUnlocked++;
            }

            float unlockRatio = Mathf.Clamp01(
                (float)newlyUnlocked / remaining
            );

            // Rules.GetFreeTiles already performed the exact geometry checks.
            // Every remaining tile not in currentFree is blocked.
            float blockedRatio = Mathf.Clamp01(
                (float)(remaining - freeCount) / remaining
            );

            float score =
                (1f - branchingRatio) * 0.55f +
                blockedRatio * 0.25f +
                (1f - unlockRatio) * 0.20f;

            return Mathf.Clamp01(score);
        }

        public static float GetTargetDifficulty(int difficulty)
        {
            return Mathf.InverseLerp(1f, 5f, difficulty);
        }
    }
}
