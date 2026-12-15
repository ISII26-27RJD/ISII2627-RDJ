using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.Shared.ClassDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForSEII.UT.ClaseDeportivaParaInscribirse_test
{
    // pruebas unitarias del GET de las clases para inscribirse (el select)
    // usan una base de datos sqlite en memoria, asi no se toca la de verdad
    public class GetClasesDeportivasParaInscribirse_test : AppForSEII4SqliteUT
    {
        // 1. DATOS DE LAS PRUEBAS
        // los datos que se repiten en muchas pruebas se declaran aqui arriba

        // la usuaria que se inscribe
        private const string _userName = "elena.navarro@uclm.es";
        private const string _customerNameSurname = "Elena Navarro";
        private const string _dni = "12345678A";
        private const string _telefono = "600123456";
        private const string _datosPago = "**** **** **** 1234";

        // los tipos de deporte
        private const string _deporte1Nombre = "Tenis";
        private const string _deporte2Nombre = "Natacion";

        // las 4 clases
        private const string _clase1Nombre = "Tenis Iniciacion";
        private const string _clase2Nombre = "Tenis Avanzado";
        private const string _clase3Nombre = "Natacion Infantil";
        private const string _clase4Nombre = "Natacion Sin Plazas";

        // 2. CONSTRUCTOR (se ejecuta antes de cada prueba)
        // mete en la base de datos lo que necesitan las pruebas
        public GetClasesDeportivasParaInscribirse_test()
        {
            // los tipos de deporte
            var tiposDeporte = new List<TipoDeporte>()
            {
                new TipoDeporte(_deporte1Nombre, "Deporte de " + _deporte1Nombre),
                new TipoDeporte(_deporte2Nombre, "Deporte de " + _deporte2Nombre)
            };
            _context.AddRange(tiposDeporte);
            _context.SaveChanges();

            // 4 clases: la 1 tiene 1 plaza (se queda sin ninguna con la inscripcion de abajo),
            // la 2 y la 3 tienen plazas y la 4 no tiene ninguna
            var clases = new List<ClaseDeportiva>()
            {
                new ClaseDeportiva(_clase1Nombre, DateTime.Today.AddDays(2), "Carlos Garcia", "Iniciacion", 1, 15.0m, tiposDeporte[0].Id, "Pista 1"),
                new ClaseDeportiva(_clase2Nombre, DateTime.Today.AddDays(3), "Carlos Garcia", "Avanzado", 10, 20.0m, tiposDeporte[0].Id, "Pista 1"),
                new ClaseDeportiva(_clase3Nombre, DateTime.Today.AddDays(4), "Ana Lopez", "Infantil", 15, 12.0m, tiposDeporte[1].Id, "Piscina"),
                new ClaseDeportiva(_clase4Nombre, DateTime.Today.AddDays(3), "Ana Lopez", "General", 0, 10.0m, tiposDeporte[1].Id, "Piscina")
            };
            _context.AddRange(clases);
            _context.SaveChanges();

            // el usuario que se inscribe
            ApplicationUser user = new ApplicationUser("1", "Elena", "Navarro Martinez", _userName, _dni, 30, "Femenino");
            _context.Add(user);
            _context.SaveChanges();

            // una inscripcion que ya esta hecha en la clase 1
            var inscripcion = new Inscripcion(_userName, _customerNameSurname, _dni, _telefono, DateTime.Today, MetodoPago.Tarjeta, 15.0m, _datosPago);
            inscripcion.Cliente = user;
            inscripcion.ClasesInscritas = new List<ClaseInscrita>
            {
                new ClaseInscrita(clases[0].Id, 0, 1, 15.0m, "Mi clase favorita")
            };

            // le quito la plaza a la clase 1 como haria el POST
            clases[0].PlazasDisponibles -= 1;

            _context.Add(inscripcion);
            _context.SaveChanges();
        }

        // 3. CASOS DEL GET DE LAS CLASES
        // casos para el Theory: los filtros que se le pasan y las clases que tienen que salir
        public static IEnumerable<object?[]> TestCasesFor_GetClasesDeportivasParaInscribirse_OK()
        {
            // como tienen que salir las clases (la 1 y la 4 no salen porque no tienen plazas)
            var claseDTOs = new List<ClaseDeportivaParaInscribirseDTO>()
            {
                new ClaseDeportivaParaInscribirseDTO(1, _clase1Nombre, _deporte1Nombre, "Carlos Garcia", "Iniciacion", DateTime.Today.AddDays(2), "Pista 1", 0, 15.0m),
                new ClaseDeportivaParaInscribirseDTO(2, _clase2Nombre, _deporte1Nombre, "Carlos Garcia", "Avanzado", DateTime.Today.AddDays(3), "Pista 1", 10, 20.0m),
                new ClaseDeportivaParaInscribirseDTO(3, _clase3Nombre, _deporte2Nombre, "Ana Lopez", "Infantil", DateTime.Today.AddDays(4), "Piscina", 15, 12.0m)
            };

            // sin filtros: salen la 2 y la 3
            var clasesTC1 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1], claseDTOs[2] }
                .OrderBy(c => c.Descripcion).ToList();

            // filtro por nombre: solo la 2
            var clasesTC2 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1] };

            // filtro por deporte natacion: solo la 3
            var clasesTC3 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[2] };

            // desde y hasta el mismo dia (dentro de 3 dias): solo la 2
            var clasesTC4 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1] };

            // solo desde (dentro de 3 dias): la 2 y la 3
            var clasesTC5 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1], claseDTOs[2] }
                .OrderBy(c => c.Descripcion).ToList();

            // solo hasta (dentro de 3 dias): solo la 2
            var clasesTC6 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1] };

            // filtro por monitor Ana: solo la 3 (la 4 tambien es de Ana pero no tiene plazas)
            var clasesTC7 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[2] };

            // filtro por monitor en minusculas carlos: solo la 2 (la 1 no tiene plazas)
            var clasesTC8 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1] };

            // todos los casos juntos (filtros que se aplican - clases que tienen que salir)
            var allTests = new List<object?[]>
            {
                new object?[] { null, null, null, null, null, clasesTC1 },
                new object?[] { "Avanzado", null, null, null, null, clasesTC2 },
                new object?[] { null, _deporte2Nombre, null, null, null, clasesTC3 },
                new object?[] { null, null, null, DateTime.Today.AddDays(3), DateTime.Today.AddDays(3), clasesTC4 },
                new object?[] { null, null, null, DateTime.Today.AddDays(3), null, clasesTC5 },
                new object?[] { null, null, null, null, DateTime.Today.AddDays(3), clasesTC6 },
                new object?[] { null, null, "Ana", null, null, clasesTC7 },
                new object?[] { null, null, "carlos", null, null, clasesTC8 }
            };

            return allTests;
        }

        // 4. PRUEBAS
        // con cada caso de arriba tiene que devolver 200 y las clases que tocan
        [Theory]
        [MemberData(nameof(TestCasesFor_GetClasesDeportivasParaInscribirse_OK))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetClasesDeportivasParaInscribirse_OK_test(
            string? filtroNombre,
            string? filtroTipoDeporte,
            string? filtroMonitor,
            DateTime? fromDate,
            DateTime? toDate,
            IList<ClaseDeportivaParaInscribirseDTO> expectedClases)
        {
            // Arrange
            var mock = new Mock<ILogger<GETClaseDeportivaParaInscribirse>>();
            ILogger<GETClaseDeportivaParaInscribirse> logger = mock.Object;
            var controller = new GETClaseDeportivaParaInscribirse(_context, logger);

            // Act
            var result = await controller.GetClasesDeportivasParaInscribirse(filtroNombre, filtroTipoDeporte, filtroMonitor, fromDate, toDate);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var claseDTOsActual = Assert.IsType<List<ClaseDeportivaParaInscribirseDTO>>(okResult.Value);
            Assert.Equal(expectedClases, claseDTOsActual);
        }

        // si la fecha desde es despues de la hasta tiene que devolver 400
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetClasesDeportivasParaInscribirse_badrequest_test()
        {
            // Arrange
            var mock = new Mock<ILogger<GETClaseDeportivaParaInscribirse>>();
            ILogger<GETClaseDeportivaParaInscribirse> logger = mock.Object;
            var controller = new GETClaseDeportivaParaInscribirse(_context, logger);

            // Act
            var result = await controller.GetClasesDeportivasParaInscribirse(
                null, null, null, DateTime.Today.AddDays(5), DateTime.Today.AddDays(1));

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            var problem = problemDetails.Errors.First().Value[0];
            Assert.Equal("fromDate must be earlier than toDate", problem);
        }
    }
}
