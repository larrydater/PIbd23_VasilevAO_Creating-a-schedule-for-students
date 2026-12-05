using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Creating_a_schedule_for_students.Migrations
{
    public partial class AddCreatedAtToLessonsAndCurriculumPlans : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Lessons",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "CurriculumPlans",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "CreatedAt", table: "Lessons");
            migrationBuilder.DropColumn(name: "CreatedAt", table: "CurriculumPlans");
        }
    }
}
