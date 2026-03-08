using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace DreamersIncStudio.IAUS.EQS
{

    public struct EQSContext
    {
        public float3 QuerierPosition { get; set; }
        public Transform Querier { get; set; }
        public float3 TargetPosition { get; set; }
        public Transform Target { get; set; }

        public static EQSContext From(Transform querier, Transform target = null)
        {
            EQSContext ctx = new EQSContext
            {
                Querier = querier,
                QuerierPosition = querier != null ? querier.position : Vector3.zero,
                Target = target,
                TargetPosition = target != null ? target.position : Vector3.zero
            };

            return ctx;
        }

        public void Refresh()
        {
            if (Querier != null) QuerierPosition = Querier.position;
            if (Target != null) TargetPosition = Target.position;
        }
    }
}
