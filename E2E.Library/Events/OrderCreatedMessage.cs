using System;
using System.Collections.Generic;
using System.Text;

namespace E2E.Library.Events
{
    public class OrderCreatedMessage
    {
        public Guid OrderId { get; set; }

        public List<Guid> ProductIds { get; set; } = [];
    }
}
