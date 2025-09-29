
namespace HealthcareSupplyChain.Models
{
    public class ParAssignment
    {
        public string ParLocationCode { get; set; } = "";
        public ParLocation? ParLocation { get; set; }

        public string ItemNumber { get; set; } = "";
        public Item? Item { get; set; }

        public int ParQty { get; set; } // Target level for replenishment
    }
}
