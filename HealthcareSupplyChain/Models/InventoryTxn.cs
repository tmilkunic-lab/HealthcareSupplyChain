using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthcareSupplyChain.Models
{
    public class InventoryTxn
    {
        public int Id { get; set; }


        [Column("TxnDate")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required] public string Type { get; set; } = "";
        [Required] public string ItemNumber { get; set; } = "";
        [Required] public string ParLocationCode { get; set; } = "";
        public int Quantity { get; set; }      

        public Item? Item { get; set; }
        public ParLocation? ParLocation { get; set; }
    }
}
