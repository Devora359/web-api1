using DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        IOrderService orderService;
        ILogger<OrdersController> logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            this.orderService = orderService;
            this.logger = logger;
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOGet>> Get(int id)
        {
            OrderDTOGet? order = await orderService.GetOrderById(id, User.GetUserId());
            if (order == null)
                return NotFound();
            return Ok(order);
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<OrderDTOGet>> Post([FromBody] OrderDTOPost newOrder)
        {
            OrderDTOGet? order = await orderService.AddOrder(User.GetUserId(), newOrder);
            if (order == null)
                return BadRequest("One of the products does not exist");
            logger.LogInformation("User {UserId} placed order {OrderId}", User.GetUserId(), order.OrderId);
            return CreatedAtAction(nameof(Get), new { id = order.OrderId }, order);
        }
    }
}
