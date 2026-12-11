using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AppForSEII.UIT.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_ReservarPistas
{
    public class UCReservarPistas_UIT : UC_UIT
    {
        //ATRIBUTOS DE PAGE OBJECT
        private readonly ListPistasParaReservar_PO _listPistasPO;

        // Datos reales sembrados en SeedData.cs
        private const string userEmail = "peter@uclm.es";
        private const string userPass = "OtherPass12$";

        private const string pista1Nombre = "Pista Central Pádel";
        private const string pista1Aforo = "4";
        private const string pista1Deporte = "Pádel";
        private const string pista1Precio = "12,00 €";

        private const string pista2Nombre = "Pista Exterior Tenis";
        private const string pista2Aforo = "4";
        private const string pista2Deporte = "Tenis";
        private const string pista2Precio = "15,50 €";

        //Respecto a los detalles, atributos extra para la parte de solo lectura
        private const string userNombre = "Peter";
        private const string userApellidos = "Jackson";
        private const string userDni = "33333333C";
        private const string userTelefonoCreate = "-";
        private const string userTelefonoDetails = "";

        //SEECION DE SELECT (Escenarios 6, 7, 8, 9, 10 y 12)
        //Atención, es de especial necesidad el ejecutar dbo.Pistas.Stock100.sql cuando sea necesario

        public UCReservarPistas_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            _listPistasPO = new ListPistasParaReservar_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            Perform_login(userEmail, userPass);
        }

        private void InitialStepsForReservarPistas_UIT()
        {
            Precondition_perform_login();

            // Espera el fin del renderizado inicial tras el login.
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);

            // Blazor puede reemplazar el enlace durante el renderizado. Esperar vuelve a localizarlo.
            var reservationLink = By.Id("createpistasreserva");
            var waitForNavigation = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            waitForNavigation.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            waitForNavigation.Until(driver =>
            {
                // Evita repetir el clic si completamos navegación.
                if (driver.Url.Contains("/rentals/listpistasparareservar"))
                {
                    return true;
                }

                var link = driver.FindElement(reservationLink);
                if (!link.Displayed || !link.Enabled)
                {
                    return false;
                }

                try
                {
                    link.Click();
                }
                catch (UnknownErrorException ex) when (
                    ex.Message.Contains("Node with given id does not belong to the document"))
                {
                    // Google puede informar que el nodo se fue justo al hacer clic
                    //En ese caso se reintenta
                    return false;
                }

                return driver.Url.Contains("/rentals/listpistasparareservar");
            });
        }

        [Fact(Skip = "Ejecutar primero dbo.Pistas.Stock0.sql para dejar todas las pistas sin stock")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_6_AF0_NoPistasDisponibles()
        {
            // Arrange
            var expectedMessage = "No hay pistas disponibles para la fecha y filtros seleccionados.";

            // Act
            InitialStepsForReservarPistas_UIT();

            // Assert
            Assert.True(_listPistasPO.CheckNoPistasAvailable(expectedMessage));
        }

        [Theory]
        [InlineData(pista1Nombre, pista1Aforo, pista1Deporte, pista1Precio, "Pádel", 0)]
        [InlineData(pista2Nombre, pista2Aforo, pista2Deporte, pista2Precio, "Tenis", 1)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_7_9_AF1_FiltrarPorDeporteYFecha(
            string nombre, string aforo, string deporte, string precio,
            string filtroDeporte, int diasDesdeHoy)
        {
            // Arrange
            DateTime? fecha = DateTime.Today.AddDays(diasDesdeHoy);
            var expectedPistas = new List<string[]>
            {
                new string[] { nombre, aforo, deporte, precio }
            };

            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.FilterPistas(filtroDeporte, fecha);

            // Assert
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            Assert.True(wait.Until(_ => _listPistasPO.CheckListOfPistas(expectedPistas)));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_8_AF1_FiltrarPorFechaValida()
        {
            // Arrange
            var fechaManana = DateTime.Today.AddDays(1);
            var expectedPistas = new List<string[]>
            {
                new string[] { pista1Nombre, pista1Aforo, pista1Deporte, pista1Precio },
                new string[] { pista2Nombre, pista2Aforo, pista2Deporte, pista2Precio }
            };

            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.FilterPistas("", fechaManana);

            // Assert
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            Assert.True(wait.Until(_ => _listPistasPO.CheckListOfPistas(expectedPistas)));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_10_AF1_ErrorFechaPasada()
        {
            // Arrange
            var fechaAyer = DateTime.Today.AddDays(-1);
            var expectedError = "La fecha de reserva no puede ser anterior al día de hoy.";

            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.FilterPistas("", fechaAyer);

            // Assert
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            string actualError = wait.Until(_ =>
            {
                var error = _listPistasPO.GetErrorMessage()?.Trim();
                return string.Equals(error, expectedError, StringComparison.OrdinalIgnoreCase)
                    ? error
                    : null;
            });
            Assert.Equal(expectedError, actualError, ignoreCase: true);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_12_AF4_BotonHacerReservaDesactivadoSinPistas()
        {
            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.SelectPistas(new List<string> { pista1Nombre });
            _listPistasPO.RemovePistaFromCart(pista1Nombre);

            // Assert
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            Assert.True(wait.Until(_ => _listPistasPO.CheckReserveButtonDisabled()),
                "El botón 'Hacer reserva' debería estar desactivado cuando el carrito está vacío.");
            Assert.True(_listPistasPO.CheckTotalPrice("0,00 €"));
        } 

        //DE DETALLES (escenarios 1 al 5)

        [Theory]
        [InlineData("Bizum", "Bizum", "666555444")]
        [InlineData("Efectivo", "Efectivo", "Pago en mostrador")]
        [InlineData("Transferencia", "Transferencia", "ES9121000418450200051332")]
        [InlineData("Metálico", "Metálico", "Metálico en recepción")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_1_3_4_5_BasicFlow_UnaPista(
            string paymentMethodOption, string expectedPaymentMethod, string datosPago)
        {
            // Arrange
            var createPistasPO = new CreatePistasReserva_PO(_driver, _output);
            var detailPistasPO = new DetailPistasReserva_PO(_driver, _output);
            var expectedPistas = new List<string[]>
            {
                // Columnas en DetailPistasParaReservar: Nombre, Tipo de deporte, Nº personas, Observaciones
                new string[] { pista1Nombre, pista1Deporte, pista1Aforo, "-" }
            };

            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.SelectPistas(new List<string> { pista1Nombre });
            _listPistasPO.PressHacerReserva();

            // Verificamos también que el Paso 5 precarga correctamente el perfil en solo lectura
            Assert.True(createPistasPO.CheckClientProfile(
                userNombre, userApellidos, userDni, userEmail, userTelefonoCreate),
                "Los datos del perfil precargados en CREATE no coinciden con el cliente conectado.");

            createPistasPO.FillInPaymentInfo(paymentMethodOption, datosPago);
            createPistasPO.PressFinalizar();
            createPistasPO.PressOkModalDialog();

            // Assert
            Assert.True(detailPistasPO.CheckReservaDetail(
                userNombre, userApellidos, userDni, userEmail, userTelefonoDetails,
                DateTime.Today, expectedPaymentMethod, pista1Precio),
                "Los datos generales de la reserva en DETAILS no coinciden con lo esperado.");

            Assert.True(detailPistasPO.CheckListOfPistas(expectedPistas),
                "La tabla de pistas reservadas en DETAILS no coincide con lo esperado.");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_2_BasicFlow_TarjetaDosPistasYObservaciones()
        {
            // Arrange
            var createPistasPO = new CreatePistasReserva_PO(_driver, _output);
            var detailPistasPO = new DetailPistasReserva_PO(_driver, _output);
            const string observacionPista1 = "Red nueva";
            const string precioTotalDosPistas = "27,50 €";

            var expectedPistas = new List<string[]>
            {
                new string[] { pista1Nombre, pista1Deporte, pista1Aforo, observacionPista1 },
                new string[] { pista2Nombre, pista2Deporte, pista2Aforo, "-" }
            };

            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.SelectPistas(new List<string> { pista1Nombre, pista2Nombre });
            _listPistasPO.PressHacerReserva();

            createPistasPO.FillInPaymentInfo("Tarjeta de crédito/débito", "1234567812345678");
            createPistasPO.FillInObservaciones(pista1Nombre, observacionPista1);
            createPistasPO.PressFinalizar();
            createPistasPO.PressOkModalDialog();

            // Assert
            Assert.True(detailPistasPO.CheckReservaDetail(
                userNombre, userApellidos, userDni, userEmail, userTelefonoDetails,
                DateTime.Today, "Tarjeta", precioTotalDosPistas),
                "Los datos generales de la reserva con Tarjeta en DETAILS no coinciden.");

            Assert.True(detailPistasPO.CheckListOfPistas(expectedPistas),
                "La tabla de pistas reservadas (con observaciones) en DETAILS no coincide.");
        }

    }//De la clase
}//DEl namespace