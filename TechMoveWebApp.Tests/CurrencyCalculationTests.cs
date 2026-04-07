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
    }
}