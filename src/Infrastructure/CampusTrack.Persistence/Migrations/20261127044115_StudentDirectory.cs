using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusTrack.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class StudentDirectory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tb_students",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AdmissionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Programme = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Semester = table.Column<int>(type: "int", nullable: false),
                    Section = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Admitted = table.Column<DateOnly>(type: "date", nullable: false),
                    Blood = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Residence = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Fees = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Mentor = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    Revision = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tb_students_tb_companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "tb_companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tb_students_CompanyId_AdmissionNumber",
                schema: "dbo",
                table: "tb_students",
                columns: new[] { "CompanyId", "AdmissionNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tb_students",
                schema: "dbo");
        }
    }
}
