using Application.Dtos.Customers;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using PresenApplicationtation.Dtos.Customers;
using Application.Interfaces.Customers;


namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("{customerId}")]
        public async Task<ActionResult<CustomerResponseDto>> GetById(Guid customerId)
        {
            var customer = await _customerService.GetByIdAsync(customerId);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerListDto>>> GetAll()
        {
            var customers = await _customerService.GetAllAsync();
            return Ok(customers);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerResponseDto>> Create(CreateCustomerDto createCustomerDto)
        {
            try
            {
                var createdCustomer = await _customerService.AddAsync(createCustomerDto);
                return CreatedAtAction(nameof(GetById), new { customerId = createdCustomer.CustomerId }, createdCustomer);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{customerId}")]
        public async Task<ActionResult<CustomerResponseDto>> Update(Guid customerId, UpdateCustomerDto updateCustomerDto)
        {
            try
            {
                updateCustomerDto.CustomerId = customerId;
                var updatedCustomer = await _customerService.UpdateAsync(updateCustomerDto);
                return Ok(updatedCustomer);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{customerId}")]
        public async Task<IActionResult> Delete(Guid customerId)
        {
            var result = await _customerService.DeleteAsync(customerId);

            if (result)
                return Ok("Customer deleted successfully");

            return NotFound("Customer not found");
        }
    }
}
