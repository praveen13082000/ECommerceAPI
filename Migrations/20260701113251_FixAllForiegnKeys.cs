using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcommerceApi.Migrations
{
    /// <inheritdoc />
    public partial class FixAllForiegnKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_order_users_UsersId",
                table: "order");

            migrationBuilder.DropIndex(
                name: "IX_order_UsersId",
                table: "order");

            migrationBuilder.DropColumn(
                name: "UsersId",
                table: "order");

            migrationBuilder.CreateIndex(
                name: "IX_order_Userid",
                table: "order",
                column: "Userid");

            migrationBuilder.AddForeignKey(
                name: "FK_order_users_Userid",
                table: "order",
                column: "Userid",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_order_users_Userid",
                table: "order");

            migrationBuilder.DropIndex(
                name: "IX_order_Userid",
                table: "order");

            migrationBuilder.AddColumn<int>(
                name: "UsersId",
                table: "order",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_order_UsersId",
                table: "order",
                column: "UsersId");

            migrationBuilder.AddForeignKey(
                name: "FK_order_users_UsersId",
                table: "order",
                column: "UsersId",
                principalTable: "users",
                principalColumn: "Id");
        }
    }
}
