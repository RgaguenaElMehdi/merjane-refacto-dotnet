using Refacto.DotNet.Controllers.Domain.Entities;
using Refacto.DotNet.Controllers.Domain.Policies;
using Refacto.DotNet.Controllers.Services;

namespace Refacto.DotNet.Controllers.Application
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly INotificationService _notificationService;
        private readonly IEnumerable<IProductPolicy> _productPolicies;
        private readonly IClock _clock;

        public OrderService(
            IOrderRepository orderRepository,
            INotificationService notificationService,
            IEnumerable<IProductPolicy> productPolicies,
            IClock clock)
        {
            _orderRepository = orderRepository;
            _notificationService = notificationService;
            _productPolicies = productPolicies;
            _clock = clock;
        }

        public bool TryProcessOrder(long orderId)
        {
            Order? order = _orderRepository.FindWithItems(orderId);
            if (order is null)
            {
                return false;
            }

            DateTime now = _clock.Now;
            List<(Product Product, ProductOutcome Outcome)> results = new();
            foreach (Product product in order.Items)
            {
                results.Add((product, ApplyPolicy(product, now)));
            }

            _orderRepository.SaveChanges();

            foreach ((Product product, ProductOutcome outcome) in results)
            {
                NotifyCustomer(product, outcome);
            }

            return true;
        }

        private ProductOutcome ApplyPolicy(Product product, DateTime now)
        {
            IProductPolicy? policy = _productPolicies.SingleOrDefault(p => p.ProductType == product.Type);
            return policy?.Apply(product, now) ?? ProductOutcome.None;
        }

        private void NotifyCustomer(Product product, ProductOutcome outcome)
        {
            switch (outcome)
            {
                case ProductOutcome.Delayed:
                    _notificationService.SendDelayNotification(product.LeadTime, product.Name!);
                    break;
                case ProductOutcome.OutOfStock:
                    _notificationService.SendOutOfStockNotification(product.Name!);
                    break;
                case ProductOutcome.Expired:
                    _notificationService.SendExpirationNotification(product.Name!, product.ExpiryDate!.Value);
                    break;
            }
        }
    }
}
