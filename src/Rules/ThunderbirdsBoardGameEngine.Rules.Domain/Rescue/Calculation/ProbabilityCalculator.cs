namespace ThunderbirdsBoardGameEngine.Rules.Domain.Rescue.Calculation
{
    public class ProbabilityCalculator
    {
        public double CalculateProbability(int targetRoll)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(targetRoll, nameof(targetRoll));

            const int numberOfFaces = 6;

            var successfulOutcomes = 0;

            for (int face1 = 0; face1 < numberOfFaces; face1++)
            {
                for (int face2 = 0; face2 < numberOfFaces; face2++)
                {
                    if (face1 + face2 >= targetRoll)
                    {
                        successfulOutcomes++;
                    }
                }
            }

            return (double)successfulOutcomes / (numberOfFaces * numberOfFaces);
        }
    }
}
