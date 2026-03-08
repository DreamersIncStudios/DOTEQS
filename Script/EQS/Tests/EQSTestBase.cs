using DreamersIncStudio.IAUS.EQS;
using DreamersIncStudio.IAUS.EQS.Interfaces;
using Unity.Mathematics;
using UnityEngine;
namespace DreamersIncStudio.IAUS.EQS.Tests{
    public abstract class EQSTestBase : ScriptableObject, IEQSTest
    {

        public abstract float Evaluate(in QueryPoint point, in EQSContext context);
        public abstract float Evaluate(in QueryPointB point,  float3 position);

    }
}
