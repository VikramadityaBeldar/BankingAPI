using Banking.Application.Interfaces;
using Banking.Application.Models;
using Banking.Repository.Interfaces;
using Banking.Repository.Models;

namespace Banking.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository) 
        {
            _customerRepository = customerRepository;
        }

        public void AddCustomer(Models.CustomerModel customer)
        {
            var _customer = new Repository.Models.CustomerModel() 
            { 
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                AccountType = customer.AccountType
            };

            _customerRepository.AddCustomer(_customer);
        }

        public void DeleteCustomer(int id)
        {
            _customerRepository.DeleteCustomer(id);
        }

        public List<Models.CustomerModel> GetAllCustomers()
        {
            var customers = _customerRepository.GetAllCustomers();
            var customerModels = new List<Models.CustomerModel>();

            foreach (var item in customers)
            {
                var customerModel = new Models.CustomerModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Email = item.Email,
                    AccountType = item.AccountType
                };

                customerModels.Add(customerModel);
            }
            return customerModels;
        }

        public Models.CustomerModel? GetCustomerById(int id)
        {
            var customer = _customerRepository.GetCustomerById(id);

            if (customer is null)
            {
                return null;
            }

            return new Models.CustomerModel
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                AccountType = customer.AccountType
            };
           
        }

        public void UpsertCustomer(Models.CustomerModel customer)
        {
            _customerRepository.UpsertCustomer(new Repository.Models.CustomerModel() 
            { 
                Id = customer.Id, 
                Name = customer.Name, 
                AccountType = customer.AccountType,
                Email = customer.Email            
            });
        }
    }
}
