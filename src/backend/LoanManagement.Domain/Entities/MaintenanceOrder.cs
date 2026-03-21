using LoanManagement.Domain.Enums;
using System.Net.NetworkInformation;

namespace LoanManagement.Domain.Entities
{
    public class MaintenanceOrder : BaseEntity
    {
        public long EquipmentId { get; set; }
        public string? Description { get; set; }
        public PriorityOrder? Priority { get; set; }
        public StatusOrder? Status { get; set; }
        public DateTime? CompletedAt { get; set; }

        public void UpdateOrder(StatusOrder status)
        {
            ValidadeStatus(status);

            if (status == StatusOrder.Completed)
                Complete();

            Status = status;
        }

        private void Complete()
        {
            CompletedAt = DateTime.UtcNow;
        }

        private void ValidadeStatus(StatusOrder status)
        {
            if (Status == StatusOrder.Completed || Status == StatusOrder.Cancelled || status == Status)
                throw new ArgumentException($"Não é possível definir o status {status.ToString()} para ordem com status {Status}");
        } 
    }
}
