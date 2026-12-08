using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.PistasDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII.UT.PistasController_test
{
    public class GetClientePerfil_test : AppForSEII4SqliteUT
    {
        public GetClientePerfil_test()
        {
            var user = new ApplicationUser("1", "Peter", "Jackson", "peter@uclm.es");
            user.DNI = "33333333C";
            user.PhoneNumber = "666555444";

            _context.Users.Add(user);
            _context.SaveChanges();
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetClientePerfil_BadRequest_EmailVacio_test()
        {
            // Arrange
            var mock = new Mock<ILogger<PistasController>>();
            var controller = new PistasController(_context, mock.Object);

            // Act
            var result = await controller.GetClientePerfil("   ");

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.Contains("obligatorio", problemDetails.Errors["email"][0]);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetClientePerfil_NotFound_test()
        {
            // Arrange
            var mock = new Mock<ILogger<PistasController>>();
            var controller = new PistasController(_context, mock.Object);

            // Act
            var result = await controller.GetClientePerfil("noexiste@uclm.es");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetClientePerfil_OK_test()
        {
            // Arrange
            var mock = new Mock<ILogger<PistasController>>();
            var controller = new PistasController(_context, mock.Object);

            var expectedPerfil = new ClientePerfilDTO(
                "33333333C",
                "Peter",
                "Jackson",
                "peter@uclm.es",
                "666555444"
            );

            // Act
            var result = await controller.GetClientePerfil("peter@uclm.es");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var actualPerfil = Assert.IsType<ClientePerfilDTO>(okResult.Value);
            Assert.Equal(expectedPerfil, actualPerfil);
        }
    }
}