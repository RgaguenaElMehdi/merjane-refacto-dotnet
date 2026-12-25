using Microsoft.AspNetCore.Mvc;
using Refacto.DotNet.Controllers.Presentation.Dtos;
using Refacto.DotNet.Controllers.Application;

namespace Refacto.DotNet.Controllers.Presentation.Controllers
{
    [ApiController]
    [Route("orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("{orderId}/processOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProcessOrderResponse> ProcessOrder(long orderId)
        {
            if (!_orderService.TryProcessOrder(orderId))
            {
                return NotFound();
            }

            return new ProcessOrderResponse(orderId);
        }
    }
}
