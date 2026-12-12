using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupermarketPOS.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FixSeededPasswordHashes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$dMfPh38huYRi/5qZkaxL2uh0WO1kCNS7072gdyS7zEsN6HGuYZphG");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$SALjIkZYpI3qmxKoSRIdKOReSLpA7Gc6NEMFz5SWp.0yDpG2H.29C");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$a0E0G5DnY5.N2.c3RNlw.u5c9v3l3J5Z7k4m5n6o7p8q9");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$a0E0G5DnY5.N2.c3RNlw.u5c9v3l3J5Z7k4m5n6o7p8q9");
        }
    }
}
