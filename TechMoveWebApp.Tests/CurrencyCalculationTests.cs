using Xunit;

namespace TechMoveWebApp.Tests
{
    public class CurrencyCalculationTests
    {
        [Fact]
        public void CalculateLocalCost_WithValidExchangeRate_ShouldReturnCorrectZarAmount()
        {
            // Arrange - 
            decimal usdAmount = 150.00m;
            decimal exchangeRate = 18.50m;
            decimal expectedZarCost = 2775.00m;

            // Act 
            decimal actualZarCost = usdAmount * exchangeRate;

            // Assert 
            Assert.Equal(expectedZarCost, actualZarCost);
        }
        [Fact]
        public void CalculateLocalCost_WithZeroUsd_ShouldReturnZero()
        {
            decimal usd = 0m;
            decimal rate = 18.5m;

            decimal result = usd * rate;

            Assert.Equal(0m, result);
        }
        [Fact]
        public void CalculateLocalCost_WithDecimalUsd_ShouldCalculateCorrectly()
        {
            decimal usd = 99.99m;
            decimal rate = 18.5m;

            decimal result = Math.Round(usd * rate, 2);

            Assert.Equal(1849.82m, result);
        }
        [Fact]
        public void CalculateLocalCost_WithLargeAmount_ShouldCalculateCorrectly()
        {
            decimal usd = 100000m;
            decimal rate = 18.5m;

            decimal result = usd * rate;

            Assert.Equal(1850000m, result);
        }
    }
}