using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Brud_Application.Server.Migrations
{
    /// <inheritdoc />
    public partial class editedtheaccountentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActivationToken",
                table: "Accounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Otp",
                table: "Accounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "OtpExpiration",
                table: "Accounts",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivationToken",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "Otp",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "OtpExpiration",
                table: "Accounts");
        }
    }
}
