using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DB.Migrations
{
    public partial class addmunicipalitietoprofileuser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MunicipalitieId",
                table: "UserProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_MunicipalitieId",
                table: "UserProfiles",
                column: "MunicipalitieId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfiles_Municipalitie_MunicipalitieId",
                table: "UserProfiles",
                column: "MunicipalitieId",
                principalTable: "Municipalitie",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProfiles_Municipalitie_MunicipalitieId",
                table: "UserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_UserProfiles_MunicipalitieId",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "MunicipalitieId",
                table: "UserProfiles");
        }
    }
}
