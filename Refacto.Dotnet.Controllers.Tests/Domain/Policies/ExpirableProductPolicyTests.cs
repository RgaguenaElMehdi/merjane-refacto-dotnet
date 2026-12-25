using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.DotNet.Controllers.Domain.Policies;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Domain.Policies
{
    public class ExpirableProductPolicyTests
    {
        private static readonly DateTime Now = new(2024, 6, 15, 10, 30, 0);
        private static readonly DateTime Today = Now.Date;

        private readonly ExpirableProductPolicy _policy = new();

        [Fact]
        public void Apply_WhenNotExpiredAndInStock_SellsProduct()
        {
            Product product = TestProducts.Expirable(available: 5, Today.AddDays(1));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Sold, outcome);
            Assert.Equal(4, product.Available);
        }

        [Fact]
        public void Apply_WhenExpiredEarlierToday_StillSellsProduct()
        {
            Product product = TestProducts.Expirable(available: 5, Now.AddHours(-2));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Sold, outcome);
            Assert.Equal(4, product.Available);
        }

        [Fact]
        public void Apply_WhenExpiredTodayAtMidnight_ReturnsExpiredAndClearsStock()
        {
            Product product = TestProducts.Expirable(available: 5, Today);

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Expired, outcome);
            Assert.Equal(0, product.Available);
        }

        [Fact]
        public void Apply_WhenExpiredYesterday_ReturnsExpiredAndClearsStock()
        {
            Product product = TestProducts.Expirable(available: 5, Today.AddDays(-1));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Expired, outcome);
            Assert.Equal(0, product.Available);
        }

        [Fact]
        public void Apply_WhenNotExpiredButOutOfStock_ReturnsExpired()
        {
            Product product = TestProducts.Expirable(available: 0, Today.AddDays(1));

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Expired, outcome);
            Assert.Equal(0, product.Available);
        }
    }
}
