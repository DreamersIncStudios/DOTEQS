using System.Collections.Generic;
using DreamersIncStudio.IAUS.EQS.Interfaces;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
namespace DreamersIncStudio.IAUS.EQS.Generators.Components
{
    public struct DonutGenerator : ISharedComponentData, IEQSGenerator
    {
                #region Fields

        private float innerRadius;

        private float outerRadius;

        private int rings;

        private int pointsPerRing;

        private bool offsetRings;

        #endregion
        public DonutGenerator(Generators.DonutGenerator donutG)
        {
            innerRadius = donutG.InnerRadius;
            outerRadius = donutG.OuterRadius;
            rings = donutG.Rings;
            pointsPerRing = donutG.PointsPerRing;
            offsetRings = donutG.OffsetRings;
        }
        public IReadOnlyList<QueryPoint> Generate(EQSContext context)
        {
            throw new System.NotImplementedException();
        }
        public void GenerateBuffer(float3 QuerierPosition, DynamicBuffer<QueryPointB> queryBuffer)
        {
            int total = rings * pointsPerRing;
            float ringStep = rings > 1 ? (outerRadius - innerRadius) / (rings - 1) : 0f;
            float angleStep = 2f * Mathf.PI / pointsPerRing;

            for (int r = 0; r < rings; r++) {
                float rad = innerRadius + r * ringStep;
                float offset = offsetRings ? angleStep * 0.5f : 0f;

                for (int p = 0; p < pointsPerRing; p++) {
                    float angle = offset + p * angleStep;
                    float x = rad * Mathf.Cos(angle);
                    float z = rad * Mathf.Sin(angle);
                    float3 local = new float3(x, 0f, z);
                    Vector3 world = QuerierPosition + local;
                    queryBuffer.Add(new QueryPointB(world));
                }

            }
        }
    }
}
