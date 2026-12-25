using Refacto.DotNet.Controllers.Domain.Entities;

namespace Refacto.DotNet.Controllers.Domain.Policies
{
    public interface IProductPolicy
    {
        string ProductType { get; }

        ProductOutcome Apply(Product product, DateTime now);
    }
}
