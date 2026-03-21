using LoanManagement.Application.Dtos;

namespace LoanManagement.Application.Interface
{
    public interface IServiceEquipment
    {
        public CreateEquipmentRequest CreateEquipment(CreateEquipmentRequest equipment);
        public List<CreateEquipmentRequest> GetEquipments();
    }
}
