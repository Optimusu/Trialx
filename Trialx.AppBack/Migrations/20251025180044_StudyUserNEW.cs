using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Trialx.AppBack.Migrations
{
    /// <inheritdoc />
    public partial class StudyUserNEW : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudyUsers",
                columns: table => new
                {
                    StudyUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    StudyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CorporationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyUsers", x => x.StudyUserId);
                    table.ForeignKey(
                        name: "FK_StudyUsers_Corporations_CorporationId",
                        column: x => x.CorporationId,
                        principalTable: "Corporations",
                        principalColumn: "CorporationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudyUsers_Studies_StudyId",
                        column: x => x.StudyId,
                        principalTable: "Studies",
                        principalColumn: "StudyId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudyUsers_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudyUsers_CorporationId",
                table: "StudyUsers",
                column: "CorporationId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyUsers_StudyId",
                table: "StudyUsers",
                column: "StudyId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyUsers_StudyUserId",
                table: "StudyUsers",
                column: "StudyUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudyUsers_UsuarioId_StudyId_CorporationId",
                table: "StudyUsers",
                columns: new[] { "UsuarioId", "StudyId", "CorporationId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudyUsers");
        }
    }
}
