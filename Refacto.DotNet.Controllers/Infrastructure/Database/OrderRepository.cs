using Microsoft.EntityFrameworkCore;
using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.DotNet.Controllers.Application;

namespace Refacto.DotNet.Controllers.Infrastructure.Database
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public Order? FindWithItems(long orderId)
        {
            return _context.Orders
                .Include(order => order.Items)
                .SingleOrDefault(order => order.Id == orderId);
        }

        public void SaveChanges()
        {
            _ = _context.SaveChanges();
        }
    }
}
