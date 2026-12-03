using System;
using System.Collections.Generic;
using System.Text;

namespace E2E.Library.Models
{
    public class CustomerModel
    {
        public Guid Id { get; set; }

        // ID belonging to Microsoft Identity
        public string IdentityUserId { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<CustomerAddressModel> Addresses { get; set; } = [];
    }
}
