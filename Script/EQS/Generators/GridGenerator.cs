using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;
namespace DreamersIncStudio.IAUS.EQS.Generators
{

    [CreateAssetMenu(menuName = "IAUS/EQS/Grid Generator", fileName = "EQS_Grid", order = 1)]
    public class GridGenerator : EQSGeneratorBase
    {
        [SerializeField]
        private float size = 10f;
        [SerializeField, Range(2, 64)] int divisions = 10;
        [SerializeField, Range(0f, 1f)] float noise = 0f;
        public float Noise => noise;
        public int Divisions => divisions;
        public float Size => size;

        public override IReadOnlyList<QueryPoint> Generate(EQSContext context)
        {
            int count = divisions * divisions;
            var points = new List<QueryPoint>(count);
            float step = 2f * size / divisions;

            for (int i = 0; i < count; i++)
            {
                int x = i % divisions;
                int z = i / divisions;

                float px = -size + x * step + step * .5f;
                float pz = -size + z * step + step * .5f;
                if (noise > 0)
                {
                    px += (Random.value - .5f) * noise * step;
                    pz += (Random.value - .5f) * noise * step;
                }

                float3 local = new float3(px, 0, pz);

                points.Add(new QueryPoint(context.QuerierPosition + local));
            }
            return points;
        }

        public override void GenerateBuffer(float3 QuerierPosition, DynamicBuffer<QueryPointB> queryBuffer )
        {
            int count = divisions * divisions;
            float step = 2f * size / divisions;

            for (int i = 0; i < count; i++)
            {
                int x = i % divisions;
                int z = i / divisions;

                float px = -size + x * step + step * .5f;
                float pz = -size + z * step + step * .5f;
                if (noise > 0)
                {
                    px += (Random.value - .5f) * noise * step;
                    pz += (Random.value - .5f) * noise * step;
                }

                float3 local = new float3(px, 0, pz);

                queryBuffer.Add(new QueryPointB(QuerierPosition + local));
            }
        }
    }

}
