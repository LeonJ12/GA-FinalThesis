using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public static class TrainingSimulation
    {
        private static readonly Vector3Int StairsF1ToF2 =
            new Vector3Int(6, -5, 0);

        private static readonly Vector3Int StairsF2ToF1 =
            new Vector3Int(6, -2, 0);

        private static readonly Vector3Int StairsF2ToF3 =
            new Vector3Int(6, 6, 0);

        private static readonly Vector3Int StairsF3ToF2 =
            new Vector3Int(6, 9, 0);

        private static readonly Vector3Int StairsF3ToF4 =
            new Vector3Int(6, 17, 0);

        private static readonly Vector3Int StairsF4ToF3 =
            new Vector3Int(6, 20, 0);

        public static TrainingSimulationResult Run(
            Genome genome,
            Vector3Int spawnCell,
            Vector3Int fireSpawnCell,
            TrainingMapData mapData)
        {
            TrainingState state =
                new TrainingState(
                    spawnCell,
                    fireSpawnCell,
                    DetermineCurrentFloor(spawnCell)
                );

            UpdateTerminalState(
                state,
                mapData
            );

            foreach (MoveDirection direction
                     in genome.genes)
            {
                if (
                    state.agentDead ||
                    state.agentEscaped
                )
                {
                    break;
                }

                bool moved =
                    TryMove(
                        direction,
                        state,
                        mapData
                    );

                float deltaTime =
                    moved
                        ? mapData.moveDuration
                        : mapData.invalidMoveDuration;

                AdvanceTime(
                    state,
                    mapData,
                    deltaTime
                );

                UpdateTerminalState(
                    state,
                    mapData
                );
            }

            return new TrainingSimulationResult
            {
                finalCell = state.currentCell,
                agentDead = state.agentDead,
                agentEscaped = state.agentEscaped,
                simulationTime = state.simulationTime,
                wallCollisionCount = state.wallCollisionCount,
                blockedFloorCollisionCount = state.blockedFloorCollisionCount
            };
        }

        private static void AdvanceTime(
            TrainingState state,
            TrainingMapData mapData,
            float deltaTime)
        {
            state.simulationTime += deltaTime;
            state.spreadTimer += deltaTime;

            while (
                state.spreadTimer >=
                mapData.spreadInterval
            )
            {
                state.spreadTimer -=
                    mapData.spreadInterval;

                SpreadFire(
                    state,
                    mapData
                );

                if (state.fireCells.Contains(state.currentCell))
                {
                    state.agentDead = true;
                    return;
                }
            }
        }

        private static void SpreadFire(
            TrainingState state,
            TrainingMapData mapData)
        {
            List<Vector3Int> currentFireCells =
                new List<Vector3Int>(
                    state.fireCells
                );

            foreach (Vector3Int fireCell
                     in currentFireCells)
            {
                TrySpread(
                    fireCell + Vector3Int.up,
                    state,
                    mapData
                );

                TrySpread(
                    fireCell + Vector3Int.down,
                    state,
                    mapData
                );

                TrySpread(
                    fireCell + Vector3Int.left,
                    state,
                    mapData
                );

                TrySpread(
                    fireCell + Vector3Int.right,
                    state,
                    mapData
                );
            }

            IgniteHeatedCells(
                state,
                mapData
            );
        }

        private static void TrySpread(
            Vector3Int cell,
            TrainingState state,
            TrainingMapData mapData)
        {
            if (state.fireCells.Contains(cell))
                return;

            if (!mapData.HasFloor(cell))
                return;

            if (mapData.IsWall(cell))
                return;

            if (!state.heatCells.ContainsKey(cell))
            {
                state.heatCells[cell] = 0;
            }

            state.heatCells[cell] +=
                mapData.heatPerTick;
        }

        private static void IgniteHeatedCells(
            TrainingState state,
            TrainingMapData mapData)
        {
            List<Vector3Int> cellsToIgnite =
                new List<Vector3Int>();

            foreach (KeyValuePair<Vector3Int, int> heatCell
                     in state.heatCells)
            {
                Vector3Int cell = heatCell.Key;
                int heat = heatCell.Value;

                int ignitionHeat =
                    mapData.floorIgnitionHeat;

                if (mapData.IsBlocked(cell))
                {
                    ignitionHeat =
                        mapData.obstacleIgnitionHeat;
                }
                else if (mapData.IsStairs(cell))
                {
                    ignitionHeat =
                        mapData.stairsIgnitionHeat;
                }

                if (heat >= ignitionHeat)
                {
                    cellsToIgnite.Add(cell);
                }
            }

            foreach (Vector3Int cell
                     in cellsToIgnite)
            {
                state.fireCells.Add(cell);
                state.heatCells.Remove(cell);
            }
        }

        private static bool TryMove(
            MoveDirection direction,
            TrainingState state,
            TrainingMapData mapData)
        {
            Vector3Int moveDirection =
                GetMoveVector(direction);

            Vector3Int nextCell =
                state.currentCell +
                moveDirection;

            if (!mapData.HasFloor(nextCell))
                return false;

            if (mapData.IsWall(nextCell))
            {
                state.wallCollisionCount++;
                return false;
            }

            if (mapData.IsBlocked(nextCell))
            {
                state.blockedFloorCollisionCount++;
                return false;
            }

            state.currentCell = nextCell;

            CheckStairs(
                state,
                mapData
            );

            return true;
        }

        private static void CheckStairs(
            TrainingState state,
            TrainingMapData mapData)
        {
            if (mapData.IsStairsFirst(state.currentCell))
            {
                if (state.currentFloor == 1)
                {
                    state.currentFloor = 2;
                    state.currentCell =
                        StairsF2ToF1 +
                        Vector3Int.up;
                }
                else if (state.currentFloor == 2)
                {
                    state.currentFloor = 1;
                    state.currentCell =
                        StairsF1ToF2 +
                        Vector3Int.down;
                }
            }
            else if (mapData.IsStairsSecond(state.currentCell))
            {
                if (state.currentFloor == 2)
                {
                    state.currentFloor = 3;
                    state.currentCell =
                        StairsF3ToF2 +
                        Vector3Int.up;
                }
                else if (state.currentFloor == 3)
                {
                    state.currentFloor = 2;
                    state.currentCell =
                        StairsF2ToF3 +
                        Vector3Int.down;
                }
            }
            else if (mapData.IsStairsThird(state.currentCell))
            {
                if (state.currentFloor == 3)
                {
                    state.currentFloor = 4;
                    state.currentCell =
                        StairsF4ToF3 +
                        Vector3Int.up;
                }
                else if (state.currentFloor == 4)
                {
                    state.currentFloor = 3;
                    state.currentCell =
                        StairsF3ToF4 +
                        Vector3Int.down;
                }
            }
        }

        private static void UpdateTerminalState(
            TrainingState state,
            TrainingMapData mapData)
        {
            if (state.fireCells.Contains(state.currentCell))
            {
                state.agentDead = true;
                state.agentEscaped = false;
                return;
            }

            if (mapData.IsExit(state.currentCell))
            {
                state.agentEscaped = true;
            }
        }

        private static int DetermineCurrentFloor(
            Vector3Int cell)
        {
            if (cell.y >= 18)
            {
                return 4;
            }

            if (cell.y >= 8)
            {
                return 3;
            }

            if (cell.y >= 0)
            {
                return 2;
            }

            return 1;
        }

        private static Vector3Int GetMoveVector(
            MoveDirection direction)
        {
            switch (direction)
            {
                case MoveDirection.Up:
                    return Vector3Int.up;

                case MoveDirection.Down:
                    return Vector3Int.down;

                case MoveDirection.Left:
                    return Vector3Int.left;

                case MoveDirection.Right:
                    return Vector3Int.right;

                default:
                    return Vector3Int.zero;
            }
        }

        private class TrainingState
        {
            public Vector3Int currentCell;
            public int currentFloor;
            public bool agentDead;
            public bool agentEscaped;
            public float simulationTime;
            public float spreadTimer;
            public int wallCollisionCount;
            public int blockedFloorCollisionCount;
            public HashSet<Vector3Int> fireCells =
                new HashSet<Vector3Int>();

            public Dictionary<Vector3Int, int> heatCells =
                new Dictionary<Vector3Int, int>();

            public TrainingState(
                Vector3Int spawnCell,
                Vector3Int fireSpawnCell,
                int floor)
            {
                currentCell = spawnCell;
                currentFloor = floor;
                fireCells.Add(fireSpawnCell);
            }
        }
    }
}
