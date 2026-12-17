using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.Shared.ClassDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForSEII.UT.ClaseDeportivaParaInscribirse_test
{
    // pruebas unitarias del POST para crear una inscripcion (el create)
    // usan una base de datos sqlite en memoria, asi no se toca la de verdad
    public class CreateInscripcionClaseDeportiva_test : AppForSEII4SqliteUT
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
        private const string _clase1Nombre = "Tenis";
        private const string _clase2Nombre = "Tenis Avanzado";
        private const string _clase3Nombre = "Natacion Infantil";
        private const string _clase4Nombre = "Natacion Sin Plazas";

        // 2. CONSTRUCTOR (se ejecuta antes de cada prueba)
        // mete en la base de datos lo que necesitan las pruebas
        public CreateInscripcionClaseDeportiva_test()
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
                new ClaseDeportiva(_clase3Nombre, DateTime.Today.AddDays(4), "Ana Lopez", "Infantil", 10, 12.0m, tiposDeporte[1].Id, "Piscina"),
                new ClaseDeportiva(_clase4Nombre, DateTime.Today.AddDays(3), "Ana Lopez", "General", 0, 10.0m, tiposDeporte[1].Id, "Piscina"),
                new ClaseDeportiva("Tenis Remota", DateTime.Today.AddDays(3), "Carlos Garcia", "Avanzado", 10, 20.0m, tiposDeporte[0].Id, "Pista 1")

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

        // 3. CASOS DE ERROR DEL POST
        // casos para el Theory: lo que se manda y el error que tiene que salir
        public static IEnumerable<object[]> TestCasesFor_CreateInscripcion()
        {
            // 1: sin ninguna clase
            var inscripcionSinItems = new ClaseDeportivaInscripcionForCreateDTO(
                _userName, _customerNameSurname, _dni, _telefono, _datosPago,
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO>());

            // 2: la lista de clases a null
            var inscripcionClasesNull = new ClaseDeportivaInscripcionForCreateDTO(
                _userName, _customerNameSurname, _dni, _telefono, _datosPago,
                MetodoPagoTypes.Tarjeta,
                null!);

            // 3: un usuario que no existe
            var inscripcionUsuarioNoRegistrado = new ClaseDeportivaInscripcionForCreateDTO(
                "usuario_inexistente", "Desconocido", "99999999Z", "600000000", _datosPago,
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO> { new ClassInscriptionCreateItemDTO(2, 1, "Observacion") });

            // 4: una clase que no existe (la 999)
            var inscripcionClaseNoExiste = new ClaseDeportivaInscripcionForCreateDTO(
                _userName, _customerNameSurname, _dni, _telefono, _datosPago,
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO> { new ClassInscriptionCreateItemDTO(999, 1, "Observacion") });

            // 5: la clase 4, que no tiene plazas
            var inscripcionClaseSinPlazas = new ClaseDeportivaInscripcionForCreateDTO(
                _userName, _customerNameSurname, _dni, _telefono, _datosPago,
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO> { new ClassInscriptionCreateItemDTO(4, 1, "Observacion") });

            var examen1 = new ClaseDeportivaInscripcionForCreateDTO(
                _userName, _customerNameSurname, _dni, _telefono, _datosPago,
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO> { new ClassInscriptionCreateItemDTO(5, 1, "Observacion") });

            // todos los casos juntos (lo que se manda - el error que tiene que salir)
            var allTests = new List<object[]>
            {
                new object[] { inscripcionSinItems, "Error! Debes incluir al menos una clase deportiva" },
                new object[] { inscripcionClasesNull, "Error! Debes incluir al menos una clase deportiva" },
                new object[] { inscripcionUsuarioNoRegistrado, "Error! El nombre de usuario no esta registrado" },
                new object[] { inscripcionClaseNoExiste, "Error! La clase deportiva '999' no esta disponible" },
                new object[] { inscripcionClaseSinPlazas, "Error! La clase deportiva '4' no esta disponible" },

                new object[] { examen1, "Error: el tipo de clase deportiva seleccionado no esta disponible en el sistema" }

            };

            return allTests;
        }

        // 4. PRUEBAS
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
        // elena coje 2 plazas de la clase 2 (20 euros cada una, 40 en total)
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
            var inscripcionDTO = new ClaseDeportivaInscripcionForCreateDTO(
                _userName, _customerNameSurname, _dni, _telefono, _datosPago,
                MetodoPagoTypes.Tarjeta,
                new List<ClassInscriptionCreateItemDTO>() { new ClassInscriptionCreateItemDTO(2, 2, "Con ganas de empezar") });

            // lo que tiene que devolver: la inscripcion 2 (la 1 ya estaba) con 40 euros
            // la fecha es la de ahora
            var expectedDetailDTO = new ClaseDeportivaInscripcionDetailDTO(
                2,
                DateTime.Now,
                _userName,
                _customerNameSurname,
                _dni,
                _telefono,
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
