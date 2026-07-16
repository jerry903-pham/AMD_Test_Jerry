using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CleanArchitect.Infrastructure.Migrations.EBikeShop
{
    /// <inheritdoc />
    public partial class PollQuestionSupportFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "QuestionId",
                table: "PollVotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "QuestionOptionId",
                table: "PollVotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "StartsAt",
                table: "Polls",
                type: "datetimeoffset",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "EndsAt",
                table: "Polls",
                type: "datetimeoffset",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");

            migrationBuilder.CreateTable(
                name: "PollQuestion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PollId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Prompt = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    AllowMultipleChoice = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PollQuestion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PollQuestion_Polls_PollId",
                        column: x => x.PollId,
                        principalTable: "Polls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PollQuestionOption",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PollQuestionOption", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PollQuestionOption_PollQuestion_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "PollQuestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PollVotes_QuestionId",
                table: "PollVotes",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_PollVotes_QuestionOptionId",
                table: "PollVotes",
                column: "QuestionOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_PollQuestion_PollId",
                table: "PollQuestion",
                column: "PollId");

            migrationBuilder.CreateIndex(
                name: "IX_PollQuestionOption_QuestionId",
                table: "PollQuestionOption",
                column: "QuestionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PollVotes_PollQuestionOption_QuestionOptionId",
                table: "PollVotes",
                column: "QuestionOptionId",
                principalTable: "PollQuestionOption",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PollVotes_PollQuestion_QuestionId",
                table: "PollVotes",
                column: "QuestionId",
                principalTable: "PollQuestion",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PollVotes_PollQuestionOption_QuestionOptionId",
                table: "PollVotes");

            migrationBuilder.DropForeignKey(
                name: "FK_PollVotes_PollQuestion_QuestionId",
                table: "PollVotes");

            migrationBuilder.DropTable(
                name: "PollQuestionOption");

            migrationBuilder.DropTable(
                name: "PollQuestion");

            migrationBuilder.DropIndex(
                name: "IX_PollVotes_QuestionId",
                table: "PollVotes");

            migrationBuilder.DropIndex(
                name: "IX_PollVotes_QuestionOptionId",
                table: "PollVotes");

            migrationBuilder.DropColumn(
                name: "QuestionId",
                table: "PollVotes");

            migrationBuilder.DropColumn(
                name: "QuestionOptionId",
                table: "PollVotes");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "StartsAt",
                table: "Polls",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "EndsAt",
                table: "Polls",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);
        }
    }
}
