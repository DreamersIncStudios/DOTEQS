using DreamersIncStudio.IAUS.EQS;
using DreamersIncStudio.IAUS.EQS.Interfaces;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
namespace DreamersIncStudio.IAUS.EQS.Tests
{
    [CreateAssetMenu(fileName = "EQS_DistanceToTargetTest", menuName = "IAUS/EQS/Tests/Distance To Target", order = 0)]
    public class DistanceToTargetTest : EQSTestBase
    {
        [SerializeField, Range(0.5f, 50f)] private float decayParam = 5f;
        [SerializeField] bool preferFar = false; // if true prefer point farther from target (e.g. for retreat)
        public float DecayParam => decayParam;
        public bool PreferFar => preferFar;
        public override float Evaluate(in QueryPoint point, in EQSContext context)
        {
            float distance = Vector3.Distance(context.TargetPosition, point.Position);
            float score = Mathf.Exp(-distance / decayParam);
            return preferFar ? 1 - score : score;
        }

        public override float Evaluate( in QueryPointB point,  float3 position)
        {
            float distance = Vector3.Distance(position, point.Position);
            float score = Mathf.Exp(-distance / decayParam);
            return preferFar ? 1 - score : score;
        }
    }

    public readonly struct DistanceToTargetTestC : IEQSTest
    {
        [Range(0.5f, 50f)] private readonly float decayParam;
         private readonly bool preferFar;

        public DistanceToTargetTestC(DistanceToTargetTest test)
        {
            this.preferFar = test.PreferFar;
            this.decayParam = test.DecayParam;
        }

        public float Evaluate(in QueryPoint point, in EQSContext context)
        {
            float distance = Vector3.Distance(context.TargetPosition, point.Position);
            float score = Mathf.Exp(-distance / decayParam);
            return preferFar ? 1 - score : score;
        }
        public float Evaluate(in QueryPointB point,  float3 position)
        {
            float distance = Vector3.Distance(position, point.Position);
            float score = Mathf.Exp(-distance / decayParam);
            return preferFar ? 1 - score : score;
        }
    }
}
