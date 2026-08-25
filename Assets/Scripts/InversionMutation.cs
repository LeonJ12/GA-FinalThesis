using UnityEngine;

namespace Assets.Scripts
{
    public static class InversionMutation
    {
        public static void Mutate(Genome genome)
        {
            int indexA = Random.Range(0, genome.genes.Length);

            int indexB = Random.Range(0, genome.genes.Length);

            if (indexA > indexB)
            {
                int temp = indexA;

                indexA = indexB;

                indexB = temp;
            }

            while (indexA < indexB)
            {
                MoveDirection temp = genome.genes[indexA];

                genome.genes[indexA] = genome.genes[indexB];

                genome.genes[indexB] = temp;

                indexA++;
                indexB--;
            }
        }
    }
}