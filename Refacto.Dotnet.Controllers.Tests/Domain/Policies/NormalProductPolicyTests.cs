using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.DotNet.Controllers.Domain.Policies;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Domain.Policies
{
    public class NormalProductPolicyTests
    {
        private static readonly DateTime Now = new(2024, 6, 15, 10, 30, 0);

        private readonly NormalProductPolicy _policy = new();

        [Fact]
        public void Apply_WhenInStock_SellsProduct()
        {
            Product product = TestProducts.Normal(available: 1, leadTime: 15);

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Sold, outcome);
            Assert.Equal(0, product.Available);
        }

        [Fact]
        public void Apply_WhenOutOfStock_ReturnsDelayed()
        {
            Product product = TestProducts.Normal(available: 0, leadTime: 15);

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.Delayed, outcome);
            Assert.Equal(0, product.Available);
        }

        [Fact]
        public void Apply_WhenOutOfStockWithoutLeadTime_ReturnsNone()
        {
            Product product = TestProducts.Normal(available: 0, leadTime: 0);

            ProductOutcome outcome = _policy.Apply(product, Now);

            Assert.Equal(ProductOutcome.None, outcome);
            Assert.Equal(0, product.Available);
        }
    }
}
