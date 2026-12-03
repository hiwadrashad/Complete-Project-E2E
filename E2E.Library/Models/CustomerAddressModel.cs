using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace E2E.Library.Models
{
    public class CustomerAddressModel
    {
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }

        public string Street { get; set; } = string.Empty;

        public string HouseNumber { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public bool IsDefault { get; set; }

        [JsonIgnore]
        public CustomerModel? Customer { get; set; }
    }
}
