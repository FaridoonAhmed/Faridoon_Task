using System.Collections.Generic;

namespace Loom.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<CustomerImage> Images { get; set; } = new();
    }

    public class CustomerImage
    {
        public int Id { get; set; }
        public string Base64Data { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}
