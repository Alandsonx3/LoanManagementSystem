using LoanManagement.Application.Dtos;
using LoanManagement.Domain.Enums;

namespace LoanManagement.Application.Interface
{
    public interface IServiceUpdateOrder
    {
        public UpdateOrderStatusRequest UpdateOrderStatus(UpdateOrderStatusRequest status);
    }
}
