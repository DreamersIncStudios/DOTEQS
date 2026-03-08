using System.Collections.Generic;
using DreamersIncStudio.IAUS.EQS.Interfaces;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
namespace DreamersIncStudio.IAUS.EQS.Generators
{
    public abstract class EQSGeneratorBase: ScriptableObject, IEQSGenerator
    {
        public abstract IReadOnlyList<QueryPoint> Generate(EQSContext context);
        public abstract  void  GenerateBuffer(float3 QuerierPosition, DynamicBuffer<QueryPointB> queryBuffer );
    }
    
   
}
