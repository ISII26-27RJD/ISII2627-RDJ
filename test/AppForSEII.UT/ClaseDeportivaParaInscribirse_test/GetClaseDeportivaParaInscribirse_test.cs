using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.Shared.ClassDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForSEII.UT.Controllers_test
{
    // pruebas unitarias del controlador de inscribirse a clases deportivas
    // usan una base de datos sqlite en memoria, asi no se toca la de verdad
    public class GETClaseDeportivaParaInscribirse_test : AppForSEII4SqliteUT
    {
        // 1. DATOS QUE USAN TODAS LAS PRUEBAS
        private const string _userName = "elena.navarro@uclm.es";
        private const string _customerNameSurname = "Elena Navarro";
        private const string _deporte1Nombre = "Tenis";
        private const string _deporte2Nombre = "Natacion";
        private const string _clase1Nombre = "Tenis Iniciacion";
        private const string _clase2Nombre = "Tenis Avanzado";
        private const string _clase3Nombre = "Natacion Infantil";
        private const string _clase4Nombre = "Natacion Sin Plazas";

        // 2. CONSTRUCTOR (se ejecuta antes de cada prueba)
        // mete en la base de datos lo que necesitan las pruebas
        public GETClaseDeportivaParaInscribirse_test()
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
            ApplicationUser user = new ApplicationUser("1", "Elena", "Navarro Martinez", _userName, "12345678A", 30, "Femenino");
            _context.Add(user);
            _context.SaveChanges();

            // una inscripcion que ya esta hecha, para probar el GET del detalle
            var inscripcion = new Inscripcion(_userName, _customerNameSurname, "12345678A", "600123456", DateTime.Today, MetodoPago.Tarjeta, 15.0m, "**** **** **** 1234");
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

        // 3. GET DE LAS CLASES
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

            // filtro por nombre "Avanzado": solo la 2
            var clasesTC2 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1] };

            // filtro por deporte "Natacion": solo la 3
            var clasesTC3 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[2] };

            // desde y hasta el mismo dia (dentro de 3 dias): solo la 2
            var clasesTC4 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1] };

            // solo desde (dentro de 3 dias): la 2 y la 3
            var clasesTC5 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1], claseDTOs[2] }
                .OrderBy(c => c.Descripcion).ToList();

            // solo hasta (dentro de 3 dias): solo la 2
            var clasesTC6 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1] };

            // filtro por monitor "Ana": solo la 3 (la 4 tambien es de Ana pero no tiene plazas)
            var clasesTC7 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[2] };

            // filtro por monitor en minusculas "carlos": solo la 2 (la 1 no tiene plazas)
            var clasesTC8 = new List<ClaseDeportivaParaInscribirseDTO>() { claseDTOs[1] };

            // todos los casos juntos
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

        // 4. GET DEL DETALLE
        // si la inscripcion no existe tiene que devolver 404
        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetInscripcionClaseDeportiva_NotFound_test()
        {
            // Arrange
            var mock = new Mock<ILogger<GETClaseDeportivaParaInscribirse>>();
            ILogger<GETClaseDeportivaParaInscribirse> logger = mock.Object;
            var controller = new GETClaseDeportivaParaInscribirse(_context, logger);

            // Act
            var result = await controller.GetInscripcionClaseDeportiva(0);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        // si existe tiene que devolver 200 con su detalle
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetInscripcionClaseDeportiva_Found_test()
        {
            // Arrange
            var mock = new Mock<ILogger<GETClaseDeportivaParaInscribirse>>();
            ILogger<GETClaseDeportivaParaInscribirse> logger = mock.Object;
            var controller = new GETClaseDeportivaParaInscribirse(_context, logger);

            // como tiene que salir la inscripcion que se creo en el constructor
            var expectedInscripcion = new ClaseDeportivaInscripcionDetailDTO(
                1,
                DateTime.Today,
                _userName,
                _customerNameSurname,
                "12345678A",
                "600123456",
                "**** **** **** 1234",
                MetodoPagoTypes.Tarjeta,
                15.0m,
                new List<ClassInscriptionItemDTO>()
                {
                    new ClassInscriptionItemDTO(1, _clase1Nombre, _deporte1Nombre, DateTime.Today.AddDays(2), 1, 15.0m, "Mi clase favorita")
                });

            // Act
            var result = await controller.GetInscripcionClaseDeportiva(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var inscripcionDTOActual = Assert.IsType<ClaseDeportivaInscripcionDetailDTO>(okResult.Value);
            Assert.Equal(expectedInscripcion, inscripcionDTOActual);
        }

        // 5. POST
        // casos de error para el Theory: lo que se manda y el error que tiene que salir
        public static IEnumerable<object[]> TestCasesFor_CreateInscripcion()
        {

            // 1: sin ninguna clase
            var inscripcionSinItems = new ClaseDeportivaInscripcionForCreateDTO(
                _userName,
                _customerNameSurname,
                "12345678A",
                "600123456",
                "**** **** **** 1234",
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO>());

            // 2: la lista de clases a null
            var inscripcionClasesNull = new ClaseDeportivaInscripcionForCreateDTO(
                _userName,
                _customerNameSurname,
                "12345678A",
                "600123456",
                "**** **** **** 1234",
                MetodoPagoTypes.Tarjeta,
                null!);

            // 3: un usuario que no existe
            var inscripcionUsuarioNoRegistrado = new ClaseDeportivaInscripcionForCreateDTO(
                "usuario_inexistente",
                "Desconocido",
                "99999999Z",
                "600000000",
                "**** **** **** 1234",
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO>
                {
                    new ClassInscriptionCreateItemDTO(2, 1, "Obs")
                });

            // 4: una clase que no existe (la 999)
            var inscripcionClaseNoExiste = new ClaseDeportivaInscripcionForCreateDTO(
                _userName,
                _customerNameSurname,
                "12345678A",
                "600123456",
                "**** **** **** 1234",
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO>
                {
                    new ClassInscriptionCreateItemDTO(999, 1, "Observacion")
                });

            // 5: la clase 4, que no tiene plazas
            var inscripcionClaseSinPlazas = new ClaseDeportivaInscripcionForCreateDTO(
                _userName,
                _customerNameSurname,
                "12345678A",
                "600123456",
                "**** **** **** 1234",
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO>
                {
                    new ClassInscriptionCreateItemDTO(4, 1, "Observacion")
                });

            // todos los casos juntos
            var allTests = new List<object[]>
            {
                new object[] { inscripcionSinItems, "Error! Debes incluir al menos una clase deportiva" },
                new object[] { inscripcionClasesNull, "Error! Debes incluir al menos una clase deportiva" },
                new object[] { inscripcionUsuarioNoRegistrado, "Error! El nombre de usuario no esta registrado" },
                new object[] { inscripcionClaseNoExiste, "Error! La clase deportiva '999' no esta disponible" },
                new object[] { inscripcionClaseSinPlazas, "Error! La clase deportiva '4' no esta disponible" }
            };

            return allTests;
        }

        // con cada caso de arriba tiene que devolver 400 con su error
        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateInscripcion))]
        public async Task CreateInscripcionClaseDeportiva_Error_test(
            ClaseDeportivaInscripcionForCreateDTO inscripcionDTO,
            string errorExpected)
        {
            // Arrange
            var mock = new Mock<ILogger<GETClaseDeportivaParaInscribirse>>();
            ILogger<GETClaseDeportivaParaInscribirse> logger = mock.Object;
            var controller = new GETClaseDeportivaParaInscribirse(_context, logger);

            // Act
            var result = await controller.CreateInscripcionClaseDeportiva(inscripcionDTO);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            var errorActual = problemDetails.Errors.First().Value[0];
            Assert.StartsWith(errorExpected, errorActual);
        }

        // si todo esta bien tiene que devolver 201 con el detalle
        // elena coje 2 plazas de tenis avanzado (20 euros cada una, 40 en total)
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateInscripcionClaseDeportiva_Success_test()
        {
            // Arrange
            var mock = new Mock<ILogger<GETClaseDeportivaParaInscribirse>>();
            ILogger<GETClaseDeportivaParaInscribirse> logger = mock.Object;
            var controller = new GETClaseDeportivaParaInscribirse(_context, logger);

            // lo que se manda en el POST
            var itemsParaInscribir = new List<ClassInscriptionCreateItemDTO>()
            {
                new ClassInscriptionCreateItemDTO(2, 2, "Con ganas de empezar")
            };

            var inscripcionDTO = new ClaseDeportivaInscripcionForCreateDTO(
                _userName,
                _customerNameSurname,
                "12345678A",
                "600123456",
                "**** **** **** 1234",
                MetodoPagoTypes.Tarjeta,
                itemsParaInscribir);

            // lo que tiene que devolver: la inscripcion 2 (la 1 ya estaba) con 40 euros
            var expectedDetailDTO = new ClaseDeportivaInscripcionDetailDTO(
                2,
                DateTime.Today,
                _userName,
                _customerNameSurname,
                "12345678A",
                "600123456",
                "**** **** **** 1234",
                MetodoPagoTypes.Tarjeta,
                40.0m,
                new List<ClassInscriptionItemDTO>()
                {
                    new ClassInscriptionItemDTO(2, _clase2Nombre, _deporte1Nombre, DateTime.Today.AddDays(3), 2, 40.0m, "Con ganas de empezar")
                });

            // Act
            var result = await controller.CreateInscripcionClaseDeportiva(inscripcionDTO);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var actualDetailDTO = Assert.IsType<ClaseDeportivaInscripcionDetailDTO>(createdResult.Value);
            Assert.Equal(expectedDetailDTO, actualDetailDTO);
        }
    }
}
