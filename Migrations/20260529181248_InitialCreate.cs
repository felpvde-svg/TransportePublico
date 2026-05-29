using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransportePublico.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Buses",
                columns: table => new
                {
                    IdBus = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Placa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacidad = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdConductorActual = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buses", x => x.IdBus);
                });

            migrationBuilder.CreateTable(
                name: "Conductores",
                columns: table => new
                {
                    IdConductor = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumeroLicencia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdBusAsignado = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conductores", x => x.IdConductor);
                });

            migrationBuilder.CreateTable(
                name: "Fallas",
                columns: table => new
                {
                    IdFalla = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdBus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdConductor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gravedad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Resuelta = table.Column<bool>(type: "bit", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fallas", x => x.IdFalla);
                });

            migrationBuilder.CreateTable(
                name: "Rutas",
                columns: table => new
                {
                    IdRuta = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Origen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Destino = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Paradas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DistanciaKm = table.Column<double>(type: "float", nullable: false),
                    TiempoEstimadoMin = table.Column<int>(type: "int", nullable: false),
                    HorariosSalida = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rutas", x => x.IdRuta);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Buses");

            migrationBuilder.DropTable(
                name: "Conductores");

            migrationBuilder.DropTable(
                name: "Fallas");

            migrationBuilder.DropTable(
                name: "Rutas");
        }
    }
}
