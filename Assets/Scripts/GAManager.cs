using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
namespace Assets.Scripts
{
    public class GAManager : MonoBehaviour
    {
        private int currentSpawnIndex;

        private float currentGenomeFitness;

        private List<Vector3Int> trainingSpawnCells;
        private List<Vector3Int> trainingFireSpawnCells;

        public Tilemap exitTilemap;
        public GAAgentController gaAgentController;

        public ScenarioManager scenarioManager;

        public SimulationManager simulationManager;

        public AgentMovement agentMovement;
        private int currentGenomeIndex;
        private int currentFireIndex;

        private bool evaluationStarted;
        private int currentGeneration;
        [SerializeField]
        private bool trainingMode = true;
        [SerializeField]
        private bool useFastTrainingSimulation = true;
        [SerializeField]
        private int tournamentSize = 3;

        [SerializeField]
        private int populationSize = 50;

        [SerializeField]
        private int chromosomeLength = 200;

        [SerializeField]
        private float mutationRate = 0.05f;

        [SerializeField]
        private int maxGenerations = 20;

        [SerializeField]
        private float elitePercentage = 0.05f;
        private int GetEliteCount()
        {
            return Mathf.Max(1, Mathf.RoundToInt(populationSize * elitePercentage));
        }
        private Genome[] GetEliteGenomes()
        {
            int eliteCount = GetEliteCount();

            Genome[] sortedGenomes = population.genomes.ToArray();

            System.Array.Sort(sortedGenomes, (a, b) => b.fitness.CompareTo(a.fitness));

            Genome[] elites = new Genome[eliteCount];

            for (int i = 0; i < eliteCount; i++)
            {
                elites[i] = sortedGenomes[i];
            }

            return elites;
        }

        private Population population;
        private TrainingMapData trainingMapData;

        // za spremanje najbolje jedinke
        private Genome bestGenomeEver;

        private float bestFitnessEver =
            float.MinValue;

        //test mode
        private void StartTestMode()
        {
            scenarioManager.ResetScenario();

            gaAgentController.SetGenome(
                bestGenomeEver
            );

            evaluationStarted = true;

            Debug.Log(
                "Test Mode Started"
            );
        }

        public void StartTesting()
        {
            if (bestGenomeEver == null)
            {
                Debug.LogError(
                    "No trained genome!"
                );

                return;
            }

            StartTestMode();
        }

        private void Start()
        {
            if (trainingMode)
            {
                CreatePopulation();

                trainingSpawnCells = scenarioManager.GetTrainingSpawnCells();
                trainingFireSpawnCells =
                    scenarioManager.GetTrainingFireSpawnCells();

                trainingMapData =
                    TrainingMapData.Create(
                        agentMovement,
                        agentMovement.fireManager,
                        exitTilemap
                    );

                if (useFastTrainingSimulation)
                {
                    RunFastTraining();
                    return;
                }

                StartGenomeEvaluation();
            }
        }

        //najbolja jedinka
        private void UpdateBestGenome()
        {
            foreach (Genome genome in population.genomes)
            {
                if (
                    genome.fitness >
                    bestFitnessEver
                )
                {
                    bestFitnessEver =
                        genome.fitness;

                    bestGenomeEver =
                        genome;
                }
            }
        }
        private void CreatePopulation()
        {
            population = new Population();

            for (int i = 0; i < populationSize; i++)
            {
                population.genomes.Add(Genome.CreateRandomGenome(chromosomeLength));
            }
        }
        private void Update()
        {
            if (!trainingMode && Input.GetKeyDown(KeyCode.T))
            {
                StartTesting();
            }
            if (!evaluationStarted)
                return;

            bool simulationFinished =
                simulationManager.IsSimulationFinished();

            bool genomeFinished =
                gaAgentController.IsFinished();

            if (!simulationFinished &&
                !genomeFinished)
            {
                return;
            }
            if (!trainingMode)
            {
                float testfitness =
                    FitnessEvaluator.Evaluate(
                        simulationManager,
                        agentMovement,
                        trainingMapData
                    );

                Debug.Log(
                    $"Test Fitness: {testfitness}"
                );

                evaluationStarted = false;

                return;
            }
            Genome genome =
                population.genomes[
                    currentGenomeIndex
                ];

            float fitness =
                FitnessEvaluator.Evaluate(
                    simulationManager,
                    agentMovement,
                    trainingMapData
                );

            currentGenomeFitness += fitness;

            evaluationStarted = false;

            if (currentSpawnIndex < trainingSpawnCells.Count - 1)
            {
                currentSpawnIndex++;
                StartGenomeEvaluation();
                return;
            }

            if (currentFireIndex < trainingFireSpawnCells.Count - 1)
            {
                currentSpawnIndex = 0;
                currentFireIndex++;
                StartGenomeEvaluation();
                return;
            }

            int evaluationCount =
                trainingSpawnCells.Count *
                trainingFireSpawnCells.Count;

            genome.fitness = currentGenomeFitness / evaluationCount;

            Debug.Log(
                $"Genome {currentGenomeIndex} Fitness: {genome.fitness}"
            );

            currentGenomeFitness = 0f;

            currentSpawnIndex = 0;
            currentFireIndex = 0;

            currentGenomeIndex++;

            StartGenomeEvaluation();
        }
        private void StartGenomeEvaluation()
        {
            if (currentGenomeIndex >= population.genomes.Count)
            {
                Debug.Log("Generation Finished");

                PrintGenerationStatistics();

                currentGeneration++;

                if (currentGeneration >= maxGenerations)
                {
                    Debug.Log(
                        "Training Finished"
                    );

                    Debug.Log(
                        $"Best Fitness Ever: {bestFitnessEver}"
                    );

                    evaluationStarted = false;
                    trainingMode = false;

                    return;
                }

                population =
                    CreateNextGeneration();

                currentGenomeIndex = 0;

                StartGenomeEvaluation();

                return;
            }

            scenarioManager.ResetScenario(
                trainingSpawnCells[
                    currentSpawnIndex
                ],
                trainingFireSpawnCells[
                    currentFireIndex
                ]
            );

            gaAgentController.SetGenome(
                population.genomes[
                    currentGenomeIndex
                ]
            );

            evaluationStarted = true;

        }
        private void RunFastTraining()
        {
            for (
                currentGeneration = 0;
                currentGeneration < maxGenerations;
                currentGeneration++
            )
            {
                EvaluatePopulationFast();

                Debug.Log("Generation Finished");

                PrintGenerationStatistics();

                if (
                    currentGeneration <
                    maxGenerations - 1
                )
                {
                    population =
                        CreateNextGeneration();
                }
            }

            evaluationStarted = false;
            trainingMode = false;
            currentGenomeIndex = 0;
            currentSpawnIndex = 0;
            currentFireIndex = 0;
            currentGenomeFitness = 0f;

            Debug.Log(
                "Training Finished"
            );

            Debug.Log(
                $"Best Fitness Ever: {bestFitnessEver}"
            );
        }
        private void EvaluatePopulationFast()
        {
            for (
                currentGenomeIndex = 0;
                currentGenomeIndex < population.genomes.Count;
                currentGenomeIndex++
            )
            {
                Genome genome =
                    population.genomes[
                        currentGenomeIndex
                    ];

                float totalFitness = 0f;

                foreach (Vector3Int fireSpawnCell
                         in trainingFireSpawnCells)
                {
                    foreach (Vector3Int spawnCell
                             in trainingSpawnCells)
                    {
                        TrainingSimulationResult result =
                            TrainingSimulation.Run(
                                genome,
                                spawnCell,
                                fireSpawnCell,
                                trainingMapData
                            );

                        totalFitness +=
                            FitnessEvaluator.Evaluate(
                                result,
                                trainingMapData
                            );
                    }
                }

                int evaluationCount =
                    trainingSpawnCells.Count *
                    trainingFireSpawnCells.Count;

                genome.fitness =
                    totalFitness /
                    evaluationCount;

                Debug.Log(
                    $"Genome {currentGenomeIndex} Fitness: {genome.fitness}"
                );
            }
        }

        private Population CreateNextGeneration()
        {
            Population newPopulation =
                new Population();

            Genome[] elites =
                GetEliteGenomes();

            foreach (Genome elite in elites)
            {
                newPopulation.genomes.Add(
                    elite
                );
            }

            while (
                newPopulation.genomes.Count <
                populationSize
            )
            {
                Genome parentA =
                    TournamentSelection.SelectParent(
                        population,
                        tournamentSize
                    );

                Genome parentB =
                    TournamentSelection.SelectParent(
                        population,
                        tournamentSize
                    );

                int counter = 0;

                while (
                    parentA == parentB &&
                    counter < 10
                )
                {
                    parentB =
                        TournamentSelection.SelectParent(
                            population,
                            tournamentSize
                        );

                    counter++;
                }

                Genome child =
                    TwoPointCrossover.CreateChild(
                        parentA,
                        parentB
                    );

                if (
                    Random.value <
                    mutationRate
                )
                {
                    InversionMutation.Mutate(
                        child
                    );
                }

                newPopulation.genomes.Add(
                    child
                );
            }

            return newPopulation;
        }
        //statistika
        private void PrintGenerationStatistics()
        {
            Debug.Log(
    $"Generation {currentGeneration}"
);
            float bestFitness =
                float.MinValue;

            float worstFitness =
                float.MaxValue;

            float totalFitness = 0f;

            foreach (Genome genome in population.genomes)
            {
                if (genome.fitness > bestFitness)
                {
                    bestFitness = genome.fitness;
                }

                if (genome.fitness < worstFitness)
                {
                    worstFitness = genome.fitness;
                }

                totalFitness += genome.fitness;
            }

            float averageFitness =
                totalFitness /
                population.genomes.Count;

            Debug.Log(
                $"Best Fitness: {bestFitness}"
            );

            Debug.Log(
                $"Average Fitness: {averageFitness}"
            );

            Debug.Log(
                $"Worst Fitness: {worstFitness}"
            );
            UpdateBestGenome();
        }
    }
}
