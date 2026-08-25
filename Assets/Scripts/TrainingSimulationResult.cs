using UnityEngine;

namespace Assets.Scripts
{
    public class TrainingSimulationResult
    {
        public Vector3Int finalCell;
        public bool agentDead;
        public bool agentEscaped;
        public float simulationTime;
        public int wallCollisionCount;
        public int blockedFloorCollisionCount;
    }
}
