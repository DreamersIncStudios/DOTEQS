using System.Collections.Generic;
using DreamersIncStudio.IAUS.EQS.Generators;
using DreamersIncStudio.IAUS.EQS.Interfaces;
using UnityEngine;
namespace DreamersIncStudio.IAUS.EQS
{
    [CreateAssetMenu(fileName = "EnvironmentQuery", menuName = "IAUS/EQS/EnvironmentQuery", order = 1)]
    public class EnvironmentQueryAsset : ScriptableObject
    {
        #region Fields

        [SerializeField] [Tooltip("Produces candidate points. Required.")]
        Generators.EQSGeneratorBase generator;

        [SerializeField] [Tooltip("Tests applied to each point; scores are multiplied. Order does not affect result.")]
        List<Tests.EQSTestBase> tests = new List<Tests.EQSTestBase>();

        [Header("Agent strategy")]
        [SerializeField]
        [Tooltip(
            "Continuous: re-evaluate every frame, switch only if better. OnArrival: re-query after reaching each point + wait.")]
        AgentStrategy agentStrategy = AgentStrategy.Continuous;

        [SerializeField] [Tooltip("For OnArrival: seconds to wait at destination before choosing next point.")]
        float waitDuration = 1f;

        [SerializeField] [Tooltip("For Continuous: run query once and stick to that point (e.g. Find Cover).")]
        bool runOnce = false;

        #endregion

        public EQSGeneratorBase Generator => generator;
        public IReadOnlyList<IEQSTest> Tests => tests;
        public AgentStrategy Strategy => agentStrategy;
        public float WaitDuration => waitDuration;
        public bool RunOnce => runOnce;

        /// <summary>
        /// Run this query with the given context. Returns best point and full candidate list for debugging.
        /// </summary>
        public EQSRunResult Run(EQSContext context) {
            return EQSExecutor.Run(this, context);
        }
    }
    
    public enum AgentStrategy
    {
        Continuous, OnArrival
    }
    
    public static class EQSExecutor {
        /// <summary>
        /// Execute the query and return the best-scoring point (if any).
        /// </summary>
        public static EQSRunResult Run(EnvironmentQueryAsset query, EQSContext context) {
            if (query == null || query.Generator == null) return EQSRunResult.Failure();
            context.Refresh();

            var candidates = query.Generator.Generate(context);
            if (candidates == null || candidates.Count == 0) return EQSRunResult.Failure();
            
            var tests = query.Tests;
            int bestIndex = -1;
            float bestScore = 0f;
            var scored = new List<QueryPoint>(candidates.Count);
            
            for (int i = 0; i < candidates.Count; i++) {
                QueryPoint p = candidates[i];
                if (!p.Valid) continue;
                float score = 1f;
            
                if (tests != null) {
                    for (int t = 0; t < tests.Count; t++) {
                        score *= tests[t].Evaluate(in p, in context);
                        if (score <= 0f) break;
                    }
                }
            
                p.Score = score;
                scored.Add(p);
            
                if (score > bestScore) {
                    bestScore = score;
                    bestIndex = scored.Count - 1;
                }
            
            }
            
            QueryPoint best = bestIndex >= 0 ? scored[bestIndex] : default;
            return new EQSRunResult {
                Success = bestIndex >= 0,
                BestPosition = bestIndex >= 0 ? best.Position : default,
                BestScore = bestIndex >= 0 ? best.Score : 0f,
                BestIndex = bestIndex,
                AllCandidates = scored
            };
        }
    }
}

