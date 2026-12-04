
using E2E.CustomerService.Data;
using E2E.Library.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E2E.CustomerService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomerController : ControllerBase
{
    private readonly CustomerDbContext _context;

    public CustomerController(CustomerDbContext context)
    {
        _context = context;
    }

    // GET: api/customer/me
    // Retrieves the currently authenticated Entra ID user
    [HttpGet("me")]
    public IActionResult GetCurrentCustomer()
    {
        var identityUserId = User.FindFirst("oid")?.Value;

        var email = User.FindFirst("preferred_username")?.Value;

        var firstName = User.FindFirst("given_name")?.Value;

        var lastName = User.FindFirst("family_name")?.Value;

        if (string.IsNullOrEmpty(identityUserId))
            return Unauthorized("User identity not found.");

        return Ok(new
        {
            IdentityUserId = identityUserId,
            Email = email,
            FirstName = firstName,
            LastName = lastName
        });
    }

    // GET: api/customer/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCustomer(Guid id)
    {
        var customer = await _context.Customers
            .Include(c => c.Addresses)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
            return NotFound();

        return Ok(customer);
    }

    // GET: api/customer
    [HttpGet]
    public async Task<IActionResult> GetCustomers()
    {
        var customers = await _context.Customers
            .Include(c => c.Addresses)
            .ToListAsync();

        return Ok(customers);
    }

    // POST: api/customer
    [HttpPost]
    public async Task<IActionResult> CreateCustomer(
        CustomerModel customer)
    {
        customer.Id = Guid.NewGuid();
        customer.CreatedAt = DateTime.UtcNow;

        _context.Customers.Add(customer);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetCustomer),
            new { id = customer.Id },
            customer
        );
    }

    // PUT: api/customer/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateCustomer(
        Guid id,
        CustomerModel updatedCustomer)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
            return NotFound();

        customer.FirstName = updatedCustomer.FirstName;
        customer.LastName = updatedCustomer.LastName;
        customer.PhoneNumber = updatedCustomer.PhoneNumber;

        await _context.SaveChangesAsync();

        return Ok(customer);
    }

    // DELETE: api/customer/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCustomer(Guid id)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
            return NotFound();

        _context.Customers.Remove(customer);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
