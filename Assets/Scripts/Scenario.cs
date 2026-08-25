using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    [System.Serializable]
    public class Scenario
    {
        public string scenarioName;

        public List<Vector3Int> agentSpawnCells = new List<Vector3Int>();
        public List<Vector3Int> fireSpawnCells = new List<Vector3Int>();
    }
}
