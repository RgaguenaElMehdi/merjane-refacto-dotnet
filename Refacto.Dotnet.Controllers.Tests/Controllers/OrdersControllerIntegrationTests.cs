using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Controllers
{
    [Collection("Sequential")]
    public class OrdersControllerIntegrationTests : OrdersIntegrationTestBase
    {
        public OrdersControllerIntegrationTests(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task ProcessOrder_WhenOrderExists_ReturnsOrderId()
        {
            long orderId = await SaveOrderAsync(TestProducts.Normal(available: 30, leadTime: 15));

            HttpResponseMessage response = await PostProcessOrderAsync(orderId);

            _ = response.EnsureSuccessStatusCode();
            Assert.Equal($"{{\"id\":{orderId}}}", await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task ProcessOrder_WhenOrderDoesNotExist_ReturnsNotFound()
        {
            HttpResponseMessage response = await PostProcessOrderAsync(orderId: 999);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task ProcessOrder_WhenOrderHasSeveralProducts_ProcessesEachProduct()
        {
            Product normal = TestProducts.Normal(available: 30, leadTime: 15);
            Product seasonal = TestProducts.Seasonal(available: 20, leadTime: 15, DateTime.Now.AddDays(-2), DateTime.Now.AddDays(58));
            Product expirable = TestProducts.Expirable(available: 10, DateTime.Now.AddDays(26));

            await ProcessOrderContainingAsync(normal, seasonal, expirable);

            Assert.Equal(29, await GetStockAsync(normal));
            Assert.Equal(19, await GetStockAsync(seasonal));
            Assert.Equal(9, await GetStockAsync(expirable));
        }

        [Fact]
        public async Task ProcessOrder_WhenProductTypeIsUnknown_IgnoresProduct()
        {
            Product product = TestProducts.OfUnknownType(available: 5);

            await ProcessOrderContainingAsync(product);

            Assert.Equal(5, await GetStockAsync(product));
            NotificationServiceMock.VerifyNoOtherCalls();
        }
    }
}
