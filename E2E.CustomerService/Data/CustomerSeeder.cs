
using E2E.Library.Models;
using Microsoft.EntityFrameworkCore;

namespace E2E.CustomerService.Data.Seed
{
    public static class CustomerSeeder
    {
        public static async Task SeedAsync(CustomerDbContext context)
        {
            // Prevent duplicate seed data
            if (await context.Customers.AnyAsync())
                return;

            var customer1Id = Guid.Parse(
                "33333333-3333-3333-3333-333333333333");

            var customer2Id = Guid.Parse(
                "44444444-4444-4444-4444-444444444444");

            var customers = new List<CustomerModel>
            {
                new CustomerModel
                {
                    Id = customer1Id,
                    IdentityUserId = "test-identity-user-333",
                    FirstName = "John",
                    LastName = "Doe",
                    PhoneNumber = "0612345678",
                    CreatedAt = new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc),
                    Addresses =
                    [
                        new CustomerAddressModel
                        {
                            Id = Guid.Parse(
                                "55555555-5555-5555-5555-555555555555"),
                            CustomerId = customer1Id,
                            Street = "Main Street",
                            HouseNumber = "33",
                            City = "Amsterdam",
                            PostalCode = "3333 AB",
                            Country = "Netherlands",
                            IsDefault = true
                        },
                        new CustomerAddressModel
                        {
                            Id = Guid.Parse(
                                "66666666-6666-6666-6666-666666666666"),
                            CustomerId = customer1Id,
                            Street = "Second Street",
                            HouseNumber = "44",
                            City = "Rotterdam",
                            PostalCode = "4444 CD",
                            Country = "Netherlands",
                            IsDefault = false
                        }
                    ]
                },

                new CustomerModel
                {
                    Id = customer2Id,
                    IdentityUserId = "test-identity-user-444",
                    FirstName = "Jane",
                    LastName = "Smith",
                    PhoneNumber = "0687654321",
                    CreatedAt = new DateTime(2026, 12, 3, 11, 0, 0, DateTimeKind.Utc),
                    Addresses =
                    [
                        new CustomerAddressModel
                        {
                            Id = Guid.Parse(
                                "77777777-7777-7777-7777-777777777777"),
                            CustomerId = customer2Id,
                            Street = "Park Avenue",
                            HouseNumber = "55",
                            City = "Utrecht",
                            PostalCode = "5555 EF",
                            Country = "Netherlands",
                            IsDefault = true
                        },
                        new CustomerAddressModel
                        {
                            Id = Guid.Parse(
                                "88888888-8888-8888-8888-888888888888"),
                            CustomerId = customer2Id,
                            Street = "Garden Street",
                            HouseNumber = "66",
                            City = "The Hague",
                            PostalCode = "6666 GH",
                            Country = "Netherlands",
                            IsDefault = false
                        }
                    ]
                }
            };

            await context.Customers.AddRangeAsync(customers);

            await context.SaveChangesAsync();
        }
    }
}
