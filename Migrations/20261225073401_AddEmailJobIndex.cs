using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmailJobService.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailJobIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_EmailJobs_Status",
                table: "EmailJobs",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmailJobs_Status",
                table: "EmailJobs");
        }
    }
}
