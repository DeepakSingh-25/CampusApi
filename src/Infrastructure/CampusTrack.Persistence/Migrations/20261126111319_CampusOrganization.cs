using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusTrack.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CampusOrganization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tb_campus_units",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Kind = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    UniqueKey = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Head = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    StaffCategory = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_campus_units", x => x.Id);
                    table.UniqueConstraint("AK_tb_campus_units_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.ForeignKey(
                        name: "FK_tb_campus_units_tb_campus_units_CompanyId_ParentId",
                        columns: x => new { x.CompanyId, x.ParentId },
                        principalSchema: "dbo",
                        principalTable: "tb_campus_units",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tb_campus_units_tb_companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "tb_companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tb_campus_units_CompanyId_ParentId_UniqueKey",
                schema: "dbo",
                table: "tb_campus_units",
                columns: new[] { "CompanyId", "ParentId", "UniqueKey" },
                unique: true,
                filter: "[ParentId] IS NOT NULL AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_tb_campus_units_CompanyId_UniqueKey",
                schema: "dbo",
                table: "tb_campus_units",
                columns: new[] { "CompanyId", "UniqueKey" },
                unique: true,
                filter: "[ParentId] IS NULL AND [IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tb_campus_units",
                schema: "dbo");
        }
    }
}
