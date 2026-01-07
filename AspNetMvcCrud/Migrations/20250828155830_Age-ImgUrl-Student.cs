using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetMvcCrud.Migrations
{
    /// <inheritdoc />
    public partial class AgeImgUrlStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "age",
                table: "Students",
                newName: "Age");

            migrationBuilder.RenameColumn(
                name: "EmgUrl",
                table: "Students",
                newName: "ImgUrl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Age",
                table: "Students",
                newName: "age");

            migrationBuilder.RenameColumn(
                name: "ImgUrl",
                table: "Students",
                newName: "EmgUrl");
        }
    }
}
