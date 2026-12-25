using Refacto.DotNet.Controllers.Domain.Entities;

namespace Refacto.DotNet.Controllers.Domain.Policies
{
    public class NormalProductPolicy : IProductPolicy
    {
        public string ProductType => ProductTypes.Normal;

        public ProductOutcome Apply(Product product, DateTime now)
        {
            if (product.IsInStock)
            {
                product.SellOne();
                return ProductOutcome.Sold;
            }

            return product.LeadTime > 0 ? ProductOutcome.Delayed : ProductOutcome.None;
        }
    }
}
