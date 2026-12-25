using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Controllers
{
    [Collection("Sequential")]
    public class SeasonalProductIntegrationTests : OrdersIntegrationTestBase
    {
        public SeasonalProductIntegrationTests(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task ProcessOrder_WhenInSeasonAndInStock_DecrementsStock()
        {
            Product product = TestProducts.Seasonal(available: 30, leadTime: 15, DateTime.Now.AddDays(-2), DateTime.Now.AddDays(58));

            await ProcessOrderContainingAsync(product);

            Assert.Equal(29, await GetStockAsync(product));
            NotificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ProcessOrder_WhenRestockedBeforeSeasonEnd_NotifiesDelay()
        {
            Product product = TestProducts.Seasonal(available: 0, leadTime: 15, DateTime.Now.AddDays(-2), DateTime.Now.AddDays(58));

            await ProcessOrderContainingAsync(product);

            Assert.Equal(0, await GetStockAsync(product));
            NotificationServiceMock.Verify(service => service.SendDelayNotification(15, "Watermelon"), Times.Once());
            NotificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ProcessOrder_WhenRestockedAfterSeasonEnd_NotifiesOutOfStock()
        {
            Product product = TestProducts.Seasonal(available: 0, leadTime: 90, DateTime.Now.AddDays(-2), DateTime.Now.AddDays(58));

            await ProcessOrderContainingAsync(product);

            Assert.Equal(0, await GetStockAsync(product));
            NotificationServiceMock.Verify(service => service.SendOutOfStockNotification("Watermelon"), Times.Once());
            NotificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ProcessOrder_WhenSeasonNotStarted_NotifiesOutOfStockAndKeepsStock()
        {
            Product product = TestProducts.Seasonal(available: 30, leadTime: 15, DateTime.Now.AddDays(180), DateTime.Now.AddDays(240));

            await ProcessOrderContainingAsync(product);

            Assert.Equal(30, await GetStockAsync(product));
            NotificationServiceMock.Verify(service => service.SendOutOfStockNotification("Watermelon"), Times.Once());
            NotificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ProcessOrder_WhenSeasonOver_NotifiesOutOfStockAndClearsStock()
        {
            Product product = TestProducts.Seasonal(available: 30, leadTime: 15, DateTime.Now.AddDays(-60), DateTime.Now.AddDays(-2));

            await ProcessOrderContainingAsync(product);

            Assert.Equal(0, await GetStockAsync(product));
            NotificationServiceMock.Verify(service => service.SendOutOfStockNotification("Watermelon"), Times.Once());
            NotificationServiceMock.VerifyNoOtherCalls();
        }
    }
}
