using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechMoveWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddOnHoldToContractStatusConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Contract_Status",
                table: "Contracts");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Contract_Status",
                table: "Contracts",
                sql: "[Status] IN ('Draft', 'Active', 'Expired', 'On Hold')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Contract_Status",
                table: "Contracts");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Contract_Status",
                table: "Contracts",
                sql: "[Status] IN ('Draft', 'Active', 'Expired')");
        }
    }
}
