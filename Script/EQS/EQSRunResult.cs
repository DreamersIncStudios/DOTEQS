using System.Collections.Generic;
using Unity.Mathematics;
namespace DreamersIncStudio.IAUS.EQS
{
    public struct EQSRunResult
    {
        public bool Success;
        public float3 BestPosition;
        public float BestScore;
        public int BestIndex;
        public IReadOnlyList<QueryPoint> AllCandidates;

        public static EQSRunResult Failure()
        {
            return new EQSRunResult
            {
                Success = false,
                BestPosition = float3.zero,
                BestScore = 0,
                BestIndex = -1
            };
        }
    }
}
