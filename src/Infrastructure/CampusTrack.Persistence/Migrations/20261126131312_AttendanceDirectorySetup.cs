using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusTrack.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AttendanceDirectorySetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DirectoryView",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "Grid");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeIdPrefix",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "EMP");

            migrationBuilder.AddColumn<string>(
                name: "FacultyIdPrefix",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "FAC");

            migrationBuilder.AddColumn<int>(
                name: "GraceMinutes",
                schema: "dbo",
                table: "tb_companies",
                type: "int",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<string>(
                name: "StudentIdPrefix",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "STU");

            migrationBuilder.AddColumn<string>(
                name: "WorkingDayEnd",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "15:45");

            migrationBuilder.AddColumn<string>(
                name: "WorkingDayStart",
                schema: "dbo",
                table: "tb_companies",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "09:00");

            migrationBuilder.CreateTable(
                name: "tb_campus_catalog_status",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntryKey = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_campus_catalog_status", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tb_campus_catalog_status_tb_companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "tb_companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tb_campus_catalog_status_CompanyId_EntryKey",
                schema: "dbo",
                table: "tb_campus_catalog_status",
                columns: new[] { "CompanyId", "EntryKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tb_campus_catalog_status",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "DirectoryView",
                schema: "dbo",
                table: "tb_companies");

            migrationBuilder.DropColumn(
                name: "EmployeeIdPrefix",
                schema: "dbo",
                table: "tb_companies");

            migrationBuilder.DropColumn(
                name: "FacultyIdPrefix",
                schema: "dbo",
                table: "tb_companies");

            migrationBuilder.DropColumn(
                name: "GraceMinutes",
                schema: "dbo",
                table: "tb_companies");

            migrationBuilder.DropColumn(
                name: "StudentIdPrefix",
                schema: "dbo",
                table: "tb_companies");

            migrationBuilder.DropColumn(
                name: "WorkingDayEnd",
                schema: "dbo",
                table: "tb_companies");

            migrationBuilder.DropColumn(
                name: "WorkingDayStart",
                schema: "dbo",
                table: "tb_companies");
        }
    }
}
