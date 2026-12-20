using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Taneiro.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryAndStudySettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "StudySets",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DefaultQuestionCount",
                table: "StudySets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<int>(
                name: "QuestionOrder",
                table: "StudySets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TimeLimitSeconds",
                table: "StudySets",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsSystem = table.Column<bool>(type: "INTEGER", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudySets_CategoryId",
                table: "StudySets",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_NormalizedName",
                table: "Categories",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_StudySets_Categories_CategoryId",
                table: "StudySets",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudySets_Categories_CategoryId",
                table: "StudySets");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_StudySets_CategoryId",
                table: "StudySets");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "StudySets");

            migrationBuilder.DropColumn(
                name: "DefaultQuestionCount",
                table: "StudySets");

            migrationBuilder.DropColumn(
                name: "QuestionOrder",
                table: "StudySets");

            migrationBuilder.DropColumn(
                name: "TimeLimitSeconds",
                table: "StudySets");
        }
    }
}

