using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEstimatedPrintTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeSpan>(
                name: "EstimatedPrintTime",
                table: "PrintJobs",
                type: "interval",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstimatedPrintTime",
                table: "PrintJobs");
        }
    }
}
