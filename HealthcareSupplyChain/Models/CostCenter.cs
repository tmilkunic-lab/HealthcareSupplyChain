using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace HealthcareSupplyChain.Models
{
    public class Item
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string ItemNumber { get; set; } = "";   // Stable SKU/Item Number

        [Required]
        public string Description { get; set; } = "";

        public string UOM { get; set; } = "EA";
        public decimal? LastPrice { get; set; }

        public string? SupplierCode { get; set; }
        public Supplier? Supplier { get; set; }

        public ICollection<ParAssignment> ParAssignments { get; set; } = new List<ParAssignment>();
    }
}
