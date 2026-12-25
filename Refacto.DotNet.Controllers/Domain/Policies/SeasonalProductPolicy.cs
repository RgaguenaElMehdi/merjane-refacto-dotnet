using Refacto.DotNet.Controllers.Domain.Entities;

namespace Refacto.DotNet.Controllers.Domain.Policies
{
    public class SeasonalProductPolicy : IProductPolicy
    {
        public string ProductType => ProductTypes.Seasonal;

        public ProductOutcome Apply(Product product, DateTime now)
        {
            if (product.Available > 0 && IsInSeason(product, now))
            {
                product.Available--;
                return ProductOutcome.Sold;
            }

            if (IsRestockedAfterSeasonEnd(product, now))
            {
                product.Available = 0;
                return ProductOutcome.OutOfStock;
            }

            return IsBeforeSeason(product, now) ? ProductOutcome.OutOfStock : ProductOutcome.Delayed;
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
