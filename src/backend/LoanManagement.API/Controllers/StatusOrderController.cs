using LoanManagement.Application.Dtos;
using LoanManagement.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusOrderController : ControllerBase
    {
        private readonly IServiceUpdateOrder _serviceUpdateOrder;

        public StatusOrderController(IServiceUpdateOrder serviceUpdateOrder)
        {
            _serviceUpdateOrder = serviceUpdateOrder;
        }

        [HttpPut]
        public IActionResult ChangeStatusOrder([FromBody] UpdateOrderStatusRequest status)
        {
            var changedStatus = _serviceUpdateOrder.UpdateOrderStatus(status);

            if (changedStatus == null) return NotFound();

            return Ok(status);
        }
    }
}
