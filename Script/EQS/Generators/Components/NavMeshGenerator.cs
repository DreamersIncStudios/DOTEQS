using System.Collections.Generic;
using DreamersIncStudio.IAUS.EQS.Interfaces;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;
namespace DreamersIncStudio.IAUS.EQS.Generators.Components
{
    public struct NavMeshGenerator : ISharedComponentData, IEQSGenerator
    {
               #region Fields

        private float radius;

        private int sampleCount;

        private float maxSampleDistance;

        private int areaMask;
        #endregion
        public NavMeshGenerator(NavMeshSampleGenerator navmeshG)
        {
            radius = navmeshG.Radius;
            sampleCount = navmeshG.SampleCount;
            maxSampleDistance = navmeshG.MaxSampleDistance;
            areaMask = navmeshG.AreaMask;
        }
        public IReadOnlyList<QueryPoint> Generate(EQSContext context)
        {
            throw new System.NotImplementedException();
        }
        public void GenerateBuffer(float3 QuerierPosition, DynamicBuffer<QueryPointB> queryBuffer)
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
