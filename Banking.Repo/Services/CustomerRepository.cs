using Banking.Repository.Interfaces;
using Banking.Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banking.Repository.Services
{
    public class CustomerRepository : ICustomerRepository
    {
        private List<CustomerModel> _allCustomers;

        public CustomerRepository()
        {
            _allCustomers = new List<CustomerModel>() 
            { 
                new CustomerModel {Id = 1234, Name = "Yogi", Email = "Yogi.verma@gmail.com", AccountType = "Saving"},
                new CustomerModel {Id = 1235, Name = "Yogi", Email = "Yogi.verma@gmail.com", AccountType = "Current"},
                new CustomerModel {Id = 1236, Name = "Yogi", Email = "Yogi.verma@gmail.com", AccountType = "Overdraft"}            
            };
        }

        public void AddCustomer(CustomerModel customer)
        {
            if (_allCustomers.Any(c => c.Id == customer.Id))
                throw new ArgumentException($"Customer with ID {customer.Id} already exists.");

            _allCustomers.Add(customer);
        }

        public void DeleteCustomer(int id)
        {
            var customerToRemove = _allCustomers.SingleOrDefault(x => x.Id == id);

            if (customerToRemove != null)
            {
                _allCustomers.Remove(customerToRemove);
            }
        }

        public List<CustomerModel> GetAllCustomers()
        {
            return _allCustomers;
        }

        public CustomerModel? GetCustomerById(int id)
        {
            return _allCustomers.SingleOrDefault(x => x.Id == id);
        }

        public void UpsertCustomer(CustomerModel customer)
        {
            var existingCustomer = _allCustomers.SingleOrDefault(x => x.Id == customer.Id);

            if (existingCustomer is not null)
            {
                existingCustomer.Name = customer.Name;
                existingCustomer.Email = customer.Email;
                existingCustomer.AccountType = customer.AccountType;
            }
        }
    }
}
