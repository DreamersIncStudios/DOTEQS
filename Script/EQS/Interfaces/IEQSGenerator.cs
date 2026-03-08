using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;

namespace DreamersIncStudio.IAUS.EQS.Interfaces
{
    public interface IEQSGenerator
    {
        IReadOnlyList<QueryPoint> Generate(EQSContext context);
       void  GenerateBuffer(float3 QuerierPosition, DynamicBuffer<QueryPointB> queryBuffer);
    }
}
