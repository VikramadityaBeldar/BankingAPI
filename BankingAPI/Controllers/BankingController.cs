using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Banking.Application.Models;
using Banking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace BankingAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BankingController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public BankingController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [AllowAnonymous]
        [HttpGet("allcustomers")]
        public IActionResult GetAllCustomers()
        {
            var customers = _customerService.GetAllCustomers();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public IActionResult GetCustomer(int id) 
        {
            var customer = _customerService.GetCustomerById(id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }

        [HttpPost]
        public IActionResult AddCustomer([FromBody]CustomerModel customer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _customerService.AddCustomer(customer);
            return CreatedAtAction(nameof(GetCustomer), new { Id = customer.Id }, customer);
        }

        [HttpPost("batch")]
        public IActionResult AddMultipleCustomer([FromBody] List<CustomerModel> customers)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            foreach(var customer in customers)
            {
                _customerService.AddCustomer(customer);
            }

            return Ok(new
            {
                message = $"{customers.Count} customers added successfully.",
                customers = customers
            });
        }

        [HttpPut("{id}")]
        public IActionResult UpsertCustomer(int id, [FromBody] CustomerModel customer)
        {
            if (id != customer.Id)
                return BadRequest("ID in URL and body do not match.");

            var existingCustomer = _customerService.GetCustomerById(id);

            if (existingCustomer == null)
            {
                _customerService.AddCustomer(customer); // Insert
                return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
            }

            _customerService.UpsertCustomer(customer);

            return Ok(new { message = "Customer updated successfully.", customer });
        }

        [HttpPut("batch")]
        public IActionResult UpsertMultipleCustomers([FromBody] List<CustomerModel> customers)
        {
            if (customers == null || customers.Count == 0)
                return BadRequest("Customer list is empty.");

            var inserted = new List<CustomerModel>();
            var updated = new List<CustomerModel>();

            foreach (var customer in customers)
            {
                var existingCustomer = _customerService.GetCustomerById(customer.Id);

                if (existingCustomer == null)
                {
                    _customerService.AddCustomer(customer);
                    inserted.Add(customer);                        
                }
                else
                {
                    _customerService.UpsertCustomer(customer); // Update
                    updated.Add(customer);
                }
            }

            return Ok(new
            {
                message = "Batch upsert completed.",
                insertedCount = inserted.Count,
                updatedCount = updated.Count,
                inserted,
                updated
            });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCustomer(int id)
        {
            var existing = _customerService.GetCustomerById(id);
            if (existing == null)
                return NotFound($"Customer with ID {id} not found.");

            _customerService.DeleteCustomer(id);

            return Ok(new { message = $"Customer with ID : {id} deleted successfully." });
        }
    }
}
