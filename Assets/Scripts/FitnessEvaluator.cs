using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts
{
    public static class FitnessEvaluator
    {
        private const float WallCollisionPenalty = 25f;
        private const float BlockedFloorCollisionPenalty = 20f;

        public static float Evaluate(
            SimulationManager simulationManager,
            AgentMovement agentMovement,
            TrainingMapData mapData)
        {
            float fitness = 0f;

            if (simulationManager.HasAgentEscaped())
            {
                fitness += 10000f;

                fitness += 1000f - simulationManager.GetSimulationTime();
            }
            else if (simulationManager.AgentDead())
            {
                fitness -= 5000f;
            }

            float distance =
                mapData.GetShortestPathDistance(
                    agentMovement.GetCurrentCell()
                );

            fitness -= distance * 10f;
            fitness -= GetCollisionPenalty(
                agentMovement.GetWallCollisionCount(),
                agentMovement.GetBlockedFloorCollisionCount()
            );

            return fitness;
        }

        public static float Evaluate(
            TrainingSimulationResult simulationResult,
            TrainingMapData mapData)
        {
            float fitness = 0f;

            if (simulationResult.agentEscaped)
            {
                fitness += 10000f;

                fitness += 1000f - simulationResult.simulationTime;
            }
            else if (simulationResult.agentDead)
            {
                fitness -= 5000f;
            }

            float distance =
                mapData.GetShortestPathDistance(
                    simulationResult.finalCell
                );

            fitness -= distance * 10f;
            fitness -= GetCollisionPenalty(
                simulationResult.wallCollisionCount,
                simulationResult.blockedFloorCollisionCount
            );

            return fitness;
        }

        private static float GetCollisionPenalty(
            int wallCollisionCount,
            int blockedFloorCollisionCount)
        {
            return
                wallCollisionCount * WallCollisionPenalty +
                blockedFloorCollisionCount * BlockedFloorCollisionPenalty;
        }

    }
}
