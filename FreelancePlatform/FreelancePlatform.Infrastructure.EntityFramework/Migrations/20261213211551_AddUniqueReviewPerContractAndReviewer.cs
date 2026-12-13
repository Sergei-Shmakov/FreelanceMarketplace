using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreelancePlatform.Infrastructure.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueReviewPerContractAndReviewer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reviews_ContractId",
                table: "Reviews");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ContractId_ReviewerId",
                table: "Reviews",
                columns: new[] { "ContractId", "ReviewerId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reviews_ContractId_ReviewerId",
                table: "Reviews");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ContractId",
                table: "Reviews",
                column: "ContractId");
        }
    }
}