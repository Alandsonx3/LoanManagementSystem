using System;
using System.Collections.Generic;
using System.Text;

namespace LoanManagement.Application.Dtos
{
    public class CreateEquipmentRequest
    {
        public string Name { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
    }
}
