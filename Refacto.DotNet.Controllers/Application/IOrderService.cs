namespace Refacto.DotNet.Controllers.Application
{
    public interface IOrderService
    {
        bool TryProcessOrder(long orderId);
    }
}
