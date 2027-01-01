using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthRecordsManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddDoctorCaseNoteFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "VisitCost",
                table: "MedicalDocuments",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VisitType",
                table: "MedicalDocuments",
                type: "TEXT",
                maxLength: 80,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VisitCost",
                table: "MedicalDocuments");

            migrationBuilder.DropColumn(
                name: "VisitType",
                table: "MedicalDocuments");
        }
    }
}
