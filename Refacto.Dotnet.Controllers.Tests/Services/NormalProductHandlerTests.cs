using Moq;
using Refacto.DotNet.Controllers.Entities;
using Refacto.DotNet.Controllers.Services;
using Refacto.DotNet.Controllers.Services.Impl;
using Refacto.Dotnet.Controllers.Tests.TestData;

namespace Refacto.Dotnet.Controllers.Tests.Services
{
    public class NormalProductHandlerTests
    {
        private static readonly DateTime Now = new(2024, 6, 15, 10, 30, 0);

        private readonly Mock<INotificationService> _notificationServiceMock = new();
        private readonly NormalProductHandler _handler;

        public NormalProductHandlerTests()
        {
            _handler = new NormalProductHandler(_notificationServiceMock.Object);
        }

        [Fact]
        public void Process_WhenInStock_DecrementsStock()
        {
            Product product = TestProducts.Normal(available: 1, leadTime: 15);

            _handler.Process(product, Now);

            Assert.Equal(0, product.Available);
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void Process_WhenOutOfStock_NotifiesDelay()
        {
            Product product = TestProducts.Normal(available: 0, leadTime: 15);

            _handler.Process(product, Now);

            Assert.Equal(0, product.Available);
            Assert.Equal(15, product.LeadTime);
            _notificationServiceMock.Verify(service => service.SendDelayNotification(15, "USB Cable"), Times.Once());
            _notificationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void Process_WhenOutOfStockWithoutLeadTime_DoesNotNotify()
        {
            Product product = TestProducts.Normal(available: 0, leadTime: 0);

            _handler.Process(product, Now);

            Assert.Equal(0, product.Available);
            _notificationServiceMock.VerifyNoOtherCalls();
        }
    }
}
