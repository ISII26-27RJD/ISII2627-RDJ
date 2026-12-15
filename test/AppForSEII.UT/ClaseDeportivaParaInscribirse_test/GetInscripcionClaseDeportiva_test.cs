using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.Shared.ClassDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForSEII.UT.ClaseDeportivaParaInscribirse_test
{
    // pruebas unitarias del GET del detalle de una inscripcion (el details)
    // usan una base de datos sqlite en memoria, asi no se toca la de verdad
    public class GetInscripcionClaseDeportiva_test : AppForSEII4SqliteUT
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
        public GetInscripcionClaseDeportiva_test()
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

        // 3. PRUEBAS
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
                _dni,
                _telefono,
                _datosPago,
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
    }
}
