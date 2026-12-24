using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RozetkaClone.Modules.Favorites.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialFavorites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "favorites");

            migrationBuilder.CreateTable(
                name: "favorite_lists",
                schema: "favorites",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_favorite_lists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "favorite_items",
                schema: "favorites",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FavoriteListId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    AddedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_favorite_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_favorite_items_favorite_lists_FavoriteListId",
                        column: x => x.FavoriteListId,
                        principalSchema: "favorites",
                        principalTable: "favorite_lists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_favorite_items_FavoriteListId_ProductId",
                schema: "favorites",
                table: "favorite_items",
                columns: new[] { "FavoriteListId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_favorite_lists_UserId",
                schema: "favorites",
                table: "favorite_lists",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "favorite_items",
                schema: "favorites");

            migrationBuilder.DropTable(
                name: "favorite_lists",
                schema: "favorites");
        }
    }
}
