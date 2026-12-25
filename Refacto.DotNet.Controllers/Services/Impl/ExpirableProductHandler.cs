using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services.Impl
{
    public class ExpirableProductHandler : IProductHandler
    {
        private readonly INotificationService _notificationService;

        public ExpirableProductHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public string ProductType => ProductTypes.Expirable;

        public void Process(Product product, DateTime now)
        {
            if (product.Available > 0 && product.ExpiryDate > now.Date)
            {
                product.Available--;
            }
            else
            {
                _notificationService.SendExpirationNotification(product.Name!, product.ExpiryDate!.Value);
                product.Available = 0;
            }
        }
    }
}
