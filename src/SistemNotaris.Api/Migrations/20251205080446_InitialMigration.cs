using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemNotaris.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Nik = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Nama = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Alamat = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NoTelfon = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NoRekening = table.Column<string>(type: "text", nullable: true),
                    NamaBank = table.Column<string>(type: "text", nullable: true),
                    Id = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Nik);
                });

            migrationBuilder.CreateTable(
                name: "Karyawan",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nama = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    NoTelepon = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Record = table.Column<int>(type: "integer", nullable: false),
                    IsOnline = table.Column<bool>(type: "boolean", nullable: false),
                    LastOnline = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Karyawan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Akta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JenisAkta = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Nik = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    ClientNik = table.Column<string>(type: "character varying(16)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Akta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Akta_Clients_ClientNik",
                        column: x => x.ClientNik,
                        principalTable: "Clients",
                        principalColumn: "Nik",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AktaFiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    filePath = table.Column<string>(type: "text", nullable: false),
                    AktaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AktaFiles", x => x.id);
                    table.ForeignKey(
                        name: "FK_AktaFiles_Akta_AktaId",
                        column: x => x.AktaId,
                        principalTable: "Akta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrackingAkta",
                columns: table => new
                {
                    AktaId = table.Column<Guid>(type: "uuid", nullable: false),
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    KaryawanId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    TugasSekarang = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FinishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackingAkta", x => x.AktaId);
                    table.ForeignKey(
                        name: "FK_TrackingAkta_Akta_AktaId",
                        column: x => x.AktaId,
                        principalTable: "Akta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrackingAkta_Karyawan_KaryawanId",
                        column: x => x.KaryawanId,
                        principalTable: "Karyawan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrackingAktaUpdates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TrackingAktaId = table.Column<Guid>(type: "uuid", nullable: false),
                    DeskripsiPengerjaan = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    KaryawanId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackingAktaUpdates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrackingAktaUpdates_Karyawan_KaryawanId",
                        column: x => x.KaryawanId,
                        principalTable: "Karyawan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrackingAktaUpdates_TrackingAkta_TrackingAktaId",
                        column: x => x.TrackingAktaId,
                        principalTable: "TrackingAkta",
                        principalColumn: "AktaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Akta_ClientNik",
                table: "Akta",
                column: "ClientNik");

            migrationBuilder.CreateIndex(
                name: "IX_AktaFiles_AktaId",
                table: "AktaFiles",
                column: "AktaId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackingAkta_KaryawanId",
                table: "TrackingAkta",
                column: "KaryawanId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackingAktaUpdates_KaryawanId",
                table: "TrackingAktaUpdates",
                column: "KaryawanId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackingAktaUpdates_TrackingAktaId",
                table: "TrackingAktaUpdates",
                column: "TrackingAktaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AktaFiles");

            migrationBuilder.DropTable(
                name: "TrackingAktaUpdates");

            migrationBuilder.DropTable(
                name: "TrackingAkta");

            migrationBuilder.DropTable(
                name: "Akta");

            migrationBuilder.DropTable(
                name: "Karyawan");

            migrationBuilder.DropTable(
                name: "Clients");
        }
    }
}
