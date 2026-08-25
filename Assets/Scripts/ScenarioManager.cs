using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class ScenarioManager : MonoBehaviour
    {
        [SerializeField]
        private int selectedScenario = 0;

        [SerializeField]
        private List<Scenario> scenarios =
            new List<Scenario>();

        public AgentMovement agentMovement;

        public FireManager fireManager;
        public SimulationManager simulationManager;

        private void Start()
        {
            LoadScenario();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetScenario();
            }
        }

        private void LoadScenario()
        {
            if (scenarios.Count == 0)
                return;

            Scenario scenario =
                scenarios[selectedScenario];

            agentMovement.SetSpawnCell(
                scenario.agentSpawnCells[0]
            );

            fireManager.SpawnFire(
                scenario.fireSpawnCells[0]
            );

            Debug.Log(
                $"Loaded Scenario: {scenario.scenarioName}"
            );
        }
        public List<Vector3Int> GetTrainingSpawnCells()
        {
            return
                scenarios[selectedScenario]
                    .agentSpawnCells;
        }
        public Vector3Int GetCurrentFireSpawnCell()
        {
            return
                scenarios[selectedScenario]
                    .fireSpawnCells[0];
        }

        public List<Vector3Int> GetTrainingFireSpawnCells()
        {
            Scenario scenario = scenarios[selectedScenario];
            return scenario.fireSpawnCells;
        }
        // za reset za rucno i za algoritamski reset
        public void ResetScenario()
        {
            Scenario scenario =
                scenarios[selectedScenario];

            simulationManager.ResetSimulation();

            fireManager.ResetFire();

            agentMovement.ResetAgent(
                scenario.agentSpawnCells[0]
            );

            fireManager.SpawnFire(
                scenario.fireSpawnCells[0]
            );

            Debug.Log(
                $"Scenario Reset: {scenario.scenarioName}"
            );
        }
        public void ResetScenario(
    Vector3Int agentSpawnCell)
        {
            Scenario scenario =
                scenarios[selectedScenario];

            simulationManager.ResetSimulation();

            fireManager.ResetFire();

            agentMovement.ResetAgent(
                agentSpawnCell
            );

            fireManager.SpawnFire(
                scenario.fireSpawnCells[0]
            );
        }

        public void ResetScenario(
            Vector3Int agentSpawnCell,
            Vector3Int fireSpawnCell)
        {
            simulationManager.ResetSimulation();

            fireManager.ResetFire();

            agentMovement.ResetAgent(
                agentSpawnCell
            );

            fireManager.SpawnFire(
                fireSpawnCell
            );
        }

    }
}
