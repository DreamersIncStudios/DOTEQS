using System.Collections.Generic;
using DreamersIncStudio.IAUS.EQS;
using DreamersIncStudio.IAUS.EQS.Generators.Components;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using Random = UnityEngine.Random;

namespace IAUS.Systems.EQS
{
    public partial struct EQSUpdateSystem : ISystem
    {
        public bool DrawGizmos;
        public void OnCreate(ref SystemState state)
        {
            DrawGizmos = true;
        }
        

        public void OnDestroy(ref SystemState state) { }
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
    
            var depends = state.Dependency;
            
            depends = new QueryPlacementGridJob().ScheduleParallel(depends);
            depends = new QueryPlacementCircleJob().ScheduleParallel(depends);
            depends = new QueryPlacementDonutJob().ScheduleParallel(depends);
            depends = new QueryPlacementNavmeshJob().ScheduleParallel(depends);
            
            state.Dependency = depends;
       
        
        }
          #if UNITY_EDITOR
        const float NormalGizmoLength = 3f;

        void OnDrawGizmosSelected(DynamicBuffer<QueryPointB> query) {
            if (!DrawGizmos) return;

            for (int i = 0; i < query.Length; i++)
            {
                QueryPointB p = query[i];
                Gizmos.color = p.Score < 0.05f ? Color.red : Color.blue;
                Gizmos.DrawWireSphere(p.Position, 0.2f);


                Gizmos.DrawLine(p.Position, p.Position + p.Normal * NormalGizmoLength);
            }
        }
#endif
        
    }
    [BurstCompile]
    public partial struct QueryPlacementGridJob : IJobEntity
    {
        void Execute(Entity entity, DynamicBuffer<QueryPointB> queryBuffer,  in GridGenerator generator, in LocalToWorld transform)
        {   
            queryBuffer.Clear();
            generator.GenerateBuffer(transform.Position, queryBuffer);
            for (var i = 0; i < queryBuffer.Length; i++)
            {
                var point = queryBuffer[i];
            }
        }
        
    }
    [BurstCompile]
    public partial struct QueryPlacementCircleJob : IJobEntity
    {
        void Execute(Entity entity, DynamicBuffer<QueryPointB> queryBuffer,  in CircleGenerator generator, in LocalToWorld transform)
        {   
            queryBuffer.Clear();
            generator.GenerateBuffer(transform.Position, queryBuffer);
            for (var i = 0; i < queryBuffer.Length; i++)
            {
                var point = queryBuffer[i];
            }
        }
        
    }
    [BurstCompile]
    public partial struct QueryPlacementDonutJob : IJobEntity
    {
        void Execute(Entity entity, DynamicBuffer<QueryPointB> queryBuffer,  in DonutGenerator generator, in LocalToWorld transform)
        {   
            queryBuffer.Clear();
            generator.GenerateBuffer(transform.Position, queryBuffer);
            for (var i = 0; i < queryBuffer.Length; i++)
            {
                var point = queryBuffer[i];
            }
        }
        
    }
    [BurstCompile]
    public partial struct QueryPlacementNavmeshJob : IJobEntity
    {
        void Execute(Entity entity, DynamicBuffer<QueryPointB> queryBuffer,  in NavMeshGenerator generator, in LocalToWorld transform)
        {   
            queryBuffer.Clear();
            generator.GenerateBuffer(transform.Position, queryBuffer);
            for (var i = 0; i < queryBuffer.Length; i++)
            {
                var point = queryBuffer[i];
            }
        }
        
    }

}
