using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionMaintenance.Migrations
{
    /// <inheritdoc />
    public partial class AjouterServiceResponsable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Service",
                table: "Personnes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EquipementId",
                table: "Interventions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ResponsableMaintenanceId",
                table: "Interventions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TechnicienId",
                table: "Interventions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "LignesPieces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PieceDetacheeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantite = table.Column<int>(type: "INTEGER", nullable: false),
                    PrixUnitaireApplique = table.Column<decimal>(type: "TEXT", nullable: false),
                    InterventionId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LignesPieces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LignesPieces_Interventions_InterventionId",
                        column: x => x.InterventionId,
                        principalTable: "Interventions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LignesPieces_PiecesDetachees_PieceDetacheeId",
                        column: x => x.PieceDetacheeId,
                        principalTable: "PiecesDetachees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PiecesDetachees_Reference",
                table: "PiecesDetachees",
                column: "Reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Interventions_EquipementId",
                table: "Interventions",
                column: "EquipementId");

            migrationBuilder.CreateIndex(
                name: "IX_Interventions_ResponsableMaintenanceId",
                table: "Interventions",
                column: "ResponsableMaintenanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Interventions_TechnicienId",
                table: "Interventions",
                column: "TechnicienId");

            migrationBuilder.CreateIndex(
                name: "IX_LignesPieces_InterventionId",
                table: "LignesPieces",
                column: "InterventionId");

            migrationBuilder.CreateIndex(
                name: "IX_LignesPieces_PieceDetacheeId",
                table: "LignesPieces",
                column: "PieceDetacheeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Interventions_Equipements_EquipementId",
                table: "Interventions",
                column: "EquipementId",
                principalTable: "Equipements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Interventions_Personnes_ResponsableMaintenanceId",
                table: "Interventions",
                column: "ResponsableMaintenanceId",
                principalTable: "Personnes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Interventions_Personnes_TechnicienId",
                table: "Interventions",
                column: "TechnicienId",
                principalTable: "Personnes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Interventions_Equipements_EquipementId",
                table: "Interventions");

            migrationBuilder.DropForeignKey(
                name: "FK_Interventions_Personnes_ResponsableMaintenanceId",
                table: "Interventions");

            migrationBuilder.DropForeignKey(
                name: "FK_Interventions_Personnes_TechnicienId",
                table: "Interventions");

            migrationBuilder.DropTable(
                name: "LignesPieces");

            migrationBuilder.DropIndex(
                name: "IX_PiecesDetachees_Reference",
                table: "PiecesDetachees");

            migrationBuilder.DropIndex(
                name: "IX_Interventions_EquipementId",
                table: "Interventions");

            migrationBuilder.DropIndex(
                name: "IX_Interventions_ResponsableMaintenanceId",
                table: "Interventions");

            migrationBuilder.DropIndex(
                name: "IX_Interventions_TechnicienId",
                table: "Interventions");

            migrationBuilder.DropColumn(
                name: "Service",
                table: "Personnes");

            migrationBuilder.DropColumn(
                name: "EquipementId",
                table: "Interventions");

            migrationBuilder.DropColumn(
                name: "ResponsableMaintenanceId",
                table: "Interventions");

            migrationBuilder.DropColumn(
                name: "TechnicienId",
                table: "Interventions");
        }
    }
}
