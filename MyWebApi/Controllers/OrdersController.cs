using Microsoft.AspNetCore.Mvc;
using Repositories.Models;
using Services;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        IOrderService orderService;

        public OrdersController(IOrderService orderService)
        {
            this.orderService = orderService;
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> Get(int id)
        {
            return Ok(orderService.GetOrderById(id));
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] Order order)
        {
            order = await orderService.AddOrder(order);
            return CreatedAtAction(nameof(Get), new { id = order.OrderId }, order);
        }


    }
}