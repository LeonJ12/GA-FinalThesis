using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts
{
    public class FireManager : MonoBehaviour
    {
        public Tilemap stairsTilemapFirst;
        public Tilemap stairsTilemapSecond;
        public Tilemap stairsTilemapThird;
        public Tilemap floorTilemap;
        public Tilemap wallTilemap;
        public Tilemap fireTilemap;
        public TileBase fireTile;
        private HashSet<Vector3Int> fireCells = new HashSet<Vector3Int>();
        public float spreadInterval = 2f;
        private float spreadTimer;
        public Tilemap blockedFloor1;
        public Tilemap blockedFloor2;
        public Tilemap blockedFloor3;
        public Tilemap blockedFloor4;
        [SerializeField]
        private int floorIgnitionHeat = 5;

        [SerializeField]
        private int obstacleIgnitionHeat = 2;
        [SerializeField]
        private int stairsIgnitionHeat = 3;

        [SerializeField]
        private int heatPerTick = 1;
        private Dictionary<Vector3Int, int> heatCells =
    new Dictionary<Vector3Int, int>();

        void Start()
        {
        }


        void Update()
        {
            spreadTimer += Time.deltaTime;

            if (spreadTimer >= spreadInterval)
            {
                spreadTimer = 0f;

                SpreadFire();
            }
        }
        public void SpawnFire(Vector3Int cell)
        {
            if (fireCells.Contains(cell))
                return;

            fireCells.Add(cell);

            fireTilemap.SetTile(
                cell,
                fireTile
            );
        }
        private void SpreadFire()
        {
            foreach (Vector3Int fireCell in fireCells)
            {
                TrySpread(fireCell + Vector3Int.up);

                TrySpread(fireCell + Vector3Int.down);

                TrySpread(fireCell + Vector3Int.left);

                TrySpread(fireCell + Vector3Int.right);
            }

            CheckIgnitions();
        }
        private void TrySpread(Vector3Int cell)
        {
            if (fireCells.Contains(cell))
                return;

            if (!floorTilemap.HasTile(cell))
                return;

            if (wallTilemap.HasTile(cell))
                return;

            if (!heatCells.ContainsKey(cell))
            {
                heatCells[cell] = 0;
            }

            heatCells[cell] += heatPerTick;
        }
        private void CheckIgnitions()
        {
            List<Vector3Int> cellsToIgnite = new List<Vector3Int>();
            foreach (var heatCell in heatCells)
            {
                Vector3Int cell = heatCell.Key;
                int heat = heatCell.Value;

                int ignitionHeat;

                if (IsObstacle(cell))
                {
                    ignitionHeat = obstacleIgnitionHeat; // private int obstacleIgnitionHeat = 2;
                }
                else if (IsStairs(cell))
                {
                    ignitionHeat = stairsIgnitionHeat; // private int floorIgnitionHeat = 5;
                }
                else
                {
                    ignitionHeat = floorIgnitionHeat; // private int floorIgnitionHeat = 5;
                }

                if (heat >= ignitionHeat)
                {
                    cellsToIgnite.Add(cell);
                }
            }

            foreach (Vector3Int cell in cellsToIgnite)
            {
                SpawnFire(cell);

                heatCells.Remove(cell);
            }

        }
        private bool IsObstacle(Vector3Int cell)
        {
            return
                blockedFloor1.HasTile(cell) ||
                blockedFloor2.HasTile(cell) ||
                blockedFloor3.HasTile(cell) ||
                blockedFloor4.HasTile(cell);
        }

        private bool IsStairs(Vector3Int cell)
        {
            return
                stairsTilemapFirst.HasTile(cell) ||
                stairsTilemapSecond.HasTile(cell) ||
                stairsTilemapThird.HasTile(cell);
        }
        public bool IsCellOnFire(Vector3Int cell)
        {
            return fireCells.Contains(cell);
        }
        public float GetSpreadInterval()
        {
            return spreadInterval;
        }
        public int GetFloorIgnitionHeat()
        {
            return floorIgnitionHeat;
        }
        public int GetObstacleIgnitionHeat()
        {
            return obstacleIgnitionHeat;
        }
        public int GetStairsIgnitionHeat()
        {
            return stairsIgnitionHeat;
        }
        public int GetHeatPerTick()
        {
            return heatPerTick;
        }
        // za reset
        public void ResetFire()
        {
            fireTilemap.ClearAllTiles();

            fireCells.Clear();

            heatCells.Clear();
        }
    }
}
