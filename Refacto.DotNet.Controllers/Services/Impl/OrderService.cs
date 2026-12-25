using Refacto.DotNet.Controllers.Entities;

namespace Refacto.DotNet.Controllers.Services.Impl
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ProductService _productService;

        public OrderService(IOrderRepository orderRepository, ProductService productService)
        {
            _orderRepository = orderRepository;
            _productService = productService;
        }

        public bool TryProcessOrder(long orderId)
        {
            Order? order = _orderRepository.FindWithItems(orderId);
            if (order is null)
            {
                return false;
            }

            foreach (Product product in order.Items)
            {
                ProcessProduct(product);
            }

            return true;
        }

        private void ProcessProduct(Product product)
        {
            if (product.Type == "NORMAL")
            {
                if (product.Available > 0)
                {
                    product.Available -= 1;
                    _orderRepository.SaveChanges();
                }
                else if (product.LeadTime > 0)
                {
                    _productService.NotifyDelay(product.LeadTime, product);
                }
            }
            else if (product.Type == "SEASONAL")
            {
                if (DateTime.Now.Date > product.SeasonStartDate && DateTime.Now.Date < product.SeasonEndDate && product.Available > 0)
                {
                    product.Available -= 1;
                    _orderRepository.SaveChanges();
                }
                else
                {
                    _productService.HandleSeasonalProduct(product);
                }
            }
            else if (product.Type == "EXPIRABLE")
            {
                if (product.Available > 0 && product.ExpiryDate > DateTime.Now.Date)
                {
                    product.Available -= 1;
                    _orderRepository.SaveChanges();
                }
                else
                {
                    _productService.HandleExpiredProduct(product);
                }
            }
        }
    }
}
