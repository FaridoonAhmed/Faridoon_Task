using System.Collections.Generic;
namespace Loom.Models
{
    public class Lead
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<LeadImage> Images { get; set; } = new();
    }
    public class LeadImage
    {
        public int Id { get; set; }
        public string Base64Data { get; set; }
        public int LeadId { get; set; }
        public Lead Lead { get; set; }
    }
}
