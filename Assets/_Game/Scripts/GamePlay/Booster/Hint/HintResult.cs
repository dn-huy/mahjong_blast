
using System;

namespace GamePlay
{
    [Serializable]
    public struct HintResult
    {
        public int firstIndex;
        public int secondIndex;

        public HintResult(int first, int second)
        {
            firstIndex = first;
            secondIndex = second;
        }

        public bool IsValid =>
            firstIndex >= 0 && secondIndex >= 0;
    }
}
