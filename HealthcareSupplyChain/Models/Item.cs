// Models/Item.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Item
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string ItemNumber { get; set; } = ""; // stable key for idempotent seeds
    [Required] public string Description { get; set; } = "";
    public string UOM { get; set; } = "EA";
    public decimal? LastPrice { get; set; }
    public string? SupplierCode { get; set; }
    public Supplier? Supplier { get; set; }
    public ICollection<ParAssignment> ParAssignments { get; set; } = new List<ParAssignment>();
}

public class Supplier
{
    [Key] public string Code { get; set; } = ""; // e.g., MEDLINE
    [Required] public string Name { get; set; } = "";
    public ICollection<Item> Items { get; set; } = new List<Item>();
}

public class CostCenter
{
    [Key] public string Code { get; set; } = ""; // e.g., SURG-OR
    [Required] public string Name { get; set; } = "";
    public ICollection<ParLocation> ParLocations { get; set; } = new List<ParLocation>();
}

public class ParLocation
{
    [Key] public string Code { get; set; } = ""; // e.g., OR-A1-01
    [Required] public string Name { get; set; } = "";
    public string CostCenterCode { get; set; } = "";
    public CostCenter? CostCenter { get; set; }
    public ICollection<ParAssignment> ParAssignments { get; set; } = new List<ParAssignment>();
}

public class ParAssignment   // many-to-many with payload (ParQty)
{
    public string ParLocationCode { get; set; } = "";
    public ParLocation? ParLocation { get; set; }

    public string ItemNumber { get; set; } = "";
    public Item? Item { get; set; }

    public int ParQty { get; set; } // target level for replenishment
}

public class InventoryTxn
{
    public int Id { get; set; }
    public DateTime TxnDate { get; set; } = DateTime.UtcNow;
    public string ItemNumber { get; set; } = "";
    public Item? Item { get; set; }
    public string ParLocationCode { get; set; } = "";
    public ParLocation? ParLocation { get; set; }
    public int Quantity { get; set; } // negative = usage, positive = receipt/adjustment
    public string Type { get; set; } = "Usage"; // Usage, Receipt, Adjust
}
