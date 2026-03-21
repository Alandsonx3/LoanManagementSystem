using LoanManagement.Application.Dtos;

namespace LoanManagement.Application.Interface
{
    public interface IServiceOrder
    {
        public CreateOrderRequest CreateOrder(CreateOrderRequest order);
        public List<CreateOrderRequest> GetOrders();
        public List<CreateOrderRequest> GetOrdersByEquipment(long id);
    }
}
