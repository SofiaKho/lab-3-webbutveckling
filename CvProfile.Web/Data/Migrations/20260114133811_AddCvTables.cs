using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CvProfile.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCvTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_CvProfile_CvProfileId",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Skills_CvProfile_CvProfileId",
                table: "Skills");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Projects",
                table: "Projects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CvProfile",
                table: "CvProfile");

            migrationBuilder.DropColumn(
                name: "SkillLevel",
                table: "Skills");

            migrationBuilder.RenameTable(
                name: "Projects",
                newName: "ProjectItems");

            migrationBuilder.RenameTable(
                name: "CvProfile",
                newName: "CvProfiles");

            migrationBuilder.RenameColumn(
                name: "YearsExperience",
                table: "Skills",
                newName: "Level");

            migrationBuilder.RenameIndex(
                name: "IX_Projects_CvProfileId",
                table: "ProjectItems",
                newName: "IX_ProjectItems_CvProfileId");

            migrationBuilder.AlterColumn<int>(
                name: "CvProfileId",
                table: "Skills",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "CvProfileId",
                table: "ProjectItems",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "CvProfiles",
                type: "TEXT",
                maxLength: 80,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 120,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Summary",
                table: "CvProfiles",
                type: "TEXT",
                maxLength: 600,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProjectItems",
                table: "ProjectItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CvProfiles",
                table: "CvProfiles",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectItems_CvProfiles_CvProfileId",
                table: "ProjectItems",
                column: "CvProfileId",
                principalTable: "CvProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Skills_CvProfiles_CvProfileId",
                table: "Skills",
                column: "CvProfileId",
                principalTable: "CvProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectItems_CvProfiles_CvProfileId",
                table: "ProjectItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Skills_CvProfiles_CvProfileId",
                table: "Skills");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProjectItems",
                table: "ProjectItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CvProfiles",
                table: "CvProfiles");

            migrationBuilder.RenameTable(
                name: "ProjectItems",
                newName: "Projects");

            migrationBuilder.RenameTable(
                name: "CvProfiles",
                newName: "CvProfile");

            migrationBuilder.RenameColumn(
                name: "Level",
                table: "Skills",
                newName: "YearsExperience");

            migrationBuilder.RenameIndex(
                name: "IX_ProjectItems_CvProfileId",
                table: "Projects",
                newName: "IX_Projects_CvProfileId");

            migrationBuilder.AlterColumn<int>(
                name: "CvProfileId",
                table: "Skills",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SkillLevel",
                table: "Skills",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "CvProfileId",
                table: "Projects",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "CvProfile",
                type: "TEXT",
                maxLength: 120,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "Summary",
                table: "CvProfile",
                type: "TEXT",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 600);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Projects",
                table: "Projects",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CvProfile",
                table: "CvProfile",
                column: "Id");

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
    }
}
