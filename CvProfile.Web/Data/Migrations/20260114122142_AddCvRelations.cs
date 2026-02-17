using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CvProfile.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCvRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CvProfileId",
                table: "Skills",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CvProfileId",
                table: "Projects",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CvProfile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                    Summary = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CvProfile", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Skills_CvProfileId",
                table: "Skills",
                column: "CvProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_CvProfileId",
                table: "Projects",
                column: "CvProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_CvProfile_CvProfileId",
                table: "Projects",
                column: "CvProfileId",
                principalTable: "CvProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Skills_CvProfile_CvProfileId",
                table: "Skills",
                column: "CvProfileId",
                principalTable: "CvProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_CvProfile_CvProfileId",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Skills_CvProfile_CvProfileId",
                table: "Skills");

            migrationBuilder.DropTable(
                name: "CvProfile");

            migrationBuilder.DropIndex(
                name: "IX_Skills_CvProfileId",
                table: "Skills");

            migrationBuilder.DropIndex(
                name: "IX_Projects_CvProfileId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CvProfileId",
                table: "Skills");

            migrationBuilder.DropColumn(
                name: "CvProfileId",
                table: "Projects");
        }
    }
}
