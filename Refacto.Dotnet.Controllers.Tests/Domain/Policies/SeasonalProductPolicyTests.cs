using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.DotNet.Controllers.Domain.Policies;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Domain.Policies
{
    public class SeasonalProductPolicyTests
    {
        private static readonly DateTime Now = new(2024, 6, 15, 10, 30, 0);
        private static readonly DateTime Today = Now.Date;

        private readonly SeasonalProductPolicy _policy = new();

        [Fact]
        public void Apply_WhenInSeasonAndInStock_SellsProduct()
        {
            Product product = TestProducts.Seasonal(available: 5, leadTime: 10, Today.AddDays(-1), Today.AddDays(30));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Sold, outcome);
            Assert.Equal(4, product.Available);
        }

        [Fact]
        public void Apply_WhenSeasonEndsLaterToday_SellsProduct()
        {
            Product product = TestProducts.Seasonal(available: 5, leadTime: 10, Today.AddDays(-30), Now.AddHours(2));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Sold, outcome);
            Assert.Equal(4, product.Available);
        }

        [Fact]
        public void Apply_WhenSeasonStartsTodayAtMidnight_IsDelayedAndKeepsStock()
        {
            Product product = TestProducts.Seasonal(available: 5, leadTime: 10, Today, Today.AddDays(30));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Delayed, outcome);
            Assert.Equal(5, product.Available);
        }

        [Theory]
        [InlineData(0, ProductOutcome.Delayed)]
        [InlineData(10, ProductOutcome.Delayed)]
        [InlineData(11, ProductOutcome.OutOfStock)]
        public void Apply_WhenOutOfStock_IsDelayedOnlyIfRestockedBySeasonEnd(int leadTime, ProductOutcome expectedOutcome)
        {
            Product product = TestProducts.Seasonal(available: 0, leadTime, Today.AddDays(-1), Now.AddDays(10));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(expectedOutcome, outcome);
            Assert.Equal(0, product.Available);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(180)]
        public void Apply_WhenSeasonNotStarted_IsOutOfStockAndKeepsStock(int daysUntilSeason)
        {
            DateTime seasonStart = Today.AddDays(daysUntilSeason);
            Product product = TestProducts.Seasonal(available: 5, leadTime: 10, seasonStart, seasonStart.AddDays(60));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.OutOfStock, outcome);
            Assert.Equal(5, product.Available);
        }

        [Fact]
        public void Apply_WhenSeasonNotStartedAndEndsBeforeRestock_IsOutOfStockAndClearsStock()
        {
            Product product = TestProducts.Seasonal(available: 5, leadTime: 10, Today.AddDays(1), Today.AddDays(5));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.OutOfStock, outcome);
            Assert.Equal(0, product.Available);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(180)]
        public void Apply_WhenSeasonOver_IsOutOfStockAndClearsStock(int daysSinceSeasonEnd)
        {
            DateTime seasonEnd = Today.AddDays(-daysSinceSeasonEnd);
            Product product = TestProducts.Seasonal(available: 5, leadTime: 10, seasonEnd.AddDays(-60), seasonEnd);

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.OutOfStock, outcome);
            Assert.Equal(0, product.Available);
        }
    }
}
