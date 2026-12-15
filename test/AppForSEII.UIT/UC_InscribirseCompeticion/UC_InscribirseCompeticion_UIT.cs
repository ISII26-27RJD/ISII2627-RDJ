using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseCompeticion
{
    public class UC_InscribirseCompeticion_UIT : UC_UIT
    {
        private readonly SelectCompeticiones_PO selectPO;
        private readonly CreateInscripcionCompeticion_PO createPO;
        private readonly DetailInscripcionCompeticion_PO detailPO;

        private const string emailCliente = "peter@uclm.es";
        private const string passwordCliente = "OtherPass12$";
        private const string padel = "Torneo Otoño Pádel 2026";
        private const string tenis = "Liga Local Tenis Individual";

        public UC_InscribirseCompeticion_UIT(ITestOutputHelper output) : base(output)
        {
            selectPO = new SelectCompeticiones_PO(_driver, output);
            createPO = new CreateInscripcionCompeticion_PO(_driver, output);
            detailPO = new DetailInscripcionCompeticion_PO(_driver, output);
        }

        private void Login()
        {
            _driver.Navigate().GoToUrl(_URI + "Account/Login");
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            espera.Until(d =>
            {
                if (!d.Url.Contains("Account/Login")) return true;
                d.FindElement(By.Id("Input.Email")).Clear();
                d.FindElement(By.Id("Input.Email")).SendKeys(emailCliente);
                d.FindElement(By.Id("Input.Password")).Clear();
                d.FindElement(By.Id("Input.Password")).SendKeys(passwordCliente);
                d.FindElement(By.CssSelector("form button[type='submit']")).Click();
                return true;
            });
            espera.Until(d => !d.Url.Contains("Account/Login"));
        }

        private void IrAlSelect()
        {
            Login();
            Initial_step_opening_the_web_page();
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            var enlace = By.CssSelector("a[href='/inscribirsecompeticion/selectcompeticiones']");
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            espera.Until(d => d.FindElements(enlace).Any(e => e.Displayed));
            _driver.FindElement(enlace).Click();
            selectPO.EsperarPagina();
        }

        // comprueba que un usuario sin iniciar sesion es enviado al login
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_Precondicion_SinLogin_MandaAlLogin()
        {
            _driver.Navigate().GoToUrl(_URI + "inscribirsecompeticion/selectcompeticiones");
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            espera.Until(d => d.Url.Contains("Account/Login"));
            Assert.Contains("Account/Login", _driver.Url);
        }

        // comprueba que se muestran las competiciones disponibles
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FB_Paso2_SeMuestranLasCompeticiones()
        {
            IrAlSelect();
            var filasEsperadas = new List<string[]>
            {
                new string[] { padel, "Pádel" },
                new string[] { tenis, "Tenis" }
            };
            Assert.True(selectPO.ComprobarTabla(filasEsperadas));
        }

        // comprueba que se pueden buscar competiciones por nombre deporte y lugar
        [Theory]
        // busca la competicion por nombre
        [InlineData("Pádel", null, null, "Torneo Otoño Pádel 2026", "Pádel")]
        // busca la competicion por deporte
        [InlineData(null, "Tenis", null, "Liga Local Tenis Individual", "Tenis")]
        // busca la competicion por lugar
        [InlineData(null, null, "Club Tenis Albacete", "Liga Local Tenis Individual", "Tenis")]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FA1_FiltrarCompeticiones(string? nombre, string? deporte, string? lugar,
            string nombreEsperado, string deporteEsperado)
        {
            IrAlSelect();
            selectPO.Buscar(nombre, deporte, lugar);
            Assert.True(selectPO.ComprobarTabla(new List<string[]>
            {
                new string[] { nombreEsperado, deporteEsperado }
            }));
        }

        // comprueba que se muestra un aviso cuando la busqueda no encuentra competiciones
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FA0_SinResultados_SaleAviso()
        {
            IrAlSelect();
            selectPO.Buscar("Competición inexistente", null, null);
            Assert.True(selectPO.SaleAvisoSinResultados());
        }

        // comprueba que anadir competiciones actualiza el carrito y el precio total
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FB_Paso3_AnadirActualizaPrecio()
        {
            IrAlSelect();
            selectPO.AnadirCompeticion(padel);
            Assert.True(selectPO.CarritoContiene(padel));
            Assert.Contains("15,50", selectPO.PrecioTotal());
            Assert.False(selectPO.BotonAnadirActivo(padel));

            selectPO.AnadirCompeticion(tenis);
            Assert.Contains("35,50", selectPO.PrecioTotal());
        }

        // comprueba que se puede quitar una competicion y vaciar el carrito
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FA2_QuitarYVaciarCarrito()
        {
            IrAlSelect();
            selectPO.AnadirCompeticion(padel);
            selectPO.AnadirCompeticion(tenis);
            selectPO.QuitarCompeticion(padel);
            Assert.False(selectPO.CarritoContiene(padel));
            Assert.Contains("20,00", selectPO.PrecioTotal());
            selectPO.QuitarTodas();
            Assert.Contains("0,00", selectPO.PrecioTotal());
            Assert.False(selectPO.BotonInscribirseActivo());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FA2_ModificarCompeticionesSinPerderProblemasFisicos()
        {
            IrAlSelect();
            selectPO.AnadirCompeticion(padel);
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();
            createPO.EscribirProblemasFisicos(padel, "Dolor de tobillo");

            createPO.PulsarModificarCompeticiones();
            selectPO.EsperarPagina();
            Assert.True(selectPO.CarritoContiene(padel));
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();

            Assert.Equal("Dolor de tobillo", createPO.ProblemasFisicos(padel));
        }

        // comprueba que el resumen muestra las competiciones y los datos del cliente
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FB_Paso5_SeMuestraResumenYPerfil()
        {
            IrAlSelect();
            selectPO.AnadirCompeticion(padel);
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();

            Assert.Equal("Peter", createPO.Nombre());
            Assert.Equal("Jackson", createPO.Apellidos());
            Assert.Equal("33333333C", createPO.Dni());
            Assert.Equal(emailCliente, createPO.Email());
            Assert.Contains("15,50", createPO.PrecioTotal());
            Assert.True(createPO.ComprobarTabla(new List<string[]>
            {
                new string[] { padel, "Pádel" }
            }));
        }

        // comprueba que no se puede guardar la inscripcion si faltan datos obligatorios
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FA4_FaltanDatosObligatorios_SaleError()
        {
            IrAlSelect();
            selectPO.AnadirCompeticion(padel);
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();
            createPO.RellenarTelefonoSiHaceFalta("600123456");
            createPO.PulsarGuardar();
            Assert.True(createPO.SaleErrorDeDatos());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FB_Paso6_CancelarDialogoNoGuarda()
        {
            IrAlSelect();
            selectPO.AnadirCompeticion(padel);
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();
            createPO.RellenarTelefonoSiHaceFalta("600123456");
            createPO.RellenarPago("Bizum", "600123456");
            createPO.PulsarGuardar();

            Assert.True(createPO.SaleDialogo());
            createPO.CancelarDialogo();

            Assert.True(createPO.DialogoCerrado());
            Assert.Contains("createinscripcion", _driver.Url);
        }

        // comprueba que se completa la inscripcion y se muestran sus detalles
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_FB_InscripcionCompleta_SeMuestranDetalles()
        {
            IrAlSelect();
            selectPO.AnadirCompeticion(padel);
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();
            createPO.EscribirProblemasFisicos(padel, "Dolor de tobillo");
            createPO.RellenarTelefonoSiHaceFalta("600123456");
            createPO.RellenarPago("Bizum", "600123456");
            createPO.PulsarGuardar();
            Assert.True(createPO.SaleDialogo());
            createPO.ConfirmarDialogo();

            detailPO.EsperarPagina();
            Assert.Equal("Peter", detailPO.Nombre());
            Assert.Equal("Jackson", detailPO.Apellidos());
            Assert.Equal("33333333C", detailPO.Dni());
            Assert.Equal(emailCliente, detailPO.Email());
            Assert.Equal("Bizum", detailPO.MetodoPago());
            Assert.Contains("15,50", detailPO.PrecioTotal());
            Assert.Contains(DateTime.Today.ToString("dd/MM/yyyy"), detailPO.FechaInscripcion());
            Assert.True(detailPO.ComprobarTabla(new List<string[]>
            {
                new string[] { padel, "Pádel" }
            }));
            Assert.Contains("Dolor de tobillo", detailPO.TextoTabla());
        }

        // comprueba que se muestra un error al consultar una inscripcion inexistente
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_Competicion_Details_InscripcionInexistente_SaleError()
        {
            Login();
            _driver.Navigate().GoToUrl(_URI + "inscribirsecompeticion/detailinscripcion?InscripcionId=99999");
            Assert.True(detailPO.SaleError("No se ha encontrado"));
        }
    }
}
