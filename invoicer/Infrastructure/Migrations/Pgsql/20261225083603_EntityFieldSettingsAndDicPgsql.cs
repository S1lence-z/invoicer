using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations.Pgsql
{
    /// <inheritdoc />
    public partial class EntityFieldSettingsAndDicPgsql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Dic",
                table: "Entity",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "EntityFieldSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsClient = table.Column<bool>(type: "boolean", nullable: false),
                    EmailRequired = table.Column<bool>(type: "boolean", nullable: false),
                    PhoneRequired = table.Column<bool>(type: "boolean", nullable: false),
                    BankAccountRequired = table.Column<bool>(type: "boolean", nullable: false),
                    DicRequired = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityFieldSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "EntityFieldSettings",
                columns: new[] { "Id", "BankAccountRequired", "DicRequired", "EmailRequired", "IsClient", "PhoneRequired" },
                values: new object[,]
                {
                    { 1, false, false, false, true, false },
                    { 2, true, false, true, false, true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntityFieldSettings_IsClient",
                table: "EntityFieldSettings",
                column: "IsClient",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EntityFieldSettings");

            migrationBuilder.DropColumn(
                name: "Dic",
                table: "Entity");
        }
    }
}
