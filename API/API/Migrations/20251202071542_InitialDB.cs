using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class InitialDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubCategory = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountStatus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manufacturer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<float>(type: "real", nullable: false),
                    Ordered = table.Column<bool>(type: "bit", nullable: false),
                    AssetCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Assets_AssetCategories_AssetCategoryId",
                        column: x => x.AssetCategoryId,
                        principalTable: "AssetCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Returned = table.Column<bool>(type: "bit", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinePaid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AssetCategories",
                columns: new[] { "Id", "Category", "SubCategory" },
                values: new object[,]
                {
                    { 1, "IT Equipment", "Laptops" },
                    { 2, "IT Equipment", "Desktops" },
                    { 3, "IT Equipment", "Servers" },
                    { 4, "IT Equipment", "Networking Equipment" },
                    { 5, "Software / Licenses", "Operating Systems" },
                    { 6, "Software / Licenses", "Productivity Software" },
                    { 7, "Office", "Desks" },
                    { 8, "Office", "chairs" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AccountStatus", "CreatedOn", "Email", "FullName", "MobileNumber", "Password", "UserType" },
                values: new object[] { 1, "ACTIVE", new DateTime(2025, 11, 1, 13, 28, 12, 0, DateTimeKind.Unspecified), "admin@gmail.com", "Admin", "1234567890", "admin1998", "ADMIN" });

            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "Id", "AssetCategoryId", "Manufacturer", "Name", "Ordered", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Dell", "Dell XPS 13", false, 1200f },
                    { 2, 1, "HP", "HP Spectre x360", false, 1100f },
                    { 3, 1, "Lenovo", "Lenovo ThinkPad X1", false, 1000f },
                    { 4, 2, "Dell", "Dell OptiPlex 7080", false, 900f },
                    { 5, 2, "HP", "HP EliteDesk 800", false, 850f },
                    { 6, 2, "Lenovo", "Lenovo IdeaCentre 5", false, 950f },
                    { 7, 3, "Dell", "Dell PowerEdge R740", false, 5000f },
                    { 8, 3, "HPE", "HPE ProLiant DL380", false, 4800f },
                    { 9, 3, "Lenovo", "Lenovo ThinkSystem SR650", false, 5200f },
                    { 10, 4, "Cisco", "Cisco Catalyst 9200", false, 1200f },
                    { 11, 4, "TP-Link", "TP-Link TL-SG108", false, 400f },
                    { 12, 4, "Juniper", "Juniper EX4300", false, 1500f },
                    { 13, 5, "Microsoft", "Windows 11 Pro", false, 150f },
                    { 14, 5, "Microsoft", "Windows Server 2022", false, 200f },
                    { 15, 6, "Microsoft", "MS Office 365", false, 100f },
                    { 16, 6, "Adobe", "Adobe Acrobat Pro", false, 120f },
                    { 17, 7, "IKEA", "IKEA Bekant Desk", false, 300f },
                    { 18, 7, "Steelcase", "Steelcase Series 1 Desk", false, 450f },
                    { 19, 8, "Herman Miller", "Herman Miller Aeron Chair", false, 500f },
                    { 20, 8, "IKEA", "IKEA Markus Chair", false, 250f },
                    { 21, 1, "Dell", "Dell Inspiron 15", false, 1300f },
                    { 22, 1, "HP", "HP Envy 13", false, 1150f },
                    { 23, 1, "Lenovo", "Lenovo Yoga 9i", false, 1200f },
                    { 24, 2, "Dell", "Dell OptiPlex 5070", false, 950f },
                    { 25, 2, "HP", "HP ProDesk 600", false, 900f },
                    { 26, 2, "Lenovo", "Lenovo ThinkCentre M90", false, 1000f },
                    { 27, 3, "Dell", "Dell PowerEdge R740xd", false, 5300f },
                    { 28, 3, "HPE", "HPE ProLiant DL360", false, 4900f },
                    { 29, 3, "Lenovo", "Lenovo ThinkSystem SR630", false, 5100f },
                    { 30, 4, "Cisco", "Cisco Catalyst 9300", false, 1400f },
                    { 31, 4, "TP-Link", "TP-Link TL-SG105", false, 450f },
                    { 32, 4, "Juniper", "Juniper EX3400", false, 1600f },
                    { 33, 5, "Microsoft", "Windows 10 Pro", false, 180f },
                    { 34, 5, "Microsoft", "Windows Server 2019", false, 220f },
                    { 35, 6, "Microsoft", "MS Office 2019", false, 110f },
                    { 36, 6, "Adobe", "Adobe Photoshop", false, 130f },
                    { 37, 7, "IKEA", "IKEA Linnmon Desk", false, 320f },
                    { 38, 7, "Steelcase", "Steelcase Series 2 Desk", false, 470f },
                    { 39, 8, "Herman Miller", "Herman Miller Sayl Chair", false, 520f },
                    { 40, 8, "IKEA", "IKEA Jarvfjallet Chair", false, 260f },
                    { 41, 1, "Dell", "Dell Latitude 7420", false, 1250f },
                    { 42, 1, "HP", "HP EliteBook 840", false, 1180f },
                    { 43, 1, "Lenovo", "Lenovo ThinkPad T14", false, 1220f },
                    { 44, 2, "Dell", "Dell OptiPlex 3080", false, 980f },
                    { 45, 2, "HP", "HP ProDesk 400", false, 920f },
                    { 46, 2, "Lenovo", "Lenovo ThinkCentre M70", false, 1020f },
                    { 47, 3, "Dell", "Dell PowerEdge R940", false, 5400f },
                    { 48, 3, "HPE", "HPE ProLiant DL560", false, 5000f },
                    { 49, 3, "Lenovo", "Lenovo ThinkSystem SR650 V2", false, 5150f },
                    { 50, 4, "Cisco", "Cisco Catalyst 9400", false, 1450f },
                    { 51, 4, "TP-Link", "TP-Link TL-SG108E", false, 470f },
                    { 52, 4, "Juniper", "Juniper EX2300", false, 1650f },
                    { 53, 5, "Microsoft", "Windows 11 Enterprise", false, 185f },
                    { 54, 5, "Microsoft", "Windows Server 2022 Datacenter", false, 225f },
                    { 55, 6, "Microsoft", "MS Office 2021", false, 115f },
                    { 56, 6, "Adobe", "Adobe Illustrator", false, 135f },
                    { 57, 7, "IKEA", "IKEA Bekant Corner Desk", false, 330f },
                    { 58, 7, "Steelcase", "Steelcase Series 3 Desk", false, 480f },
                    { 59, 8, "Herman Miller", "Herman Miller Embody Chair", false, 540f }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Assets_AssetCategoryId",
                table: "Assets",
                column: "AssetCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AssetId",
                table: "Orders",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "AssetCategories");
        }
    }
}
