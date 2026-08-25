using UnityEngine;

namespace Assets.Scripts
{
    public class GAAgentController : MonoBehaviour
    {
        public AgentMovement agentMovement;

        private Genome currentGenome;

        private int currentGeneIndex;
        private void Start()
        {
        }
        public void SetGenome(Genome genome)
        {
            currentGenome = genome;

            currentGeneIndex = 0;
        }

        private void Update()
        {
            if (currentGenome == null)
                return;

            if (agentMovement.IsMoving())
                return;

            if (currentGeneIndex >= currentGenome.genes.Length)
                return;

            agentMovement.TryMove(
                currentGenome.genes[currentGeneIndex]
            );

            currentGeneIndex++;
        }
        public bool IsFinished()
        {
            if (currentGenome == null)
                return true;

            return currentGeneIndex >=
                   currentGenome.genes.Length;
        }
        public int CurrentGeneIndex()
        {
            return currentGeneIndex;
        }
    }
}