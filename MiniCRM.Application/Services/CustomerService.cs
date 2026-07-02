using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniCRM.Application.Mappings;
using MiniCRM.Application.Repositories;
using MiniCRM.Shared.DTOs;

namespace MiniCRM.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();
            return customers.Select(c => c.ToDto());
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);
            return customer?.ToDto();
        }

        public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var customerNumber = await _unitOfWork.Customers.GetNextCustomerNumberAsync();
            var customer = dto.ToEntity(customerNumber);

            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.CompleteAsync();

            return customer.ToDto();
        }

        public async Task<bool> UpdateCustomerAsync(UpdateCustomerDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var customer = await _unitOfWork.Customers.GetByIdAsync(dto.Id);
            if (customer == null) return false;

            dto.UpdateEntity(customer);
            _unitOfWork.Customers.Update(customer);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null) return false;

            _unitOfWork.Customers.Delete(customer);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
