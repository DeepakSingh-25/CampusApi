using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CampusTrack.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class StudentAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tb_attendance_codes",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Meaning = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Credit = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_attendance_codes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tb_attendance_codes_tb_companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "tb_companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tb_student_attendance_months",
                schema: "dbo",
                columns: table => new
                {
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Month = table.Column<DateOnly>(type: "date", nullable: false),
                    Revision = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Locked = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_student_attendance_months", x => new { x.CompanyId, x.Month });
                    table.ForeignKey(
                        name: "FK_tb_student_attendance_months_tb_companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "dbo",
                        principalTable: "tb_companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tb_student_attendance_marks",
                schema: "dbo",
                columns: table => new
                {
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Day = table.Column<DateOnly>(type: "date", nullable: false),
                    CodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecordedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecordedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_student_attendance_marks", x => new { x.StudentId, x.Day });
                    table.ForeignKey(
                        name: "FK_tb_student_attendance_marks_tb_attendance_codes_CodeId",
                        column: x => x.CodeId,
                        principalSchema: "dbo",
                        principalTable: "tb_attendance_codes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tb_student_attendance_marks_tb_students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "dbo",
                        principalTable: "tb_students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "tb_attendance_codes",
                columns: new[] { "Id", "Category", "Code", "CompanyId", "Credit", "Meaning" },
                values: new object[,]
                {
                    { new Guid("e20bc0de-0000-4000-8000-000000000001"), "Working", "PR", null, 1m, "Present" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000002"), "Absence", "AB", null, 0m, "Absent" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000003"), "Leave", "LV", null, 0m, "Leave" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000004"), "Leave", "SL", null, 0m, "Sick leave" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000005"), "Leave", "CL", null, 0m, "Casual leave" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000006"), "Leave", "ML", null, 0m, "Medical leave" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000007"), "Working", "HD", null, 0.5m, "Half day" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000008"), "Working", "LT", null, 1m, "Late" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000009"), "Working", "EE", null, 1m, "Early exit" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000010"), "Working", "SP", null, 1m, "Sports" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000011"), "Working", "FT", null, 1m, "Field trip" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000012"), "Working", "OD", null, 1m, "On duty" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000013"), "Non-working", "WO", null, 0m, "Week off" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000014"), "Non-working", "PH", null, 0m, "Public holiday" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000015"), "Non-working", "HO", null, 0m, "Holiday" },
                    { new Guid("e20bc0de-0000-4000-8000-000000000016"), "Absence", "UA", null, 0m, "Unauthorised absence" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tb_attendance_codes_CompanyId_Code",
                schema: "dbo",
                table: "tb_attendance_codes",
                columns: new[] { "CompanyId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_student_attendance_marks_CodeId",
                schema: "dbo",
                table: "tb_student_attendance_marks",
                column: "CodeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tb_student_attendance_marks",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "tb_student_attendance_months",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "tb_attendance_codes",
                schema: "dbo");
        }
    }
}
