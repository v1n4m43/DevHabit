using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevHabit.Api.Migrations.Application
{
    /// <inheritdoc />
    public partial class FixMilestone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
#pragma warning disable CA1062 // Validate arguments of public methods
            migrationBuilder.DropColumn(
                name: "milestone_description",
                schema: "dev_habit",
                table: "habits");
#pragma warning restore CA1062 // Validate arguments of public methods

            migrationBuilder.AlterColumn<int>(
                name: "milestone_current",
                schema: "dev_habit",
                table: "habits",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
#pragma warning disable CA1062 // Validate arguments of public methods
            migrationBuilder.AlterColumn<string>(
                name: "milestone_current",
                schema: "dev_habit",
                table: "habits",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
#pragma warning restore CA1062 // Validate arguments of public methods

            migrationBuilder.AddColumn<int>(
                name: "milestone_description",
                schema: "dev_habit",
                table: "habits",
                type: "integer",
                nullable: true);
        }
    }
}
