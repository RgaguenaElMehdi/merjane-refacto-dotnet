using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services.Impl
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IEnumerable<IProductHandler> _productHandlers;

        public OrderService(IOrderRepository orderRepository, IEnumerable<IProductHandler> productHandlers)
        {
            _orderRepository = orderRepository;
            _productHandlers = productHandlers;
        }

        public bool TryProcessOrder(long orderId)
        {
            Order? order = _orderRepository.FindWithItems(orderId);
            if (order is null)
            {
                return false;
            }

            DateTime now = DateTime.Now;
            foreach (Product product in order.Items)
            {
                IProductHandler? handler = _productHandlers.SingleOrDefault(h => h.ProductType == product.Type);
                handler?.Process(product, now);
            }

            _orderRepository.SaveChanges();
            return true;
        }
    }
}
