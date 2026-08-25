using UnityEngine;

namespace Assets.Scripts
{
    public class SimulationManager : MonoBehaviour
    {
        [Header("Simulation State")]

        [SerializeField]
        private bool simulationRunning = true;

        [SerializeField]
        private bool agentDead = false;

        [SerializeField]
        private bool agentEscaped = false;

        [SerializeField]
        private float simulationTime = 0f;

        [SerializeField]
        private string result = "Running";
        private void Awake()
        {
            Time.timeScale = 1f;
        }
        private void Update()
        {
            if (!simulationRunning)
                return;

            simulationTime += Time.deltaTime;
        }

        public void AgentDied()
        {
            if (!simulationRunning)
                return;

            agentDead = true;

            result = "Dead";

            EndSimulation();
        }

        public void AgentEscaped()
        {
            if (!simulationRunning)
                return;

            agentEscaped = true;

            result = "Escaped";

            EndSimulation();
        }

        private void EndSimulation()
        {
            simulationRunning = false;

            Debug.Log(
                $"Simulation Ended | Result: {result} | Time: {simulationTime:F2}s"
            );

            Time.timeScale = 0f;
        }
        public bool IsSimulationFinished()
        {
            return !simulationRunning;
        }

        public bool HasAgentEscaped()
        {
            return agentEscaped;
        }

        public bool AgentDead()
        {
            return agentDead;
        }

        public float GetSimulationTime()
        {
            return simulationTime;
        }
        // za reset
        public void ResetSimulation()
        {
            simulationRunning = true;

            agentDead = false;

            agentEscaped = false;

            simulationTime = 0f;

            result = "Running";

            Time.timeScale = 1f;
        }
    }
}