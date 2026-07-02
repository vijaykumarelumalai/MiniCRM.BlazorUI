using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniCRM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Company = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CustomerType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Leads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LeadNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Company = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leads", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Theme = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DefaultStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Company", "CreatedDate", "CustomerNumber", "CustomerType", "Email", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "Daily Planet", new DateTime(2026, 5, 31, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00001", "Individual", "clark@dailyplanet.com", "Clark Kent", "+1 (555) 0201" },
                    { 2, "Wayne Enterprises", new DateTime(2026, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00002", "Corporate", "bruce@waynecorp.com", "Bruce Wayne", "+1 (555) 0202" },
                    { 3, "Daily Bugle", new DateTime(2026, 6, 2, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00003", "Individual", "peter@dailybugle.com", "Peter Parker", "+1 (555) 0203" },
                    { 4, "Shield Logistics", new DateTime(2026, 6, 3, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00004", "Corporate", "steve@shield.gov", "Steve Rogers", "+1 (555) 0204" },
                    { 5, "Central City Police", new DateTime(2026, 6, 4, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00005", "Individual", "barry@ccpd.gov", "Barry Allen", "+1 (555) 0205" },
                    { 6, "Ferris Aircraft", new DateTime(2026, 6, 5, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00006", "Corporate", "hal@ferrisair.com", "Hal Jordan", "+1 (555) 0206" },
                    { 7, "Atlantis Shipping", new DateTime(2026, 6, 6, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00007", "Individual", "arthur@atlantisshipping.com", "Arthur Curry", "+1 (555) 0207" },
                    { 8, "S.T.A.R. Labs", new DateTime(2026, 6, 7, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00008", "Corporate", "victor@starlabs.com", "Victor Stone", "+1 (555) 0208" },
                    { 9, "Westview Imports", new DateTime(2026, 6, 8, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00009", "Individual", "wanda@westview.com", "Wanda Maximoff", "+1 (555) 0209" },
                    { 10, "Synthezoid Tech", new DateTime(2026, 6, 9, 12, 0, 0, 0, DateTimeKind.Utc), "CUS-00010", "Corporate", "vision@synthezoid.com", "Vision", "+1 (555) 0210" }
                });

            migrationBuilder.InsertData(
                table: "Leads",
                columns: new[] { "Id", "Company", "CreatedDate", "Email", "LeadNumber", "Name", "Phone", "Status" },
                values: new object[,]
                {
                    { 1, "Acme Corp", new DateTime(2026, 5, 21, 12, 0, 0, 0, DateTimeKind.Utc), "alice@acmecorp.com", "LEA-00001", "Alice Johnson", "+1 (555) 0101", "New" },
                    { 2, "Delta LLC", new DateTime(2026, 5, 22, 12, 0, 0, 0, DateTimeKind.Utc), "bob@deltallc.com", "LEA-00002", "Bob Smith", "+1 (555) 0102", "Contacted" },
                    { 3, "Beta Industries", new DateTime(2026, 5, 23, 12, 0, 0, 0, DateTimeKind.Utc), "charlie@betaind.com", "LEA-00003", "Charlie Brown", "+1 (555) 0103", "Qualified" },
                    { 4, "Themyscira Ent", new DateTime(2026, 5, 24, 12, 0, 0, 0, DateTimeKind.Utc), "diana@themyscira.com", "LEA-00004", "Diana Prince", "+1 (555) 0104", "New" },
                    { 5, "Omega Tech", new DateTime(2026, 5, 25, 12, 0, 0, 0, DateTimeKind.Utc), "evan@omegatech.com", "LEA-00005", "Evan Wright", "+1 (555) 0105", "Lost" },
                    { 6, "Southside Retail", new DateTime(2026, 5, 26, 12, 0, 0, 0, DateTimeKind.Utc), "fiona@southside.com", "LEA-00006", "Fiona Gallagher", "+1 (555) 0106", "Converted" },
                    { 7, "Vandelay Industries", new DateTime(2026, 5, 27, 12, 0, 0, 0, DateTimeKind.Utc), "george@vandelay.com", "LEA-00007", "George Costanza", "+1 (555) 0107", "New" },
                    { 8, "Liberty High School", new DateTime(2026, 5, 28, 12, 0, 0, 0, DateTimeKind.Utc), "hannah@liberty.edu", "LEA-00008", "Hannah Baker", "+1 (555) 0108", "Contacted" },
                    { 9, "Jurassic Research", new DateTime(2026, 5, 29, 12, 0, 0, 0, DateTimeKind.Utc), "ian@jurassic.com", "LEA-00009", "Ian Malcolm", "+1 (555) 0109", "Qualified" },
                    { 10, "Pretty Woman Ltd", new DateTime(2026, 5, 30, 12, 0, 0, 0, DateTimeKind.Utc), "julia@prettywoman.com", "LEA-00010", "Julia Roberts", "+1 (555) 0110", "New" },
                    { 11, "SixDegrees LLC", new DateTime(2026, 5, 31, 12, 0, 0, 0, DateTimeKind.Utc), "kevin@sixdegrees.com", "LEA-00011", "Kevin Bacon", "+1 (555) 0111", "Converted" },
                    { 12, "Tomb Explorer Ltd", new DateTime(2026, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), "laura@croftmanor.com", "LEA-00012", "Laura Croft", "+1 (555) 0112", "Contacted" },
                    { 13, "Dunder Mifflin", new DateTime(2026, 6, 2, 12, 0, 0, 0, DateTimeKind.Utc), "mscott@dundermifflin.com", "LEA-00013", "Michael Scott", "+1 (555) 0113", "Qualified" },
                    { 14, "Drew Investigations", new DateTime(2026, 6, 3, 12, 0, 0, 0, DateTimeKind.Utc), "nancy@drewinvestigations.com", "LEA-00014", "Nancy Drew", "+1 (555) 0114", "New" },
                    { 15, "Dunder Mifflin", new DateTime(2026, 6, 4, 12, 0, 0, 0, DateTimeKind.Utc), "oscar@dundermifflin.com", "LEA-00015", "Oscar Martinez", "+1 (555) 0115", "Lost" },
                    { 16, "Dunder Mifflin", new DateTime(2026, 6, 5, 12, 0, 0, 0, DateTimeKind.Utc), "pam@dundermifflin.com", "LEA-00016", "Pam Beesly", "+1 (555) 0116", "Converted" },
                    { 17, "Pulp Films", new DateTime(2026, 6, 6, 12, 0, 0, 0, DateTimeKind.Utc), "quentin@pulpfilms.com", "LEA-00017", "Quentin Tarantino", "+1 (555) 0117", "New" },
                    { 18, "Ralph Lauren", new DateTime(2026, 6, 7, 12, 0, 0, 0, DateTimeKind.Utc), "rachel@ralphlauren.com", "LEA-00018", "Rachel Green", "+1 (555) 0118", "Contacted" },
                    { 19, "Hunter Bros", new DateTime(2026, 6, 8, 12, 0, 0, 0, DateTimeKind.Utc), "sam@hunterbros.com", "LEA-00019", "Sam Winchester", "+1 (555) 0119", "Qualified" },
                    { 20, "Stark Industries", new DateTime(2026, 6, 9, 12, 0, 0, 0, DateTimeKind.Utc), "tony@starkindustries.com", "LEA-00020", "Tony Stark", "+1 (555) 0120", "New" }
                });

            migrationBuilder.InsertData(
                table: "Settings",
                columns: new[] { "Id", "Address", "CompanyName", "DefaultStatus", "Email", "Phone", "Theme" },
                values: new object[] { 1, "500 Innovation Way, Suite 100, Redmond, WA 98052", "Apex Enterprise Solution", "New", "contact@apexsolutions.com", "+1 (425) 555-0199", "Dark" });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CustomerNumber",
                table: "Customers",
                column: "CustomerNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Leads_LeadNumber",
                table: "Leads",
                column: "LeadNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Leads");

            migrationBuilder.DropTable(
                name: "Settings");
        }
    }
}
