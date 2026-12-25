using Refacto.DotNet.Controllers.Domain.Entities;

namespace Refacto.DotNet.Controllers.Domain.Policies
{
    public class ExpirableProductPolicy : IProductPolicy
    {
        public string ProductType => ProductTypes.Expirable;

        public ProductOutcome Apply(Product product, DateTime now)
        {
            if (product.Available > 0 && product.ExpiryDate > now.Date)
            {
                product.Available--;
                return ProductOutcome.Sold;
            }

            product.Available = 0;
            return ProductOutcome.Expired;
        }
    }
}
