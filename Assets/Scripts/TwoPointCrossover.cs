using UnityEngine;

namespace Assets.Scripts
{
    public static class TwoPointCrossover
    {
        public static Genome CreateChild(Genome parentA, Genome parentB)
        {
            int chromosomeLength = parentA.genes.Length;

            Genome child = new Genome(chromosomeLength);

            int crossoverPoint1 = Random.Range(0, chromosomeLength);

            int crossoverPoint2 = Random.Range(0, chromosomeLength);

            if (crossoverPoint1 > crossoverPoint2)
            {
                int temp = crossoverPoint1;

                crossoverPoint1 = crossoverPoint2;

                crossoverPoint2 = temp;
            }

            for (int i = 0; i < chromosomeLength; i++)
            {
                if (
                    i >= crossoverPoint1 && i <= crossoverPoint2
                )
                {
                    child.genes[i] = parentB.genes[i];
                }
                else
                {
                    child.genes[i] = parentA.genes[i];
                }
            }
            return child;
        }
    }
}