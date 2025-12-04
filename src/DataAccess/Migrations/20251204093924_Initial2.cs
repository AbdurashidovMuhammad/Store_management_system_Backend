using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Initial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Customer_Id",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "User_Id",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "Product_Id",
                table: "Sale_Items");

            migrationBuilder.DropColumn(
                name: "Sale_Id",
                table: "Sale_Items");

            migrationBuilder.DropColumn(
                name: "Supplier_Id",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "Product_Id",
                table: "Purchase_Items");

            migrationBuilder.DropColumn(
                name: "Purchase_Id",
                table: "Purchase_Items");

            migrationBuilder.DropColumn(
                name: "Category_Id",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Customer_Id",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Sale_Id",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "User_Id",
                table: "Audit_Logs");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password_Hash",
                value: "$2a$12$zQyJDUmvYoVqowZO1rB2iu7wDrnGBOUDP./e/Cf7XbotdlCBxqtQ2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Customer_Id",
                table: "Sales",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "User_Id",
                table: "Sales",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Product_Id",
                table: "Sale_Items",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Sale_Id",
                table: "Sale_Items",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Supplier_Id",
                table: "Purchases",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Product_Id",
                table: "Purchase_Items",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Purchase_Id",
                table: "Purchase_Items",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Category_Id",
                table: "Products",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Customer_Id",
                table: "Payments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Sale_Id",
                table: "Payments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "User_Id",
                table: "Audit_Logs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password_Hash",
                value: "$2a$12$faLAtdbCCmrP8FJyJ9iC/OKx3ynmvNKYPUJZb.tJ3zxUc.7efLxXi");
        }
    }
}
