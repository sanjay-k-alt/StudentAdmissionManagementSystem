using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentAdmissionManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class SyncAdmissionSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Students",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "Students",
                type: "varchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "State",
                table: "Students",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "ApplicationDocuments",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentType",
                table: "ApplicationDocuments",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "FileSize",
                table: "ApplicationDocuments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "OriginalFileName",
                table: "ApplicationDocuments",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StoredFileName",
                table: "ApplicationDocuments",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AcademicQualification",
                table: "AdmissionApplications",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BoardName",
                table: "AdmissionApplications",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Percentage",
                table: "AdmissionApplications",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousSchool",
                table: "AdmissionApplications",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "State",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "ApplicationDocuments");

            migrationBuilder.DropColumn(
                name: "DocumentType",
                table: "ApplicationDocuments");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "ApplicationDocuments");

            migrationBuilder.DropColumn(
                name: "OriginalFileName",
                table: "ApplicationDocuments");

            migrationBuilder.DropColumn(
                name: "StoredFileName",
                table: "ApplicationDocuments");

            migrationBuilder.DropColumn(
                name: "AcademicQualification",
                table: "AdmissionApplications");

            migrationBuilder.DropColumn(
                name: "BoardName",
                table: "AdmissionApplications");

            migrationBuilder.DropColumn(
                name: "Percentage",
                table: "AdmissionApplications");

            migrationBuilder.DropColumn(
                name: "PreviousSchool",
                table: "AdmissionApplications");
        }
    }
}
