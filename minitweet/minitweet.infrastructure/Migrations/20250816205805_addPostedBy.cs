using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace minitweet.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addPostedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "postedBy",
                table: "Posts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "postedBy",
                table: "Posts");
        }
    }
}
