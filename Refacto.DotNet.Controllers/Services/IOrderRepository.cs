using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services
{
    public interface IOrderRepository
    {
        Order? FindWithItems(long orderId);

        void SaveChanges();
    }
}
