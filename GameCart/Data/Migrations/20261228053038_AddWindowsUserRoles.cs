using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameCart.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddWindowsUserRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WindowsUserRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WindowsUsername = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WindowsUserRoles", x => x.Id);
                    table.CheckConstraint("CK_WindowsUserRoles_Role", "[Role] IN ('Admin', 'Customer')");
                });

            migrationBuilder.CreateIndex(
                name: "IX_WindowsUserRoles_WindowsUsername",
                table: "WindowsUserRoles",
                column: "WindowsUsername",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WindowsUserRoles");
        }
    }
}
