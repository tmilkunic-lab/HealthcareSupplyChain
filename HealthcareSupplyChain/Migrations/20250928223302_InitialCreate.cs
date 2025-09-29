using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthcareSupplyChain.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CostCenters",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostCenters", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "ParLocations",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostCenterCode = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParLocations", x => x.Code);
                    table.ForeignKey(
                        name: "FK_ParLocations_CostCenters_CostCenterCode",
                        column: x => x.CostCenterCode,
                        principalTable: "CostCenters",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    ItemNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UOM = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SupplierCode = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.ItemNumber);
                    table.ForeignKey(
                        name: "FK_Items_Suppliers_SupplierCode",
                        column: x => x.SupplierCode,
                        principalTable: "Suppliers",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "InventoryTxns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TxnDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ItemNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemNumber1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ParLocationCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryTxns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryTxns_Items_ItemNumber1",
                        column: x => x.ItemNumber1,
                        principalTable: "Items",
                        principalColumn: "ItemNumber");
                    table.ForeignKey(
                        name: "FK_InventoryTxns_ParLocations_ParLocationCode",
                        column: x => x.ParLocationCode,
                        principalTable: "ParLocations",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParAssignments",
                columns: table => new
                {
                    ParLocationCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ItemNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ParQty = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParAssignments", x => new { x.ParLocationCode, x.ItemNumber });
                    table.ForeignKey(
                        name: "FK_ParAssignments_Items_ItemNumber",
                        column: x => x.ItemNumber,
                        principalTable: "Items",
                        principalColumn: "ItemNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParAssignments_ParLocations_ParLocationCode",
                        column: x => x.ParLocationCode,
                        principalTable: "ParLocations",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTxns_ItemNumber1",
                table: "InventoryTxns",
                column: "ItemNumber1");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTxns_ParLocationCode",
                table: "InventoryTxns",
                column: "ParLocationCode");

            migrationBuilder.CreateIndex(
                name: "IX_Items_SupplierCode",
                table: "Items",
                column: "SupplierCode");

            migrationBuilder.CreateIndex(
                name: "IX_ParAssignments_ItemNumber",
                table: "ParAssignments",
                column: "ItemNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ParLocations_CostCenterCode",
                table: "ParLocations",
                column: "CostCenterCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryTxns");

            migrationBuilder.DropTable(
                name: "ParAssignments");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "ParLocations");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "CostCenters");
        }
    }
}
