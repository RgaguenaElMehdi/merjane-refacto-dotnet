using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.DotNet.Controllers.Domain.Policies;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Domain.Policies
{
    public class NormalProductPolicyTests
    {
        private static readonly DateTime Now = new(2024, 6, 15, 10, 30, 0);

        private readonly NormalProductPolicy _policy = new();

        [Theory]
        [InlineData(1, 0)]
        [InlineData(30, 29)]
        public void Apply_WhenInStock_SellsProduct(int available, int expectedStock)
        {
            Product product = TestProducts.Normal(available, leadTime: 15);

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Sold, outcome);
            Assert.Equal(expectedStock, product.Available);
        }

        [Theory]
        [InlineData(15, ProductOutcome.Delayed)]
        [InlineData(1, ProductOutcome.Delayed)]
        [InlineData(0, ProductOutcome.None)]
        public void Apply_WhenOutOfStock_IsDelayedOnlyWithLeadTime(int leadTime, ProductOutcome expectedOutcome)
        {
            Product product = TestProducts.Normal(available: 0, leadTime);

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(expectedOutcome, outcome);
            Assert.Equal(0, product.Available);
        }
    }
}
