using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
namespace DreamersIncStudio.IAUS.EQS.Generators
{
    [CreateAssetMenu(menuName = "IAUS/EQS/Generators/Circle", fileName = "EQS_Circle")]
    
    public class CircleGenerator  : EQSGeneratorBase {
        #region Fields

        [SerializeField] [Tooltip("Radius of the circle around the querier.")]
        float radius = 10f;

        [SerializeField] [Range(4, 256)] [Tooltip("Number of points; Fibonacci disc gives even distribution.")]
        int pointCount = 32;

        public float Radius => radius;
        public int PointCount => pointCount;
        #endregion

        public override IReadOnlyList<QueryPoint> Generate(EQSContext context) {
            var points = new List<QueryPoint>(pointCount);
            float goldenAngle = Mathf.PI * (3f - Mathf.Sqrt(5f));

            for (int i = 0; i < pointCount; i++) {
                float r = radius * Mathf.Sqrt((i + 0.5f) / pointCount);
                float theta = i * goldenAngle;
                float x = r * Mathf.Cos(theta);
                float z = r * Mathf.Sin(theta);
                float3 local = new float3(x, 0f, z);
                Vector3 world = context.QuerierPosition + local;
                points.Add(new QueryPoint(world));
            }

            return points;
        }
        public override void GenerateBuffer(float3 QuerierPosition, DynamicBuffer<QueryPointB> queryBuffer )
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
