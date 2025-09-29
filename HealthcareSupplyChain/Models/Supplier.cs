using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HealthcareSupplyChain.Models
{
    public class Supplier
    {
        [Key]
        public string Code { get; set; } = "";  // e.g., MEDLINE

        [Required]
        public string Name { get; set; } = "";

        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
