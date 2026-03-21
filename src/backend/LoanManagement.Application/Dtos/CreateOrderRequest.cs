using LoanManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LoanManagement.Application.Dtos
{
    public class CreateOrderRequest
    {
        public long EquipmentId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
    }
}
