namespace Refacto.DotNet.Controllers.Services
{
    public interface IOrderService
    {
        bool TryProcessOrder(long orderId);
    }
}
