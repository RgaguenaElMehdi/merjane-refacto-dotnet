using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Domain.Entities
{
    public class ProductTests
    {
        [Fact]
        public void SellOne_WhenLastUnitIsInStock_EmptiesStock()
        {
            Product product = TestProducts.Normal(available: 1, leadTime: 15);

            product.SellOne();

            Assert.Equal(0, product.Available);
            Assert.False(product.IsInStock);
        }

        [Fact]
        public void SellOne_WhenOutOfStock_ThrowsAndKeepsStock()
        {
            Product product = TestProducts.Normal(available: 0, leadTime: 15);

            _ = Assert.Throws<InvalidOperationException>(product.SellOne);

            Assert.Equal(0, product.Available);
        }
    }
}
