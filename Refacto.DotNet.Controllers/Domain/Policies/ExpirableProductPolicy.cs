using Refacto.DotNet.Controllers.Domain.Entities;

namespace Refacto.DotNet.Controllers.Domain.Policies
{
    public class ExpirableProductPolicy : IProductPolicy
    {
        public string ProductType => ProductTypes.Expirable;

        public ProductOutcome Apply(Product product, DateTime now)
        {
            if (product.IsInStock && IsStillValid(product, now))
            {
                product.SellOne();
                return ProductOutcome.Sold;
            }

            product.ClearStock();
            return ProductOutcome.Expired;
        }

        private static bool IsStillValid(Product product, DateTime now)
        {
            return product.ExpiryDate > now.Date;
        }
    }
}
