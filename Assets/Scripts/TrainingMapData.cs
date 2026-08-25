using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts
{
    public class TrainingMapData
    {
        public HashSet<Vector3Int> floorCells = new HashSet<Vector3Int>();
        public HashSet<Vector3Int> wallCells = new HashSet<Vector3Int>();
        public HashSet<Vector3Int> blockedCells = new HashSet<Vector3Int>();
        public HashSet<Vector3Int> stairsFirstCells = new HashSet<Vector3Int>();
        public HashSet<Vector3Int> stairsSecondCells = new HashSet<Vector3Int>();
        public HashSet<Vector3Int> stairsThirdCells = new HashSet<Vector3Int>();
        public List<Vector3Int> exitCells = new List<Vector3Int>();

        public float moveDuration;
        public float invalidMoveDuration;
        public float spreadInterval;
        public int floorIgnitionHeat;
        public int obstacleIgnitionHeat;
        public int stairsIgnitionHeat;
        public int heatPerTick;

        public static TrainingMapData Create(
            AgentMovement agentMovement,
            FireManager fireManager,
            Tilemap exitTilemap)
        {
            TrainingMapData mapData =
                new TrainingMapData();

            AddCells(
                agentMovement.floorTilemap,
                mapData.floorCells
            );

            AddCells(
                agentMovement.wallTilemap,
                mapData.wallCells
            );

            AddCells(
                agentMovement.BlockedFloor1,
                mapData.blockedCells
            );

            AddCells(
                agentMovement.BlockedFloor2,
                mapData.blockedCells
            );

            AddCells(
                agentMovement.BlockedFloor3,
                mapData.blockedCells
            );

            AddCells(
                agentMovement.BlockedFloor4,
                mapData.blockedCells
            );

            AddCells(
                agentMovement.stairsTilemapFirst,
                mapData.stairsFirstCells
            );

            AddCells(
                agentMovement.stairsTilemapSecond,
                mapData.stairsSecondCells
            );

            AddCells(
                agentMovement.stairsTilemapThird,
                mapData.stairsThirdCells
            );

            AddCells(
                exitTilemap,
                mapData.exitCells
            );

            float stepDistance =
                Vector3.Distance(
                    agentMovement.floorTilemap.GetCellCenterWorld(
                        Vector3Int.zero
                    ),
                    agentMovement.floorTilemap.GetCellCenterWorld(
                        Vector3Int.right
                    )
                );

            mapData.moveDuration =
                stepDistance /
                Mathf.Max(
                    0.01f,
                    agentMovement.moveSpeed
                );

            mapData.invalidMoveDuration =
                1f / 60f;

            mapData.spreadInterval =
                Mathf.Max(
                    0.01f,
                    fireManager.GetSpreadInterval()
                );

            mapData.floorIgnitionHeat =
                fireManager.GetFloorIgnitionHeat();

            mapData.obstacleIgnitionHeat =
                fireManager.GetObstacleIgnitionHeat();

            mapData.stairsIgnitionHeat =
                fireManager.GetStairsIgnitionHeat();

            mapData.heatPerTick =
                fireManager.GetHeatPerTick();

            return mapData;
        }

        public bool IsWall(Vector3Int cell)
        {
            return wallCells.Contains(cell);
        }

        public bool IsBlocked(Vector3Int cell)
        {
            return blockedCells.Contains(cell);
        }

        public bool HasFloor(Vector3Int cell)
        {
            return floorCells.Contains(cell);
        }

        public bool IsStairsFirst(Vector3Int cell)
        {
            return stairsFirstCells.Contains(cell);
        }

        public bool IsStairsSecond(Vector3Int cell)
        {
            return stairsSecondCells.Contains(cell);
        }

        public bool IsStairsThird(Vector3Int cell)
        {
            return stairsThirdCells.Contains(cell);
        }

        public bool IsStairs(Vector3Int cell)
        {
            return
                IsStairsFirst(cell) ||
                IsStairsSecond(cell) ||
                IsStairsThird(cell);
        }

        public bool IsExit(Vector3Int cell)
        {
            return exitCells.Contains(cell);
        }

        public float GetShortestPathDistance(Vector3Int startCell)
        {
            if (IsExit(startCell))
                return 0f;

            Queue<NavigationNode> open =
                new Queue<NavigationNode>();

            HashSet<Vector3Int> visited =
                new HashSet<Vector3Int>();

            open.Enqueue(
                new NavigationNode(
                    startCell,
                    DetermineCurrentFloor(startCell),
                    0
                )
            );

            visited.Add(startCell);

            while (open.Count > 0)
            {
                NavigationNode node = open.Dequeue();

                Vector3Int[] directions =
                {
                    Vector3Int.up,
                    Vector3Int.down,
                    Vector3Int.left,
                    Vector3Int.right
                };

                foreach (Vector3Int direction in directions)
                {
                    Vector3Int nextCell =
                        node.cell + direction;

                    if (!HasFloor(nextCell) ||
                        IsWall(nextCell) ||
                        IsBlocked(nextCell))
                    {
                        continue;
                    }

                    int nextFloor = node.floor;

                    ApplyStairTransition(
                        ref nextCell,
                        ref nextFloor
                    );

                    if (visited.Contains(nextCell))
                        continue;

                    if (IsExit(nextCell))
                        return node.distance + 1;

                    visited.Add(nextCell);

                    open.Enqueue(
                        new NavigationNode(
                            nextCell,
                            nextFloor,
                            node.distance + 1
                        )
                    );
                }
            }

            return floorCells.Count + 1f;
        }

        private void ApplyStairTransition(
            ref Vector3Int cell,
            ref int floor)
        {
            if (IsStairsFirst(cell))
            {
                if (floor == 1)
                {
                    floor = 2;
                    cell = new Vector3Int(6, -1, 0);
                }
                else if (floor == 2)
                {
                    floor = 1;
                    cell = new Vector3Int(6, -6, 0);
                }
            }
            else if (IsStairsSecond(cell))
            {
                if (floor == 2)
                {
                    floor = 3;
                    cell = new Vector3Int(6, 10, 0);
                }
                else if (floor == 3)
                {
                    floor = 2;
                    cell = new Vector3Int(6, 5, 0);
                }
            }
            else if (IsStairsThird(cell))
            {
                if (floor == 3)
                {
                    floor = 4;
                    cell = new Vector3Int(6, 21, 0);
                }
                else if (floor == 4)
                {
                    floor = 3;
                    cell = new Vector3Int(6, 16, 0);
                }
            }
        }

        private static int DetermineCurrentFloor(Vector3Int cell)
        {
            if (cell.y >= 18)
                return 4;

            if (cell.y >= 8)
                return 3;

            if (cell.y >= 0)
                return 2;

            return 1;
        }

        private class NavigationNode
        {
            public Vector3Int cell;
            public int floor;
            public int distance;

            public NavigationNode(
                Vector3Int cell,
                int floor,
                int distance)
            {
                this.cell = cell;
                this.floor = floor;
                this.distance = distance;
            }
        }

        private static void AddCells(
            Tilemap tilemap,
            HashSet<Vector3Int> cells)
        {
            foreach (Vector3Int cell
                     in tilemap.cellBounds.allPositionsWithin)
            {
                if (tilemap.HasTile(cell))
                {
                    cells.Add(cell);
                }
            }
        }

        private static void AddCells(
            Tilemap tilemap,
            List<Vector3Int> cells)
        {
            foreach (Vector3Int cell
                     in tilemap.cellBounds.allPositionsWithin)
            {
                if (tilemap.HasTile(cell))
                {
                    cells.Add(cell);
                }
            }
        }
    }
}
