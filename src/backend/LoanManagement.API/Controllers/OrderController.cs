using LoanManagement.Application.Dtos;
using LoanManagement.Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IServiceOrder _serviceOrder;

        public OrderController(IServiceOrder serviceOrder)
        {
            _serviceOrder = serviceOrder;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_serviceOrder.GetOrders());
        }

        [HttpGet("{id}")]
        public IActionResult GetByEquipment(long id)
        {
            return Ok(_serviceOrder.GetOrdersByEquipment(id));
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] CreateOrderRequest order)
        {
            var createdOrder = _serviceOrder.CreateOrder(order);

            if (createdOrder == null) return NotFound();

            return Ok(order);
        }
    }
}
