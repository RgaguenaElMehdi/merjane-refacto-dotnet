using Moq;
using Refacto.DotNet.Controllers.Application;
using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.DotNet.Controllers.Domain.Policies;
using Refacto.DotNet.Controllers.Services;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Application
{
    public class OrderServiceTests
    {
        private const long OrderId = 1;
        private static readonly DateTime Now = new(2024, 6, 15, 10, 30, 0);

        private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
        private readonly Mock<INotificationService> _notificationServiceMock = new();
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            IProductPolicy[] policies = { new NormalProductPolicy(), new SeasonalProductPolicy(), new ExpirableProductPolicy() };
            IClock clock = Mock.Of<IClock>(c => c.Now == Now);
            _orderService = new OrderService(_orderRepositoryMock.Object, _notificationServiceMock.Object, policies, clock);
        }

        [Fact]
        public void TryProcessOrder_WhenOrderDoesNotExist_ReturnsFalseWithoutSaving()
        {
            bool processed = _orderService.TryProcessOrder(OrderId);

            Assert.False(processed);
            _orderRepositoryMock.Verify(repository => repository.SaveChanges(), Times.Never());
        }

        [Fact]
        public void TryProcessOrder_WhenProductsAreAvailable_SellsEachProductAndSavesOnce()
        {
            Product normal = TestProducts.Normal(available: 30, leadTime: 15);
            Product seasonal = TestProducts.Seasonal(available: 20, leadTime: 15, Now.AddDays(-2), Now.AddDays(58));
            Product expirable = TestProducts.Expirable(available: 10, Now.AddDays(1));
            GivenOrderWith(normal, seasonal, expirable);

            bool processed = _orderService.TryProcessOrder(OrderId);

            Assert.True(processed);
            Assert.Equal(29, normal.Available);
            Assert.Equal(19, seasonal.Available);
            Assert.Equal(9, expirable.Available);
            _orderRepositoryMock.Verify(repository => repository.SaveChanges(), Times.Once());
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void TryProcessOrder_WhenProductTypeIsUnknown_IgnoresProduct()
        {
            Product product = TestProducts.OfUnknownType(available: 5);
            GivenOrderWith(product);

            bool processed = _orderService.TryProcessOrder(OrderId);

            Assert.True(processed);
            Assert.Equal(5, product.Available);
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void TryProcessOrder_WhenOutOfStockWithoutLeadTime_DoesNotNotify()
        {
            GivenOrderWith(TestProducts.Normal(available: 0, leadTime: 0));

            _ = _orderService.TryProcessOrder(OrderId);

            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void TryProcessOrder_WhenProductIsDelayed_SendsDelayNotification()
        {
            GivenOrderWith(TestProducts.Normal(available: 0, leadTime: 15));

            _ = _orderService.TryProcessOrder(OrderId);

            _notificationServiceMock.Verify(service => service.SendDelayNotification(15, "USB Cable"), Times.Once());
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void TryProcessOrder_WhenSeasonIsOver_SendsOutOfStockNotification()
        {
            GivenOrderWith(TestProducts.Seasonal(available: 5, leadTime: 15, Now.AddDays(-60), Now.AddDays(-2)));

            _ = _orderService.TryProcessOrder(OrderId);

            _notificationServiceMock.Verify(service => service.SendOutOfStockNotification("Watermelon"), Times.Once());
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void TryProcessOrder_WhenProductIsExpired_SendsExpirationNotification()
        {
            DateTime expiryDate = Now.AddDays(-2);
            GivenOrderWith(TestProducts.Expirable(available: 6, expiryDate));

            _ = _orderService.TryProcessOrder(OrderId);

            _notificationServiceMock.Verify(service => service.SendExpirationNotification("Milk", expiryDate), Times.Once());
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void TryProcessOrder_WhenSavingFails_DoesNotNotify()
        {
            GivenOrderWith(TestProducts.Normal(available: 0, leadTime: 15));
            _ = _orderRepositoryMock.Setup(repository => repository.SaveChanges()).Throws<InvalidOperationException>();

            _ = Assert.Throws<InvalidOperationException>(() => _orderService.TryProcessOrder(OrderId));

            _notificationServiceMock.VerifyNoOtherCalls();
        }

        private void GivenOrderWith(params Product[] products)
        {
            Order order = new() { Id = OrderId, Items = products };
            _ = _orderRepositoryMock.Setup(repository => repository.FindWithItems(OrderId)).Returns(order);
        }
    }
}
