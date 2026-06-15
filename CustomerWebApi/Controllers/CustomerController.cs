using CustomerWebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerWebApi.Controllers
{

    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerDbContext _customerDbContext;

        private readonly ErrorLogService _errorLogService;  



        public CustomerController(CustomerDbContext customerDbContext,ErrorLogService errorLogService)
        {
            _customerDbContext = customerDbContext;
            _errorLogService = errorLogService;
            

        }
       
        
        
        [Authorize]
     
        [HttpGet("test")]
        public IActionResult Get()
        {
            return Ok("Authorized User");
        }
        [HttpGet]
        public  ActionResult<IEnumerable<Customer>> GetCustomers()
        {

            return   _customerDbContext.Customers;

        }

        [HttpGet("{customerId:int}")]
        public async Task<ActionResult<Customer>> GetById(int customerId)
        {
            await _errorLogService.WriteToErrorLog(message: "Initiate get custumor",model: customerId);

            var customer = await _customerDbContext.Customers.FindAsync(customerId);
            return customer;
        }

        [HttpPost]
        public async Task<ActionResult> Create(Customer customer)
        {
            await _customerDbContext.Customers.AddAsync(customer);
            await _customerDbContext.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<ActionResult> Update(Customer customer)
        {
            _customerDbContext.Customers.Update(customer);
            await _customerDbContext.SaveChangesAsync();
            return Ok();
        }


        [Authorize(Roles = "Admin")]
        
        [HttpDelete("{customerId:int}")]
        public async Task<ActionResult> Delete(int customerId)
        {
            var customer = await _customerDbContext.Customers.FindAsync(customerId);
            _customerDbContext.Customers.Remove(customer);
            await _customerDbContext.SaveChangesAsync();
            return Ok();
        } 
    }
}
