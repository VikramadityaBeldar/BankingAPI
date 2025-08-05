using Banking.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banking.Application.Interfaces
{
    public interface ICustomerService
    {
        List<CustomerModel> GetAllCustomers();
        CustomerModel? GetCustomerById(int id);
        void AddCustomer(CustomerModel customer);
        void UpsertCustomer(CustomerModel customer);

        void DeleteCustomer(int id);
    }
}
