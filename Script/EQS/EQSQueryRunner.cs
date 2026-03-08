using System.Collections.Generic;
using DreamersIncStudio.IAUS.EQS.Generators;
using DreamersIncStudio.IAUS.EQS.Interfaces;
using DreamersIncStudio.IAUS.EQS.Tests;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace DreamersIncStudio.IAUS.EQS
{
    public class EQSAgent : IComponentData
    {
        public List<IEQSTest> Tests;

        public EQSAgent()
        {
            Tests = new List<IEQSTest>();
        }
        public EQSAgent(EnvironmentQueryAsset asset)
        {
            Tests = new List<IEQSTest>();
            Tests.Add( new DistanceToTargetTestC((DistanceToTargetTest)asset.Tests[0]));
        }
    }

    public class EQSQueryRunner: IComponentData
    {
        
               #region Fields
        Transform transform;
        [SerializeField] EnvironmentQueryAsset query;
        
        [SerializeField] [Tooltip("Optional. If set, context target is updated from this.")]
        Transform target;

        public bool RunEveryFrame { get; set; } = true;

        [SerializeField] [Tooltip("Draw best (green) and candidates (blue/red) when selected and playing.")]
        bool drawGizmos = true;

        EQSContext context;
        EQSRunResult lastResult;

        #endregion

        public EnvironmentQueryAsset Query => query;
        public EQSRunResult LastResult => lastResult;
        public bool HasValidResult => lastResult.Success;
        public Vector3 BestPosition => lastResult.Success ? lastResult.BestPosition : transform.position;

        protected void Start() {
            if (query != null) {
                RunEveryFrame = query.Strategy == AgentStrategy.Continuous && !query.RunOnce;
                if (!RunEveryFrame) RunQuery();
            }

        }

        protected void Update() {
            if (RunEveryFrame && query != null) RunQuery();
        }

        /// <summary>
        /// Run the assigned query once and store the result in LastResult.
        /// </summary>
        public void RunQuery() {
            if (query == null) return;
            context = EQSContext.From(transform, target);
            lastResult = query.Run(context);
        }

        /// <summary>
        /// Run a specific query with optional target override.
        /// </summary>
        public EQSRunResult RunQuery(EnvironmentQueryAsset asset, Transform targetOverride = null) {
            EQSContext ctx = EQSContext.From(transform, targetOverride != null ? targetOverride : target);
            return asset != null ? asset.Run(ctx) : EQSRunResult.Failure();
        }

#if UNITY_EDITOR
        const float NormalGizmoLength = 3f;

        void OnDrawGizmosSelected() {
            if (!drawGizmos || !Application.isPlaying || query == null) return;
            if (lastResult.AllCandidates == null) return;

            for (int i = 0; i < lastResult.AllCandidates.Count; i++) {
                QueryPoint p = lastResult.AllCandidates[i];

                if (lastResult.Success && i == lastResult.BestIndex) {
                    Gizmos.color = Color.green;
                    Gizmos.DrawWireSphere(p.Position, 0.5f);
                } else {
                    Gizmos.color = p.Score < 0.05f ? Color.red : Color.blue;
                    Gizmos.DrawWireSphere(p.Position, 0.2f);
                }

                Gizmos.DrawLine(p.Position, p.Position + p.Normal * NormalGizmoLength);
            }
        }
#endif
    }
    
}