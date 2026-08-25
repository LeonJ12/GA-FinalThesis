using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public static class TournamentSelection
    {
        public static Genome SelectParent(Population population, int tournamentSize)
        {
            Genome bestGenome = null;

            List<int> selectedIndexes = new List<int>();

            while (selectedIndexes.Count < tournamentSize)
            {
                int randomIndex = Random.Range(0, population.genomes.Count);

                if (selectedIndexes.Contains(randomIndex))
                {
                    continue;
                }

                selectedIndexes.Add(randomIndex);

                Genome candidate = population.genomes[randomIndex];

                if (bestGenome == null || candidate.fitness > bestGenome.fitness)
                {
                    bestGenome = candidate;
                }
            }
            return bestGenome;
        }
    }
}