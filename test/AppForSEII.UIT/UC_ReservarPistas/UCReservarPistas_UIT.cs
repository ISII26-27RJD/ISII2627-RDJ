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
        //Cambia temporalmente [Fact(Skip = "...")] por [Fact] cuando dejes pistas sin stock.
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

        //DE POST (Cubre escenarios 11, 13, 14 y 15)

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_11_AF3_ModificarCarritoEnPaso5()
        {
            // Arrange
            var createPistasPO = new CreatePistasReserva_PO(_driver, _output);
            var expectedItems = new List<string[]>
            {
                // Orden super importante en TableOfReservaItems: Nombre, Deporte, Nº personas, Precio
                new string[] { pista2Nombre, pista2Deporte, pista2Aforo, pista2Precio }
            };

            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.SelectPistas(new List<string> { pista1Nombre, pista2Nombre });
            _listPistasPO.PressHacerReserva();
            createPistasPO.RemovePista(pista1Nombre);

            // Assert
            Assert.True(createPistasPO.CheckListOfReservaItems(expectedItems),
                "La tabla de CREATE debería mostrar únicamente la pista restante.");
            Assert.True(createPistasPO.CheckTotalPrice(pista2Precio),
                "El precio total en CREATE no se ha recalculado tras eliminar la pista.");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_13_AF5_ErrorDatosPagoVacio()
        {
            // Arrange
            var createPistasPO = new CreatePistasReserva_PO(_driver, _output);
            var expectedError = "Debes introducir los datos del pago para finalizar la reserva.";

            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.SelectPistas(new List<string> { pista1Nombre });
            _listPistasPO.PressHacerReserva();
            createPistasPO.FillInPaymentInfo("Bizum", "");
            createPistasPO.PressFinalizar();

            // Assert
            Assert.Equal(expectedError, createPistasPO.GetMessageError(), ignoreCase: true);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_14_AF5_ErrorDatosPagoLongitudMaxima()
        {
            // Arrange
            var createPistasPO = new CreatePistasReserva_PO(_driver, _output);
            string datosPagoDemasiadoLargos = new string('1', 101);

            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.SelectPistas(new List<string> { pista1Nombre });
            _listPistasPO.PressHacerReserva();
            createPistasPO.FillInPaymentInfo("Tarjeta de crédito/débito", datosPagoDemasiadoLargos);
            createPistasPO.PressFinalizar();

            // Assert: comprobamos campo y límite (100) para no depender del idioma del S.O
            string validationError = createPistasPO.GetValidationError();
            Assert.Contains("DatosPago", validationError);
            Assert.Contains("100", validationError);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_15_AF6_ModificarPistasConservandoDatos()
        {
            // Arrange
            var createPistasPO = new CreatePistasReserva_PO(_driver, _output);
            const string datosPagoIntroducidos = "666555444";
            const string obsIntroducida = "Traer bolas";
            var expectedItems = new List<string[]>
            {
                new string[] { pista2Nombre, pista2Deporte, pista2Aforo, pista2Precio }
            };

            // Act
            InitialStepsForReservarPistas_UIT();
            _listPistasPO.SelectPistas(new List<string> { pista1Nombre, pista2Nombre });
            _listPistasPO.PressHacerReserva();

            createPistasPO.FillInPaymentInfo("Bizum", datosPagoIntroducidos);
            createPistasPO.FillInObservaciones(pista2Nombre, obsIntroducida);

            // Volvemos al SELECT, quitamos pista1 y regresamos a CREATE
            createPistasPO.PressModifyPistas();
            _listPistasPO.RemovePistaFromCart(pista1Nombre);
            _listPistasPO.PressHacerReserva();

            // Assert: solo queda pista2 y los datos introducidos de antes siguen intactos
            Assert.True(createPistasPO.CheckListOfReservaItems(expectedItems));
            Assert.True(createPistasPO.CheckTotalPrice(pista2Precio));
            Assert.Equal(datosPagoIntroducidos, createPistasPO.GetDatosPagoValue());
            Assert.Equal(obsIntroducida, createPistasPO.GetObservacionesValue(pista2Nombre));
        }

    }//De la clase
}//DEl namespace