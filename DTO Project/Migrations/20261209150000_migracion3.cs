using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DTO_Project.Migrations
{
    /// <inheritdoc />
    public partial class migracion3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxHp",
                table: "Characters",
                type: "INTEGER",
                nullable: true);

            // Los jugadores que ya existian conservan su vida actual como vida maxima
            migrationBuilder.Sql("UPDATE Characters SET MaxHp = Hp WHERE CharType = 'Player'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxHp",
                table: "Characters");
        }
    }
}
