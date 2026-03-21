using LoanManagement.Domain.Enums;

namespace LoanManagement.Application.Dtos
{
    public class UpdateOrderStatusRequest
    {
        public string Status { get; set; } = string.Empty;
        public long Id { get; set; }
    }
}
