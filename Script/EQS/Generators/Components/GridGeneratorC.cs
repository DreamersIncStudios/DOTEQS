using System.Collections.Generic;
using DreamersIncStudio.IAUS.EQS.Interfaces;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;
namespace DreamersIncStudio.IAUS.EQS.Generators.Components
{
    public struct GridGenerator : ISharedComponentData, IEQSGenerator
    {
        [SerializeField]
        private float size;
        [SerializeField, Range(2, 64)]
        private int divisions;
        [SerializeField, Range(0f, 1f)]
        private float noise;

        public GridGenerator(DreamersIncStudio.IAUS.EQS.Generators.GridGenerator generator)
        {
            size = generator.Size;
            divisions = generator.Divisions;
            noise = generator.Noise;
        }



        public IReadOnlyList<QueryPoint> Generate(EQSContext context)
        {
            throw new System.NotImplementedException();
        }
        public void GenerateBuffer(float3 QuerierPosition, DynamicBuffer<QueryPointB> queryBuffer )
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
