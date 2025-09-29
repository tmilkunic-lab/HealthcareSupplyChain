using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HealthcareSupplyChain.Models
{
    public class ParLocation
    {
        [Key]
        public string Code { get; set; } = "";  // e.g., OR-A1-01

        [Required]
        public string Name { get; set; } = "";

        public string CostCenterCode { get; set; } = "";
        public CostCenter? CostCenter { get; set; }

        public ICollection<ParAssignment> ParAssignments { get; set; } = new List<ParAssignment>();
    }
}
