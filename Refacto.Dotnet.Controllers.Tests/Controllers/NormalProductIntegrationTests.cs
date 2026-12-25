using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Controllers
{
    [Collection("Sequential")]
    public class NormalProductIntegrationTests : OrdersIntegrationTestBase
    {
        public NormalProductIntegrationTests(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task ProcessOrder_WhenInStock_DecrementsStock()
        {
            Product product = TestProducts.Normal(available: 30, leadTime: 15);

            await ProcessOrderContainingAsync(product);

            Assert.Equal(29, await GetStockAsync(product));
            NotificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ProcessOrder_WhenOutOfStock_NotifiesDelay()
        {
            Product product = TestProducts.Normal(available: 0, leadTime: 10);

            await ProcessOrderContainingAsync(product);

            Assert.Equal(0, await GetStockAsync(product));
            NotificationServiceMock.Verify(service => service.SendDelayNotification(10, "USB Cable"), Times.Once());
            NotificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ProcessOrder_WhenOutOfStockWithoutLeadTime_DoesNotNotify()
        {
            Product product = TestProducts.Normal(available: 0, leadTime: 0);

            await ProcessOrderContainingAsync(product);

            Assert.Equal(0, await GetStockAsync(product));
            NotificationServiceMock.VerifyNoOtherCalls();
        }
    }
}
