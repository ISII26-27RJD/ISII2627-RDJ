using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.PistasDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII.UT.PistasController_test
{
    public class GetPistasParaReservar_test : AppForSEII4SqliteUT
    {
        public GetPistasParaReservar_test()
        {
            // Arrange: Instanciamos los padres
            var deporte1 = new TipoDeporte("Pádel", "Pádel", "Deporte de pala");
            var deporte2 = new TipoDeporte("Tenis", "Tenis", "Deporte de raqueta");
            
            var user = new ApplicationUser("1", "Peter", "Jackson", "peter@uclm.es");
            user.DNI = "33333333C";

            // Instanciamos las Pistas y ASIGNAMOS EL OBJETO (para evitar Shadow Properties)
            // Le pasamos 0 al id numérico porque EF Core usará el objeto enlazado para hacer el cruce.
            var pista1 = new Pista("Pista Central Pádel", 4, 12m, 1, 0);
            pista1.TipoDeporte = deporte1; // ENLACE EXPLÍCITO

            var pista2 = new Pista("Pista Exterior Tenis", 4, 15m, 2, 0);
            pista2.TipoDeporte = deporte2; // ENLACE EXPLÍCITO

            // Instanciamos la Reserva y ASIGNAMOS EL OBJETO
            var reservaHoy = new Reserva(user.Id, DateTime.Today, MetodoPago.Tarjeta, 27m);
            reservaHoy.Cliente = user; // ENLACE EXPLÍCITO
            
            // Instanciamos PistasReservadas y ASIGNAMOS LOS OBJETOS
            var pistaReservadaHoy = new PistaReservada(1, 12m, "Reserva Pádel", 0, 0);
            pistaReservadaHoy.Pista = pista1;       // ENLACE EXPLÍCITO
            pistaReservadaHoy.Reserva = reservaHoy; // ENLACE EXPLÍCITO
            reservaHoy.PistasReservadas.Add(pistaReservadaHoy);

            var pistaReservadaHoyTenis = new PistaReservada(2, 15m, "Reserva Tenis", 0, 0);
            pistaReservadaHoyTenis.Pista = pista2;       // ENLACE EXPLÍCITO
            pistaReservadaHoyTenis.Reserva = reservaHoy;// ENLACE EXPLÍCITO
            reservaHoy.PistasReservadas.Add(pistaReservadaHoyTenis);

            // Inyectamos a la BD de pruebas y hacemos un ÚNICO SaveChanges.
            // Al estar los objetos enlazados, EF Core deduce el orden de inserción y rellena las FKs ocultas.
            _context.AddRange(deporte1, deporte2);
            _context.AddRange(pista1, pista2);
            _context.Users.Add(user);
            _context.Reservas.Add(reservaHoy);
            
            _context.SaveChanges();
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetPistasParaReservar_BadRequest_FechasPasadas_test()
        {
            // Arrange
            var mock = new Mock<ILogger<PistasController>>();
            var controller = new PistasController(_context, mock.Object);
            DateTime fechaPasada = DateTime.Today.AddDays(-1);

            // Act
            var result = await controller.GetPistasParaReservar(null, fechaPasada); //Añade null donde no necesites

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            var error = problemDetails.Errors.First().Value[0];
            Assert.Equal("La fecha de reserva no puede ser anterior al día de hoy.", error);
        }//del bad request

        //Fabrica de datos: Cada object?[] es una ejecución completa del test con parámetros de entrada
        public static IEnumerable<object?[]> TestCasesFor_GetPistas_OK()
        {
            // Los DTOs SÍ requieren el ID explícito en el constructor, tal y como se ve en MovieForRentalDTO
            var pistaPadelDTO = new PistaParaReservarDTO(1, "Pista Central Pádel", 4, "Pádel", 12m);
            var pistaTenisDTO = new PistaParaReservarDTO(2, "Pista Exterior Tenis", 4, "Tenis", 15m);

            // TC1: Hoy, sin filtro -> Ambas agotadas, lista vacía
            var tc1Expected = new List<PistaParaReservarDTO>();

            // TC2: Mañana, sin filtro -> Salen ambas
            var tc2Expected = new List<PistaParaReservarDTO>();
            tc2Expected.Add(pistaPadelDTO);
            tc2Expected.Add(pistaTenisDTO);
            tc2Expected = tc2Expected.OrderBy(p => p.NombrePista).ToList();

            // TC3: Mañana, filtro "Pádel" -> Sale solo Pádel
            var tc3Expected = new List<PistaParaReservarDTO>();
            tc3Expected.Add(pistaPadelDTO);

            // Parámetros inyectados: nombreDeporte, fechaReserva, listaEsperada
            var allTests = new List<object?[]>();
            allTests.Add(new object?[] { null, DateTime.Today, tc1Expected });
            allTests.Add(new object?[] { null, DateTime.Today.AddDays(1), tc2Expected });
            allTests.Add(new object?[] { "Pádel", DateTime.Today.AddDays(1), tc3Expected });

            return allTests;
        }//De la fabrica de datos

        [Theory]
        [MemberData(nameof(TestCasesFor_GetPistas_OK))]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetPistasParaReservar_OK_test(string? deporte, DateTime? fecha, List<PistaParaReservarDTO> expected)
        {
            // Arrange
            var mock = new Mock<ILogger<PistasController>>();
            var controller = new PistasController(_context, mock.Object);

            // Act
            var result = await controller.GetPistasParaReservar(deporte, fecha);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var actualList = Assert.IsType<List<PistaParaReservarDTO>>(okResult.Value);
            
            // Verificación exigida usando Equals() implícito
            Assert.Equal(expected, actualList); 
        }//Del ok

        //POR QUE AÑADO UN DTO PARA EL PERFIL DEL CLIENTE y SU METODO DENTRO DEL CONTROLADOR???

        //Dentro del tercer sprint, comprobé que mi pagina de POST, al resolver usuario, necesito que se muestren los datos del usuario (nombre, DNI, etc) antes de "Finzalizar"
        //El problema es que en Web, ApplicationUser hereda de IdentityUser sin propiedades adicionales, y solo conocemos un usuario autntificado.
        //Por otro lado, los datos completos del cliente residen en la API.

        //Para no dejar cinco celdas vacías y editables en la página de POST, y no dejar los datos completos ignorados, 
        // añadimos GetClientePerfil para que Blazor pueda consultar los datos del user conectado a través del cliente HTTP.
        //Esto deja que Web y Api convivan por separado sin modificaciones mayores a casos de us externos a "Reservar Pistas"
        
        //OJO, no añado lo que necesito al ApplicationUser de la web porque esto es un archivo compratido por todo el grupo, y no aparece modificado en el proyecto base de los profesores.
        //Para no arriesgar errores innecesareos, decido mantenerlo como está.

    }//De la clase
}//De namespace
