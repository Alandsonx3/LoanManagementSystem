using LoanManagement.Application.Dtos;
using LoanManagement.Application.Interface;
using LoanManagement.Application.Validations;
using LoanManagement.Domain.Entities;
using LoanManagement.Infrastructure.Repositories.Interface;
using Mapster;

namespace LoanManagement.Application.Services
{
    public class ServiceEquipment : IServiceEquipment
    {
        private readonly IRepository<Equipment> _repository;
        private readonly ValidateEquipment _validate;

        public ServiceEquipment(IRepository<Equipment> repository)
        {
            _repository = repository;
            _validate = new ValidateEquipment();
        }

        public CreateEquipmentRequest CreateEquipment(CreateEquipmentRequest equipment)
        {
            _validate.Execute(equipment);

            var entity = equipment.Adapt<Equipment>();
            entity.CreatedAt = DateTime.UtcNow;

            _repository.Create(entity);

            return equipment;
        }

        public List<CreateEquipmentRequest> GetEquipments()
        {
            return _repository.GetAll().Adapt<List<CreateEquipmentRequest>>();
        }
    }
}
