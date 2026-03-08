using DreamersIncStudio.IAUS.EQS;
using DreamersIncStudio.IAUS.EQS.Generators;
using Unity.Entities;
using UnityEngine;

namespace DreamersIncStudio.IAUS.EQS.Authoring
{
    public class EQSBaker : MonoBehaviour
    {
        public EnvironmentQueryAsset Asset;


        class Baker : Baker<EQSBaker>
        {

            public override void Bake(EQSBaker authoring)
            {
                if (authoring.Asset == null)
                    return;
                
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddBuffer<QueryPointB>(entity);
                switch (authoring.Asset.Generator)
                {
                    case GridGenerator grid:
                        AddSharedComponent(entity, new Generators.Components.GridGenerator(grid));
                        break;
                    case DonutGenerator donut:
                        AddSharedComponent(entity, new Generators.Components.DonutGenerator(donut));
                        break;
                    case CircleGenerator circle:
                        AddSharedComponent(entity, new Generators.Components.CircleGenerator(circle));
                        break;
                    case NavMeshSampleGenerator navMesh:
                        AddSharedComponent(entity, new Generators.Components.NavMeshGenerator(navMesh));
                        break;
                    default:
                        throw new System.NotImplementedException();
                }
            }
        }
    }
}