using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services
{
    public interface IProductHandler
    {
        string ProductType { get; }

        void Process(Product product, DateTime now);
    }
}
