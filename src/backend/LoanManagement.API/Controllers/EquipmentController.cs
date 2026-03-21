using LoanManagement.Application.Dtos;
using LoanManagement.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        private readonly IServiceEquipment _equipmentService;

        public EquipmentController(IServiceEquipment equipmentService)
        {
            _equipmentService = equipmentService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_equipmentService.GetEquipments());
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateEquipmentRequest equipment)
        {
            var createdEquipment = _equipmentService.CreateEquipment(equipment);

            if (createdEquipment == null) return NotFound();

            return Ok(equipment);
        }
    }
}
