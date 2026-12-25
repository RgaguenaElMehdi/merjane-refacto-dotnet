using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Controllers
{
    [Collection("Sequential")]
    public class ExpirableProductIntegrationTests : OrdersIntegrationTestBase
    {
        public ExpirableProductIntegrationTests(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task ProcessOrder_WhenNotExpiredAndInStock_DecrementsStock()
        {
            Product product = TestProducts.Expirable(available: 30, DateTime.Now.AddDays(26));

            await ProcessOrderContainingAsync(product);

            Assert.Equal(29, await GetStockAsync(product));
            NotificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ProcessOrder_WhenExpired_NotifiesExpirationAndClearsStock()
        {
            DateTime expiryDate = DateTime.Now.AddDays(-2);
            Product product = TestProducts.Expirable(available: 6, expiryDate);

            await ProcessOrderContainingAsync(product);

            Assert.Equal(0, await GetStockAsync(product));
            NotificationServiceMock.Verify(service => service.SendExpirationNotification("Milk", expiryDate), Times.Once());
            NotificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ProcessOrder_WhenNotExpiredButOutOfStock_NotifiesExpiration()
        {
            DateTime expiryDate = DateTime.Now.AddDays(26);
            Product product = TestProducts.Expirable(available: 0, expiryDate);

            await ProcessOrderContainingAsync(product);

            Assert.Equal(0, await GetStockAsync(product));
            NotificationServiceMock.Verify(service => service.SendExpirationNotification("Milk", expiryDate), Times.Once());
            NotificationServiceMock.VerifyNoOtherCalls();
        }
    }
}
