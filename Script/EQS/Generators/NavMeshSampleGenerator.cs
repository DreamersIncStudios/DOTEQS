using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DreamersIncStudio.IAUS.EQS.Generators
{
    [CreateAssetMenu(menuName = "IAUS/EQS/Generators/NavMesh Sample", fileName = "EQS_NavMesh")]
    public class NavMeshSampleGenerator : EQSGeneratorBase {
        #region Fields

        [SerializeField] [Tooltip("Radius around querier to sample.")]
        float radius = 10f;

        [SerializeField] [Range(8, 256)] [Tooltip("Number of candidate points to try; only valid NavMesh hits are kept.")]
        int sampleCount = 48;

        [SerializeField] [Tooltip("Max distance for NavMesh.SamplePosition.")]
        float maxSampleDistance = 5f;

        [SerializeField] [Tooltip("NavMesh area mask; -1 = all areas.")]
        int areaMask = -1;

        public float Radius => radius;
        public int SampleCount => sampleCount;
        public float MaxSampleDistance => maxSampleDistance;
        public int AreaMask => areaMask;
        #endregion

        public override IReadOnlyList<QueryPoint> Generate(EQSContext context) {
            var points = new List<QueryPoint>(sampleCount);
            int mask = areaMask < 0 ? UnityEngine.AI.NavMesh.AllAreas : areaMask;

            for (int i = 0; i < sampleCount; i++) {
                float3 randomOffset = Random.insideUnitSphere * radius;
                randomOffset.y = 0f;
                Vector3 samplePos = context.QuerierPosition + randomOffset;

                if (UnityEngine.AI.NavMesh.SamplePosition(samplePos, out UnityEngine.AI.NavMeshHit hit, maxSampleDistance, mask)) {
                    points.Add(new QueryPoint(hit.position, hit.normal));
                }
            }

            return points;
        }
        public override void GenerateBuffer(float3 QuerierPosition, DynamicBuffer<QueryPointB> queryBuffer )
        {
            int mask = areaMask < 0 ? UnityEngine.AI.NavMesh.AllAreas : areaMask;

            for (int i = 0; i < sampleCount; i++) {
                float3 randomOffset = Random.insideUnitSphere * radius;
                randomOffset.y = 0f;
                Vector3 samplePos = QuerierPosition + randomOffset;

                if (UnityEngine.AI.NavMesh.SamplePosition(samplePos, out UnityEngine.AI.NavMeshHit hit, maxSampleDistance, mask)) {
                    queryBuffer.Add(new QueryPointB(hit.position, hit.normal));
                }
            }
        }
    }
}
