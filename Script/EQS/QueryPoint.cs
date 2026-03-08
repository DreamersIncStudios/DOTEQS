using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace DreamersIncStudio.IAUS.EQS
{
    public class QueryPoint
    {
        public float3 Position;
        public float3 Normal;
        public float Score;
        public bool Valid;

        public QueryPoint(float3 position, float3 normal = default)
        {
            Position = position;
            Normal = normal.Equals(default) ? Vector3.up : normal;
            Score = 1f;
            Valid = true;
        }
    }
    [InternalBufferCapacity(0)]
    public struct QueryPointB : IBufferElementData
    {
        public float3 Position;
        public float3 Normal;
        public float Score;
        public bool Valid;

        public QueryPointB(float3 position, float3 normal = default)
        {
            Position = position;
            Normal = normal.Equals(default) ? Vector3.up : normal;
            Score = 1f;
            Valid = true;
        }
    }
}