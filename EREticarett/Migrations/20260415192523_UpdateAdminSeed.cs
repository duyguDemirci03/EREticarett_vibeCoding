using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EREticarett.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEG7v/Xslv6RxGtfich2iLBP4rx5UH4FOk1ZT4nd/QFGf8xfou/S0iA6MlCty6u4a8Q==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFVufi8U+JROEiMkaF5m+DRzDx4K62GrjDhMgubchmhJVpTKaHf+M/huEF7KSBeeiw==");
        }
    }
}
