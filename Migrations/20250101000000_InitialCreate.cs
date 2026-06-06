using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NobetCizelgesi.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── AppUsers ──────────────────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    Id           = table.Column<int>(type: "int", nullable: false)
                                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username     = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HospitalName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email        = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsAdmin      = table.Column<bool>(type: "bit", nullable: false),
                    IsActive     = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt    = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUsers", x => x.Id);
                });

            // ── GeneralSettings ───────────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "GeneralSettings",
                columns: table => new
                {
                    Id               = table.Column<int>(type: "int", nullable: false)
                                            .Annotation("SqlServer:Identity", "1, 1"),
                    UserId           = table.Column<int>(type: "int", nullable: false),
                    EnableShift_8_16 = table.Column<bool>(type: "bit", nullable: false),
                    EnableShift_16_8 = table.Column<bool>(type: "bit", nullable: false),
                    EnableShift_8_24 = table.Column<bool>(type: "bit", nullable: false),
                    EnableShift_8_8  = table.Column<bool>(type: "bit", nullable: false),
                    MinWorkingHours  = table.Column<int>(type: "int", nullable: false),
                    NobetPerDay      = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralSettings", x => x.Id);
                });

            // ── PublicHolidays ────────────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "PublicHolidays",
                columns: table => new
                {
                    Id          = table.Column<int>(type: "int", nullable: false)
                                       .Annotation("SqlServer:Identity", "1, 1"),
                    UserId      = table.Column<int>(type: "int", nullable: false),
                    Date        = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicHolidays", x => x.Id);
                });

            // ── Employees ─────────────────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id        = table.Column<int>(type: "int", nullable: false)
                                     .Annotation("SqlServer:Identity", "1, 1"),
                    UserId    = table.Column<int>(type: "int", nullable: false),
                    Name      = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title     = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive  = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_AppUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // ── LeaveRequests ─────────────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "LeaveRequests",
                columns: table => new
                {
                    Id         = table.Column<int>(type: "int", nullable: false)
                                      .Annotation("SqlServer:Identity", "1, 1"),
                    UserId     = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    LeaveType  = table.Column<int>(type: "int", nullable: false),
                    StartDate  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate    = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Year       = table.Column<int>(type: "int", nullable: false),
                    Month      = table.Column<int>(type: "int", nullable: false),
                    Notes      = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // ── MesaiciAssignments ────────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "MesaiciAssignments",
                columns: table => new
                {
                    Id         = table.Column<int>(type: "int", nullable: false)
                                      .Annotation("SqlServer:Identity", "1, 1"),
                    UserId     = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Year       = table.Column<int>(type: "int", nullable: false),
                    Month      = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MesaiciAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MesaiciAssignments_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // ── OvertimeAssignments ───────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "OvertimeAssignments",
                columns: table => new
                {
                    Id         = table.Column<int>(type: "int", nullable: false)
                                      .Annotation("SqlServer:Identity", "1, 1"),
                    UserId     = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Year       = table.Column<int>(type: "int", nullable: false),
                    Month      = table.Column<int>(type: "int", nullable: false),
                    Intensity  = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OvertimeAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OvertimeAssignments_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // ── WorkSchedules ─────────────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "WorkSchedules",
                columns: table => new
                {
                    Id         = table.Column<int>(type: "int", nullable: false)
                                      .Annotation("SqlServer:Identity", "1, 1"),
                    UserId     = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Date       = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShiftType  = table.Column<int>(type: "int", nullable: false),
                    Year       = table.Column<int>(type: "int", nullable: false),
                    Month      = table.Column<int>(type: "int", nullable: false),
                    Notes      = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkSchedules_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // ── Indexes ───────────────────────────────────────────────────────────
            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_Username",
                table: "AppUsers",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_UserId_Name",
                table: "Employees",
                columns: new[] { "UserId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_GeneralSettings_UserId",
                table: "GeneralSettings",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublicHolidays_UserId_Date",
                table: "PublicHolidays",
                columns: new[] { "UserId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_EmployeeId",
                table: "LeaveRequests",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_UserId_Year_Month",
                table: "LeaveRequests",
                columns: new[] { "UserId", "Year", "Month" });

            migrationBuilder.CreateIndex(
                name: "IX_MesaiciAssignments_UserId_EmployeeId_Year_Month",
                table: "MesaiciAssignments",
                columns: new[] { "UserId", "EmployeeId", "Year", "Month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeAssignments_UserId_EmployeeId_Year_Month",
                table: "OvertimeAssignments",
                columns: new[] { "UserId", "EmployeeId", "Year", "Month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkSchedules_UserId_EmployeeId_Date",
                table: "WorkSchedules",
                columns: new[] { "UserId", "EmployeeId", "Date" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "WorkSchedules");
            migrationBuilder.DropTable(name: "OvertimeAssignments");
            migrationBuilder.DropTable(name: "MesaiciAssignments");
            migrationBuilder.DropTable(name: "LeaveRequests");
            migrationBuilder.DropTable(name: "Employees");
            migrationBuilder.DropTable(name: "GeneralSettings");
            migrationBuilder.DropTable(name: "PublicHolidays");
            migrationBuilder.DropTable(name: "AppUsers");
        }
    }
}
