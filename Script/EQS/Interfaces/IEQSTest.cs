using Unity.Mathematics;

namespace DreamersIncStudio.IAUS.EQS.Interfaces
{
    public interface IEQSTest
    {
        float Evaluate(in QueryPoint point, in EQSContext context);
        float Evaluate(in QueryPointB point, float3 position);
        
    }
}
