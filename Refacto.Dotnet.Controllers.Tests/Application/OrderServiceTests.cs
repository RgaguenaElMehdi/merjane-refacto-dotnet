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

        private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
        private readonly Mock<INotificationService> _notificationServiceMock = new();
        private readonly Mock<IProductPolicy> _normalPolicyMock = new();
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            _ = _normalPolicyMock.Setup(policy => policy.ProductType).Returns(ProductTypes.Normal);
            _orderService = new OrderService(
                _orderRepositoryMock.Object,
                _notificationServiceMock.Object,
                new[] { _normalPolicyMock.Object });
        }

        [Fact]
        public void TryProcessOrder_WhenOrderDoesNotExist_ReturnsFalseWithoutSaving()
        {
            bool processed = _orderService.TryProcessOrder(OrderId);

            Assert.False(processed);
            _orderRepositoryMock.Verify(repository => repository.SaveChanges(), Times.Never());
        }

        [Fact]
        public void TryProcessOrder_WhenOrderHasSeveralProducts_SavesOnce()
        {
            GivenOrderWith(TestProducts.Normal(available: 1, leadTime: 15), TestProducts.Normal(available: 2, leadTime: 15));

            bool processed = _orderService.TryProcessOrder(OrderId);

            Assert.True(processed);
            _orderRepositoryMock.Verify(repository => repository.SaveChanges(), Times.Once());
        }

        [Fact]
        public void TryProcessOrder_WhenProductTypeIsUnknown_IgnoresProduct()
        {
            GivenOrderWith(TestProducts.OfUnknownType(available: 5));

            bool processed = _orderService.TryProcessOrder(OrderId);

            Assert.True(processed);
            _normalPolicyMock.Verify(policy => policy.Apply(It.IsAny<Product>(), It.IsAny<DateTime>()), Times.Never());
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(ProductOutcome.None)]
        [InlineData(ProductOutcome.Sold)]
        public void TryProcessOrder_WhenNothingToAnnounce_DoesNotNotify(ProductOutcome outcome)
        {
            GivenOrderWith(TestProducts.Normal(available: 1, leadTime: 15));
            GivenPolicyReturns(outcome);

            _ = _orderService.TryProcessOrder(OrderId);

            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void TryProcessOrder_WhenProductIsDelayed_SendsDelayNotification()
        {
            GivenOrderWith(TestProducts.Normal(available: 0, leadTime: 15));
            GivenPolicyReturns(ProductOutcome.Delayed);

            _ = _orderService.TryProcessOrder(OrderId);

            _notificationServiceMock.Verify(service => service.SendDelayNotification(15, "USB Cable"), Times.Once());
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void TryProcessOrder_WhenProductIsOutOfStock_SendsOutOfStockNotification()
        {
            GivenOrderWith(TestProducts.Normal(available: 0, leadTime: 15));
            GivenPolicyReturns(ProductOutcome.OutOfStock);

            _ = _orderService.TryProcessOrder(OrderId);

            _notificationServiceMock.Verify(service => service.SendOutOfStockNotification("USB Cable"), Times.Once());
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void TryProcessOrder_WhenProductIsExpired_SendsExpirationNotification()
        {
            DateTime expiryDate = new(2024, 6, 15);
            Product product = TestProducts.Normal(available: 0, leadTime: 15);
            product.ExpiryDate = expiryDate;
            GivenOrderWith(product);
            GivenPolicyReturns(ProductOutcome.Expired);

            _ = _orderService.TryProcessOrder(OrderId);

            _notificationServiceMock.Verify(service => service.SendExpirationNotification("USB Cable", expiryDate), Times.Once());
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        private void GivenOrderWith(params Product[] products)
        {
            Order order = new() { Id = OrderId, Items = products };
            _ = _orderRepositoryMock.Setup(repository => repository.FindWithItems(OrderId)).Returns(order);
        }

        private void GivenPolicyReturns(ProductOutcome outcome)
        {
            _ = _normalPolicyMock.Setup(policy => policy.Apply(It.IsAny<Product>(), It.IsAny<DateTime>())).Returns(outcome);
        }
    }
}
