using System;
using System.Collections.Generic;
using AppForSEII.API.Models;
using Xunit;

namespace AppForSEII.UT.InscribirCompeticionModels_test
{
    public class InscribirCompeticionModels_test
    {
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public void TipoDeporte_DefaultConstructorAndProperties_WorkCorrectly()
        {
            var competiciones = new List<Competicion>();
            var clasesDeportivas = new List<ClaseDeportiva>();
            var materiales = new List<Material>();

            var tipoDeporte = new TipoDeporte
            {
                Id = 1,
                Nombre = "Running",
                NombreTipoDeporte = "Carrera a pie",
                Descripcion = "Pruebas de atletismo",
                Competiciones = competiciones,
                ClasesDeportivas = clasesDeportivas,
                Material = materiales
            };

            Assert.Equal(1, tipoDeporte.Id);
            Assert.Equal("Running", tipoDeporte.Nombre);
            Assert.Equal("Carrera a pie", tipoDeporte.NombreTipoDeporte);
            Assert.Equal("Pruebas de atletismo", tipoDeporte.Descripcion);
            Assert.Same(competiciones, tipoDeporte.Competiciones);
            Assert.Same(clasesDeportivas, tipoDeporte.ClasesDeportivas);
            Assert.Same(materiales, tipoDeporte.Material);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public void Competicion_DefaultConstructorAndNavigation_WorkCorrectly()
        {
            var tipoDeporte = new TipoDeporte("Running", "Carrera a pie", "Pruebas de running");
            var fecha = new DateTime(2026, 6, 15, 10, 0, 0);
            var inscritas = new List<CompeticionInscrita>();

            var competicion = new Competicion
            {
                Id = 10,
                Nombre = "Media Maratón",
                Lugar = "Albacete",
                Fecha = fecha,
                Plazas = 50,
                Precio = 25.5m,
                TipoDeporteId = 1,
                TipoDeporte = tipoDeporte,
                CompeticionesInscritas = inscritas
            };

            Assert.Equal(10, competicion.Id);
            Assert.Equal("Media Maratón", competicion.Nombre);
            Assert.Equal("Albacete", competicion.Lugar);
            Assert.Equal(fecha, competicion.Fecha);
            Assert.Equal(50, competicion.Plazas);
            Assert.Equal(25.5m, competicion.Precio);
            Assert.Equal(1, competicion.TipoDeporteId);
            Assert.Same(tipoDeporte, competicion.TipoDeporte);
            Assert.Same(inscritas, competicion.CompeticionesInscritas);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public void CompeticionInscrita_DefaultConstructorAndNavigation_WorkCorrectly()
        {
            var inscripcion = new Inscripcion();
            var competicion = new Competicion();

            var competicionInscrita = new CompeticionInscrita
            {
                Id = 5,
                CompeticionId = 10,
                InscripcionId = 20,
                ProblemasFisicos = "Lesión leve en tobillo",
                Inscripcion = inscripcion,
                Competicion = competicion
            };

            Assert.Equal(5, competicionInscrita.Id);
            Assert.Equal(10, competicionInscrita.CompeticionId);
            Assert.Equal(20, competicionInscrita.InscripcionId);
            Assert.Equal("Lesión leve en tobillo", competicionInscrita.ProblemasFisicos);
            Assert.Same(inscripcion, competicionInscrita.Inscripcion);
            Assert.Same(competicion, competicionInscrita.Competicion);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public void Inscripcion_DefaultConstructorAndProperties_WorkCorrectly()
        {
            var fecha = new DateTime(2026, 5, 10, 12, 30, 0);
            var cliente = new ApplicationUser();
            var competicionesInscritas = new List<CompeticionInscrita>();
            var clasesInscritas = new List<ClaseInscrita>();

            var inscripcion = new Inscripcion
            {
                Id = 3,
                NombreUsuario = "Ana",
                ApellidosUsuario = "García López",
                DNI = "12345678A",
                Telefono = "600123456",
                FechaInscripcion = fecha,
                MetodoPago = MetodoPago.Bizum,
                PrecioTotal = 30.0m,
                DatosPago = "600123456",
                Cliente = cliente,
                CompeticionesInscritas = competicionesInscritas,
                ClasesInscritas = clasesInscritas
            };

            Assert.Equal(3, inscripcion.Id);
            Assert.Equal("Ana", inscripcion.NombreUsuario);
            Assert.Equal("García López", inscripcion.ApellidosUsuario);
            Assert.Equal("12345678A", inscripcion.DNI);
            Assert.Equal("600123456", inscripcion.Telefono);
            Assert.Equal(fecha, inscripcion.FechaInscripcion);
            Assert.Equal(MetodoPago.Bizum, inscripcion.MetodoPago);
            Assert.Equal(30.0m, inscripcion.PrecioTotal);
            Assert.Equal("600123456", inscripcion.DatosPago);
            Assert.Same(cliente, inscripcion.Cliente);
            Assert.Same(competicionesInscritas, inscripcion.CompeticionesInscritas);
            Assert.Same(clasesInscritas, inscripcion.ClasesInscritas);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public void ApplicationUser_ParameterizedConstructorAndInscripciones_WorkCorrectly()
        {
            var inscripciones = new List<Inscripcion>();

            var user = new ApplicationUser(
                "user-100",
                "Carlos",
                "Ruiz Díaz",
                "carlos@uclm.es",
                "87654321B",
                28,
                "Hombre")
            {
                PhoneNumber = "611222333",
                Inscripciones = inscripciones
            };

            Assert.Equal("user-100", user.Id);
            Assert.Equal("Carlos", user.Name);
            Assert.Equal("Ruiz Díaz", user.Surname);
            Assert.Equal("carlos@uclm.es", user.UserName);
            Assert.Equal("carlos@uclm.es", user.Email);
            Assert.Equal("87654321B", user.DNI);
            Assert.Equal(28, user.Age);
            Assert.Equal("Hombre", user.Sex);
            Assert.Equal("611222333", user.PhoneNumber);
            Assert.Same(inscripciones, user.Inscripciones);
        }
    }
}
