using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusTrack.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CampusProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultCurrency",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "INR");

            migrationBuilder.AddColumn<string>(
                name: "FinancialYearStart",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: false,
                defaultValue: "April");

            migrationBuilder.AddColumn<string>(
                name: "RegisteredAddress",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultCurrency",
                schema: "dbo",
                table: "tb_companies");

            migrationBuilder.DropColumn(
                name: "FinancialYearStart",
                schema: "dbo",
                table: "tb_companies");

            migrationBuilder.DropColumn(
                name: "RegisteredAddress",
                schema: "dbo",
                table: "tb_companies");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40,
                oldNullable: true);
        }
    }
}
