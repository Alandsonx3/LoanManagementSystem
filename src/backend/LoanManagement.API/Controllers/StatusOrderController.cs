using LoanManagement.Application.Dtos;
using LoanManagement.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mysqlx.Crud;
using Org.BouncyCastle.Asn1.X509;

namespace LoanManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusOrderController : ControllerBase
    {
        private readonly IServiceUpdateOrder _serviceUpdateOrder;
        private readonly ILogger<StatusOrderController> _logger;

        public StatusOrderController(IServiceUpdateOrder serviceUpdateOrder, ILogger<StatusOrderController> logger)
        {
            _serviceUpdateOrder = serviceUpdateOrder;
            _logger = logger;
        }

        [HttpPut]
        public IActionResult ChangeStatusOrder([FromBody] UpdateOrderStatusRequest status)
        {
            var changedStatus = _serviceUpdateOrder.UpdateOrderStatus(status);
            _logger.LogInformation($"Changed the order for equipment ID: {status.Id}");


            if (changedStatus == null)
            {
                _logger.LogInformation($"It was not possible to change the order");
                return NotFound();
            }

            _logger.LogInformation($"Order for equipment Id {status.Id} successfully changed");
            return Ok(status);
        }
    }
}
