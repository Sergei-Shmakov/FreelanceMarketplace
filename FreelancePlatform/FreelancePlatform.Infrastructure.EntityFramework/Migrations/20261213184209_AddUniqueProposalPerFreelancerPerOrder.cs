using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreelancePlatform.Infrastructure.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueProposalPerFreelancerPerOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Proposals_OrderId",
                table: "Proposals");

            migrationBuilder.CreateIndex(
                name: "IX_Proposals_OrderId_FreelancerId",
                table: "Proposals",
                columns: new[] { "OrderId", "FreelancerId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Proposals_OrderId_FreelancerId",
                table: "Proposals");

            migrationBuilder.CreateIndex(
                name: "IX_Proposals_OrderId",
                table: "Proposals",
                column: "OrderId");
        }
    }
}