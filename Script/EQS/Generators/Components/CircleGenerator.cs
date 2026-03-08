using System.Collections.Generic;
using DreamersIncStudio.IAUS.EQS.Interfaces;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
namespace DreamersIncStudio.IAUS.EQS.Generators.Components
{
    public struct CircleGenerator : ISharedComponentData,IEQSGenerator
    {
                #region Fields

        private float radius;
        private int pointCount;

        #endregion
        public CircleGenerator(Generators.CircleGenerator circleG)
        {
            radius = circleG.Radius;
            pointCount = circleG.PointCount;
        }
        public IReadOnlyList<QueryPoint> Generate(EQSContext context)
        {
            throw new System.NotImplementedException();
        }
        public void GenerateBuffer(float3 QuerierPosition, DynamicBuffer<QueryPointB> queryBuffer)
        {
            float goldenAngle = Mathf.PI * (3f - Mathf.Sqrt(5f));

            for (int i = 0; i < pointCount; i++) {
                float r = radius * Mathf.Sqrt((i + 0.5f) / pointCount);
                float theta = i * goldenAngle;
                float x = r * Mathf.Cos(theta);
                float z = r * Mathf.Sin(theta);
                float3 local = new float3(x, 0f, z);
                Vector3 world = QuerierPosition + local;
                queryBuffer.Add(new QueryPointB(world));
            }
        }
    }
}
