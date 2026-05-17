using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PJATK_APBD_Cw7_s30628.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationX : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ComponentManufacturer",
                columns: new[] { "Id", "Abbreviation", "FoundationDate", "FullName" },
                values: new object[,]
                {
                    { 1, "AMD", new DateTime(1969, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Advanced Micro Devices" },
                    { 2, "INTEL", new DateTime(1968, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Intel Corporation" },
                    { 3, "NVIDIA", new DateTime(1993, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "NVIDIA Corporation" }
                });

            migrationBuilder.InsertData(
                table: "ComponentType",
                columns: new[] { "Id", "Abbreviation", "Name" },
                values: new object[,]
                {
                    { 1, "CPU", "Processor" },
                    { 2, "GPU", "Graphics Card" },
                    { 3, "RAM", "Memory" }
                });

            migrationBuilder.InsertData(
                table: "Pc",
                columns: new[] { "Id", "CreatedAt", "Name", "Stock", "Warranty", "Weight" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 8, 9, 0, 0, 0, DateTimeKind.Unspecified), "Gaming Beast X", 5, 36, 12.5 },
                    { 2, new DateTime(2026, 5, 8, 9, 15, 0, 0, DateTimeKind.Unspecified), "Office Pro Slim", 12, 24, 6.2000000000000002 },
                    { 3, new DateTime(2026, 5, 8, 9, 30, 0, 0, DateTimeKind.Unspecified), "Workstation Ultra", 2, 48, 18.899999999999999 },
                    { 4, new DateTime(2026, 5, 8, 10, 0, 0, 0, DateTimeKind.Unspecified), "Budget Home PC", 20, 12, 7.4000000000000004 }
                });

            migrationBuilder.InsertData(
                table: "Component",
                columns: new[] { "Code", "ComponentManufacturersId", "ComponentTypesId", "Description", "Name" },
                values: new object[,]
                {
                    { "CPU0000001", 1, 1, "8-core gaming processor", "Ryzen 7 7800X3D" },
                    { "CPU0000002", 2, 1, "High performance desktop CPU", "Intel i7-14700K" },
                    { "GPU0000001", 3, 2, "Mid-high range GPU", "RTX 4070" }
                });

            migrationBuilder.InsertData(
                table: "PCComponent",
                columns: new[] { "ComponentCode", "PcId", "Amount" },
                values: new object[,]
                {
                    { "CPU0000001", 1, 1 },
                    { "CPU0000001", 3, 2 },
                    { "CPU0000002", 2, 1 },
                    { "GPU0000001", 1, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ComponentType",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PCComponent",
                keyColumns: new[] { "ComponentCode", "PcId" },
                keyValues: new object[] { "CPU0000001", 1 });

            migrationBuilder.DeleteData(
                table: "PCComponent",
                keyColumns: new[] { "ComponentCode", "PcId" },
                keyValues: new object[] { "CPU0000001", 3 });

            migrationBuilder.DeleteData(
                table: "PCComponent",
                keyColumns: new[] { "ComponentCode", "PcId" },
                keyValues: new object[] { "CPU0000002", 2 });

            migrationBuilder.DeleteData(
                table: "PCComponent",
                keyColumns: new[] { "ComponentCode", "PcId" },
                keyValues: new object[] { "GPU0000001", 1 });

            migrationBuilder.DeleteData(
                table: "Pc",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Component",
                keyColumn: "Code",
                keyValue: "CPU0000001");

            migrationBuilder.DeleteData(
                table: "Component",
                keyColumn: "Code",
                keyValue: "CPU0000002");

            migrationBuilder.DeleteData(
                table: "Component",
                keyColumn: "Code",
                keyValue: "GPU0000001");

            migrationBuilder.DeleteData(
                table: "Pc",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pc",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pc",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ComponentManufacturer",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ComponentManufacturer",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ComponentManufacturer",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ComponentType",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ComponentType",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
