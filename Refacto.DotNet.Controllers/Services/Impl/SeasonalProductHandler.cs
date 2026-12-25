using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services.Impl
{
    public class SeasonalProductHandler : IProductHandler
    {
        private readonly INotificationService _notificationService;

        public SeasonalProductHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public string ProductType => ProductTypes.Seasonal;

        public void Process(Product product, DateTime now)
        {
            if (product.Available > 0 && IsInSeason(product, now))
            {
                product.Available--;
            }
            else if (IsRestockedAfterSeasonEnd(product, now))
            {
                _notificationService.SendOutOfStockNotification(product.Name!);
                product.Available = 0;
            }
            else if (IsBeforeSeason(product, now))
            {
                _notificationService.SendOutOfStockNotification(product.Name!);
            }
            else
            {
                _notificationService.SendDelayNotification(product.LeadTime, product.Name!);
            }
        }

        private static bool IsInSeason(Product product, DateTime now)
        {
            return now.Date > product.SeasonStartDate && now.Date < product.SeasonEndDate;
        }

        private static bool IsRestockedAfterSeasonEnd(Product product, DateTime now)
        {
            return now.AddDays(product.LeadTime) > product.SeasonEndDate;
        }

        private static bool IsBeforeSeason(Product product, DateTime now)
        {
            return product.SeasonStartDate > now;
        }
    }
}
