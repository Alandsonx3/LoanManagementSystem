using LoanManagement.Application.Dtos;
using LoanManagement.Application.Interface;
using LoanManagement.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IServiceOrder _serviceOrder;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IServiceOrder serviceOrder, ILogger<OrderController> logger)
        {
            _serviceOrder = serviceOrder;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            _logger.LogInformation("Fetching all orders");
            return Ok(_serviceOrder.GetOrders());
        }

        [HttpGet("{id}")]
        public IActionResult GetByEquipment(long id)
        {
            _logger.LogInformation($"Fetching all orders by equipment Id: {id}");
            var result = _serviceOrder.GetOrdersByEquipment(id);

            if (result == null)
            {
                _logger.LogInformation($"Not found orders by equipment Id: {id}");
                return NotFound();
            }

            _logger.LogInformation($"Get all orders by equipment id {id} - total orders: {result.Count}");

            return Ok();
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] CreateOrderRequest order)
        {
            var createdOrder = _serviceOrder.CreateOrder(order);
            _logger.LogInformation($"Creating the order for equipment ID: {order.EquipmentId}");


            if (createdOrder == null)
            {
                _logger.LogInformation($"It was not possible to create the order");
                return NotFound();
            }
            _logger.LogInformation($"Order for equipment Id {order.EquipmentId} successfully created");
            return Ok(order);
        }
    }
}
