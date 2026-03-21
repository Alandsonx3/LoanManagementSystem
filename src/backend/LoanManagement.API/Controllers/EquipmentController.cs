using LoanManagement.Application.Dtos;
using LoanManagement.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;

namespace LoanManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        private readonly IServiceEquipment _equipmentService;
        private readonly ILogger<EquipmentController> _logger;

        public EquipmentController(IServiceEquipment equipmentService, ILogger<EquipmentController> logger)
        {
            _equipmentService = equipmentService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            _logger.LogInformation("Fetching all equipments");
            var result = _equipmentService.GetEquipments();
            if (result == null)
            {
                _logger.LogInformation("Not found equipments");
                return NotFound();
            }
            _logger.LogInformation("Get all equipments");
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateEquipmentRequest equipment)
        {
            var createdEquipment = _equipmentService.CreateEquipment(equipment);
            _logger.LogInformation($"Creating the equipment: {equipment.Name} - {equipment.SerialNumber}");


            if (createdEquipment == null)
            {
                _logger.LogInformation($"It was not possible to create the equipment: {equipment.Name} - {equipment.SerialNumber}");
                return NotFound();
            }

            _logger.LogInformation($"Equipment successfully created");
            return Ok(equipment);
        }
    }
}
