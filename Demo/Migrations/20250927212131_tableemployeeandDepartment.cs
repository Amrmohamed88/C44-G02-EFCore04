using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class tableemployeeandDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployessTable",
                columns: table => new
                {
                    EmpId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "10, 10"),
                    EmployeeName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployessTable", x => x.EmpId);
                    table.CheckConstraint("check emp age range ", "[Age] Between 22 and 40");
                });

            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    DeptID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "10, 10"),
                    Departmentname = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Dateifceation = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    DeptMangerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.DeptID);
                    table.ForeignKey(
                        name: "FK_Department_EmployessTable_DeptMangerId",
                        column: x => x.DeptMangerId,
                        principalTable: "EmployessTable",
                        principalColumn: "EmpId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Department",
                columns: new[] { "DeptID", "Dateifceation", "Departmentname", "DeptMangerId" },
                values: new object[,]
                {
                    { 10, new DateTime(2025, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "IT", null },
                    { 20, new DateTime(2025, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "HR", null },
                    { 30, new DateTime(2025, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Payroll", null }
                });

            migrationBuilder.InsertData(
                table: "EmployessTable",
                columns: new[] { "EmpId", "Age", "DepartmentId", "Email", "EmployeeName", "Password", "PhoneNumber", "Salary" },
                values: new object[,]
                {
                    { 10, 30, 1, "amr@gmail.com", "Ahmed", "Passw@rd", "01123293888", 10000m },
                    { 20, 35, 2, "ali@gmail.com", "Ali", "Passw@rd", "01123293888", 20000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Department_DeptMangerId",
                table: "Department",
                column: "DeptMangerId",
                unique: true,
                filter: "[DeptMangerId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Department");

            migrationBuilder.DropTable(
                name: "EmployessTable");
        }
    }
}
