using ThunderbirdsBoardGameEngine.Rules.Domain.Rescue.Calculation;
using Xunit;

namespace ThunderbirdsBoardGameEngine.Rules.Domain.UnitTests.Rescue
{
    public class ProbabilityCalculatorTests
    {
        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 35.0 / 36)]
        [InlineData(2, 33.0 / 36)]
        [InlineData(3, 30.0 / 36)]
        [InlineData(4, 26.0 / 36)]
        [InlineData(5, 21.0 / 36)]
        [InlineData(6, 15.0 / 36)]
        [InlineData(7, 10.0 / 36)]
        [InlineData(8, 6.0 / 36)]
        [InlineData(9, 3.0 / 36)]
        [InlineData(10, 1.0 / 36)]
        public void CalculateProbability_WhenCalled_ReturnsExpectedResult(int input, double expected)
        {
            // Arrange
            var probabilityCalculator = new ProbabilityCalculator();

            // Act
            var result = probabilityCalculator.CalculateProbability(input);

            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(11)]
        [InlineData(int.MaxValue)]
        public void CalculateProbability_WhenInputGreaterThan10_ReturnsZero(int input)
        {
            // Arrange
            var probabilityCalculator = new ProbabilityCalculator();

            // Act
            var result = probabilityCalculator.CalculateProbability(input);

            // Assert
            Assert.Equal(0, result);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void CalculateProbability_WhenInputNegative_ThrowsArgumentOutOfRangeException(int input)
        {
            // Arrange
            var probabilityCalculator = new ProbabilityCalculator();

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => probabilityCalculator.CalculateProbability(input));
        }
    }
}
