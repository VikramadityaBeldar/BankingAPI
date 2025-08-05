using Banking.Repository.Models;

namespace Banking.Repository.Interfaces
{
    public interface ICustomerRepository
    {
        List<CustomerModel> GetAllCustomers();

        CustomerModel? GetCustomerById(int id);

        void AddCustomer(CustomerModel customer);

        void UpsertCustomer(CustomerModel customer);

        void DeleteCustomer(int id);

    }
}