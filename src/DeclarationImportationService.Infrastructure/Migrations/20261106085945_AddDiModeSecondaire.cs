using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDiModeSecondaire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Multimodal",
                table: "Dossiers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("EXEC(N'UPDATE [Dossiers] SET [Multimodal] = 1 WHERE UPPER(LTRIM(RTRIM([ModeDeTransport]))) = ''MM''');");

            migrationBuilder.CreateTable(
                name: "DiModeSecondaire",
                columns: table => new
                {
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodeModeTransport = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiModeSecondaire", x => x.DossierId);
                    table.ForeignKey(
                        name: "FK_DiModeSecondaire_Dossiers_DossierId",
                        column: x => x.DossierId,
                        principalTable: "Dossiers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DiModeSecondaire_ModeDeTransports_CodeModeTransport",
                        column: x => x.CodeModeTransport,
                        principalTable: "ModeDeTransports",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DiModeSecondaire_CodeModeTransport",
                table: "DiModeSecondaire",
                column: "CodeModeTransport");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiModeSecondaire");

            migrationBuilder.DropColumn(
                name: "Multimodal",
                table: "Dossiers");
        }
    }
}
