namespace Assets.Scripts
{
    [System.Serializable]
    public class Genome
    {
        public MoveDirection[] genes;

        public float fitness;

        public Genome(int chromosomeLength)
        {
            genes = new MoveDirection[chromosomeLength];
        }
        private void Randomize()
        {
            for (int i = 0; i < genes.Length; i++)
            {
                genes[i] = (MoveDirection)UnityEngine.Random.Range(0, 4);
            }
        }
        public static Genome CreateRandomGenome(int chromosomeLength)
        {
            Genome genome = new Genome(chromosomeLength);

            genome.Randomize();

            return genome;
        }
    }
}