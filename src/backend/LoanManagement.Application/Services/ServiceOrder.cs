using LoanManagement.Application.Dtos;
using LoanManagement.Application.Interface;
using LoanManagement.Application.Validations;
using LoanManagement.Domain.Entities;
using LoanManagement.Domain.Enums;
using LoanManagement.Infrastructure.Repositories.Interface;
using Mapster;

namespace LoanManagement.Application.Services
{
    public class ServiceOrder : IServiceOrder
    {
        private readonly IRepository<MaintenanceOrder> _repository;
        private readonly ValidateOrder _validate;

        public ServiceOrder(IRepository<MaintenanceOrder> repository)
        {
            _repository = repository;
            _validate = new ValidateOrder();
        }

        public CreateOrderRequest CreateOrder(CreateOrderRequest order)
        {
            _validate.Execute(order);

            var entity = order.Adapt<MaintenanceOrder>();
            entity.CreatedAt = DateTime.UtcNow;
            entity.Status = StatusOrder.Open;

            _repository.Create(entity);

            return order;
        }

        public List<CreateOrderRequest> GetOrders()
        {
            return _repository.GetAll().Adapt<List<CreateOrderRequest>>();
        }

        public List<CreateOrderRequest> GetOrdersByEquipment(long id)
        {
            var result = _repository.GetAll().Adapt<List<CreateOrderRequest>>();
            var filter = result.Where(order => order.EquipmentId == id).ToList();
            return filter;
        }
    }
}
