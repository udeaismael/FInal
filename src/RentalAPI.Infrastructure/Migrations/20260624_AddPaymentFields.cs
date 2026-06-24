using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentalAPI.Infrastructure.Migrations
{
    public partial class AddPaymentFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "Reservations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "FullCard");

            migrationBuilder.AddColumn<decimal>(
                name: "AmountPaid",
                table: "Reservations",
                type: "numeric(12,2)",
                precision: 12, scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountPending",
                table: "Reservations",
                type: "numeric(12,2)",
                precision: 12, scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RefundAmount",
                table: "Reservations",
                type: "numeric(12,2)",
                precision: 12, scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PaymentStatus",
                table: "Reservations",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Pending");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "PaymentMethod",  table: "Reservations");
            migrationBuilder.DropColumn(name: "AmountPaid",     table: "Reservations");
            migrationBuilder.DropColumn(name: "AmountPending",  table: "Reservations");
            migrationBuilder.DropColumn(name: "RefundAmount",   table: "Reservations");
            migrationBuilder.DropColumn(name: "PaymentStatus",  table: "Reservations");
        }
    }
}
