using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using HealthcareSupplyChain.Models;

namespace HealthcareSupplyChain.Data
{
    public static class XmlSupplySeeder
    {
        public static async Task ImportAsync(SupplyContext db, string xmlPath, ILogger logger)
        {
            var doc = XDocument.Load(xmlPath);

            // Suppliers (key: Code)
            foreach (var x in doc.Root!.Element("Suppliers")!.Elements("Supplier"))
            {
                var code = (string)x.Attribute("Code")!;
                var name = (string)x.Attribute("Name")!;
                var s = await db.Suppliers.FindAsync(code);
                if (s is null) db.Suppliers.Add(new Supplier { Code = code, Name = name });
                else s.Name = name; // upsert
            }
            await db.SaveChangesAsync();

            // CostCenters (key: Code)
            foreach (var x in doc.Root!.Element("CostCenters")!.Elements("CostCenter"))
            {
                var code = (string)x.Attribute("Code")!;
                var name = (string)x.Attribute("Name")!;
                var c = await db.CostCenters.FindAsync(code);
                if (c is null) db.CostCenters.Add(new CostCenter { Code = code, Name = name });
                else c.Name = name;
            }
            await db.SaveChangesAsync();

            // ParLocations (key: Code)
            foreach (var x in doc.Root!.Element("ParLocations")!.Elements("ParLocation"))
            {
                var code = (string)x.Attribute("Code")!;
                var name = (string)x.Attribute("Name")!;
                var cc = (string)x.Attribute("CostCenter")!;
                var p = await db.ParLocations.FindAsync(code);
                if (p is null) db.ParLocations.Add(new ParLocation { Code = code, Name = name, CostCenterCode = cc });
                else { p.Name = name; p.CostCenterCode = cc; }
            }
            await db.SaveChangesAsync();

            // Items (key: ItemNumber)
            foreach (var x in doc.Root!.Element("Items")!.Elements("Item"))
            {
                var num = (string)x.Attribute("ItemNumber")!;
                var i = await db.Items.FindAsync(num);
                if (i is null)
                {
                    db.Items.Add(new Item
                    {
                        ItemNumber = num,
                        Description = (string)x.Attribute("Description")!,
                        UOM = (string?)x.Attribute("UOM") ?? "EA",
                        LastPrice = (decimal?)x.Attribute("LastPrice"),
                        SupplierCode = (string?)x.Attribute("Supplier")
                    });
                }
                else
                {
                    i.Description = (string)x.Attribute("Description")!;
                    i.UOM = (string?)x.Attribute("UOM") ?? i.UOM;
                    i.LastPrice = (decimal?)x.Attribute("LastPrice") ?? i.LastPrice;
                    i.SupplierCode = (string?)x.Attribute("Supplier") ?? i.SupplierCode;
                }
            }
            await db.SaveChangesAsync();

            // ParAssignments (composite key: ParLocationCode + ItemNumber)
            foreach (var x in doc.Root!.Element("ParAssignments")!.Elements("ParAssignment"))
            {
                var plc = (string)x.Attribute("ParLocation")!;
                var itm = (string)x.Attribute("ItemNumber")!;
                var qty = (int)x.Attribute("ParQty")!;
                var pa = await db.ParAssignments.FindAsync(plc, itm);
                if (pa is null) db.ParAssignments.Add(new ParAssignment { ParLocationCode = plc, ItemNumber = itm, ParQty = qty });
                else pa.ParQty = qty;
            }
            await db.SaveChangesAsync();

            // InventoryTxns (idempotent tuple match)
            foreach (var x in doc.Root!.Element("InventoryTxns")!.Elements("Txn"))
            {
                var d = DateTime.Parse((string)x.Attribute("Date")!);
                var t = (string)x.Attribute("Type")!;
                var itm = (string)x.Attribute("ItemNumber")!;
                var plc = (string)x.Attribute("ParLocation")!;
                var q = (int)x.Attribute("Quantity")!;
                bool exists = await db.InventoryTxns.AnyAsync(z =>
                    z.TxnDate == d && z.Type == t && z.ItemNumber == itm &&
                    z.ParLocationCode == plc && z.Quantity == q);
                if (!exists) db.InventoryTxns.Add(new InventoryTxn
                {
                    TxnDate = d,
                    Type = t,
                    ItemNumber = itm,
                    ParLocationCode = plc,
                    Quantity = q
                });
            }
            await db.SaveChangesAsync();

            logger.LogInformation("XML import complete.");
        }

        public static async Task<XDocument> ExportAsync(SupplyContext db)
        {
            var suppliers = await db.Suppliers.AsNoTracking().ToListAsync();
            var ccs = await db.CostCenters.AsNoTracking().ToListAsync();
            var pars = await db.ParLocations.AsNoTracking().ToListAsync();
            var items = await db.Items.AsNoTracking().ToListAsync();
            var pafs = await db.ParAssignments.AsNoTracking().ToListAsync();
            var txns = await db.InventoryTxns.AsNoTracking().ToListAsync();

            return new XDocument(
              new XElement("Supply",
                new XElement("Suppliers", suppliers.Select(s => new XElement("Supplier", new XAttribute("Code", s.Code), new XAttribute("Name", s.Name)))),
                new XElement("CostCenters", ccs.Select(c => new XElement("CostCenter", new XAttribute("Code", c.Code), new XAttribute("Name", c.Name)))),
                new XElement("ParLocations", pars.Select(p => new XElement("ParLocation", new XAttribute("Code", p.Code), new XAttribute("Name", p.Name), new XAttribute("CostCenter", p.CostCenterCode)))),
                new XElement("Items", items.Select(i => new XElement("Item",
                    new XAttribute("ItemNumber", i.ItemNumber),
                    new XAttribute("Description", i.Description),
                    new XAttribute("UOM", i.UOM),
                    new XAttribute("LastPrice", i.LastPrice ?? 0),
                    new XAttribute("Supplier", i.SupplierCode ?? "")))),
                new XElement("ParAssignments", pafs.Select(pa => new XElement("ParAssignment",
                    new XAttribute("ParLocation", pa.ParLocationCode),
                    new XAttribute("ItemNumber", pa.ItemNumber),
                    new XAttribute("ParQty", pa.ParQty)))),
                new XElement("InventoryTxns", txns.Select(t => new XElement("Txn",
                    new XAttribute("Date", t.TxnDate.ToString("yyyy-MM-dd")),
                    new XAttribute("Type", t.Type),
                    new XAttribute("ItemNumber", t.ItemNumber),
                    new XAttribute("ParLocation", t.ParLocationCode),
                    new XAttribute("Quantity", t.Quantity)))))
            );
        }
    }
}
