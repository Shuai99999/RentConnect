using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentConnect.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBillRecurrenceFrequency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RecurrenceIntervalMonths",
                table: "SharedBills",
                newName: "RecurrenceFrequency");

            migrationBuilder.Sql(
                """
                UPDATE [SharedBills]
                SET [RecurrenceFrequency] = CASE [RecurrenceFrequency]
                    WHEN 1 THEN 2
                    WHEN 3 THEN 3
                    WHEN 12 THEN 4
                    ELSE NULL
                END
                WHERE [RecurrenceFrequency] IS NOT NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE [SharedBills]
                SET [RecurrenceFrequency] = CASE [RecurrenceFrequency]
                    WHEN 2 THEN 1
                    WHEN 3 THEN 3
                    WHEN 4 THEN 12
                    ELSE NULL
                END
                WHERE [RecurrenceFrequency] IS NOT NULL;
                """);

            migrationBuilder.RenameColumn(
                name: "RecurrenceFrequency",
                table: "SharedBills",
                newName: "RecurrenceIntervalMonths");
        }
    }
}
