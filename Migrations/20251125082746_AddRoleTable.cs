using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PR12.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "Peoples",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<int>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });


            migrationBuilder.InsertData(
table: "Roles",
columns: new[] { "Id", "RoleName" },
values: new object[] { 1, "2" }
);

            migrationBuilder.CreateIndex(
                name: "IX_Peoples_RoleId",
                table: "Peoples",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Peoples_Roles_RoleId",
                table: "Peoples",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Peoples_Roles_RoleId",
                table: "Peoples");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Peoples_RoleId",
                table: "Peoples");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Peoples");
        }
    }
}
