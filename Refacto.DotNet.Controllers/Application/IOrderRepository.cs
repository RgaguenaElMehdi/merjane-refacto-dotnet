using Refacto.DotNet.Controllers.Domain.Entities;

namespace Refacto.DotNet.Controllers.Application
{
    public interface IOrderRepository
    {
        Order? FindWithItems(long orderId);

        void SaveChanges();
    }
}
