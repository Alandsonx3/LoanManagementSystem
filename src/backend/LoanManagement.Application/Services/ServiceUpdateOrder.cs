using LoanManagement.Application.Dtos;
using LoanManagement.Application.Interface;
using LoanManagement.Application.Validations;
using LoanManagement.Domain.Entities;
using LoanManagement.Domain.Enums;
using LoanManagement.Infrastructure.Repositories.Interface;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace LoanManagement.Application.Services
{
    public class ServiceUpdateOrder : IServiceUpdateOrder
    {
        private readonly IRepository<MaintenanceOrder> _repository;
        private readonly ValidateOrder _validate;

        public ServiceUpdateOrder(IRepository<MaintenanceOrder> repository)
        {
            _repository = repository;
            _validate = new ValidateOrder();
        }
        public UpdateOrderStatusRequest UpdateOrderStatus(UpdateOrderStatusRequest status)
        {
            var order = _repository.GetById(status.Id);

            if(order == null)
                throw new KeyNotFoundException($"Ordem de serviço {status.Id} não encontrada");

            order.UpdateOrder(Enum.Parse<StatusOrder>(status.Status));

            _repository.Update(order);

            return order.Adapt<UpdateOrderStatusRequest>();
        }
    }
}
