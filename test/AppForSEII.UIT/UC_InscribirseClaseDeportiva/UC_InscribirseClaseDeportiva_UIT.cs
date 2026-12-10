using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseClaseDeportiva
{
    //pruebas funcionales del caso de uso Inscribirse a clases deportivas
    //antes de ejecutarlas tienen que estar arrancadas la API y la Web
    public class UC_InscribirseClaseDeportiva_UIT : UC_UIT
    {
        private SelectClasesDeportivas_PO selectPO;
        private CreateInscripcionClaseDeportiva_PO createPO;
        private DetailInscripcionClaseDeportiva_PO detailPO;

        //usuario cliente que crea el SeedData de la API
        private const string emailCliente = "peter@uclm.es";
        private const string passwordCliente = "OtherPass12$";

        //las dos clases que crea el SeedData de la API
        private const string clasePadel = "Clase introductoria de pádel para principiantes.";
        private const string claseTenis = "Clase de tenis nivel intermedio, enfocada en el saque.";

        public UC_InscribirseClaseDeportiva_UIT(ITestOutputHelper output) : base(output)
        {
            selectPO = new SelectClasesDeportivas_PO(_driver, output);
            createPO = new CreateInscripcionClaseDeportiva_PO(_driver, output);
            detailPO = new DetailInscripcionClaseDeportiva_PO(_driver, output);
        }

        //hago yo el login porque el del UC_UIT usa un xpath que no coincide con nuestra pagina
        private void Login()
        {
            _driver.Navigate().GoToUrl(_URI + "Account/Login");
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            espera.Until(d => d.FindElements(By.Id("Input.Email")).Any());
            _driver.FindElement(By.Id("Input.Email")).SendKeys(emailCliente);
            _driver.FindElement(By.Id("Input.Password")).SendKeys(passwordCliente);
            _driver.FindElement(By.CssSelector("form button[type='submit']")).Click();
            //espero a salir de la pagina de login
            espera.Until(d => !d.Url.Contains("Account/Login"));
        }

        //paso 1: entrar logueado y pulsar la opcion del menu
        private void IrAlSelect()
        {
            Login();
            Initial_step_opening_the_web_page();
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            //busco el enlace del menu por su ruta, asi da igual el texto que tenga
            var enlaceMenu = By.CssSelector("a[href='/inscribirseclasedeportiva/selectclasesdeportivas']");
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            espera.Until(d => d.FindElements(enlaceMenu).Any(e => e.Displayed));
            Reintentar.Hacer(() => _driver.FindElement(enlaceMenu).Click());
            selectPO.EsperarPagina();
        }

        //paso 1 al 4: elegir el pádel con 2 plazas y darle a inscribirse
        private void IrAlCreateConPadel()
        {
            IrAlSelect();
            selectPO.AñadirClase(clasePadel, 2);
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();
        }

        //==================== PRECONDICION ====================

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_Precondicion_SinLogin_MandaAlLogin()
        {
            //si no esta conectado y entra en la pagina le tiene que mandar al login
            _driver.Navigate().GoToUrl(_URI + "inscribirseclasedeportiva/selectclasesdeportivas");
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            espera.Until(d => d.Url.Contains("Account/Login"));

            Assert.Contains("Account/Login", _driver.Url);
        }

        //==================== SELECT ====================

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_Paso2_SeMuestranLasClases()
        {
            IrAlSelect();

            //las filas salen ordenadas por descripcion, compruebo descripcion, deporte, monitor y nivel
            var filasEsperadas = new List<string[]> {
                new string[] { claseTenis, "Tenis", "Laura Gómez", "Intermedio" },
                new string[] { clasePadel, "Pádel", "Carlos Ruiz", "Principiante" }
            };

            Assert.True(selectPO.ComprobarTablaClases(filasEsperadas));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA0_NoHayClases_SaleAviso()
        {
            IrAlSelect();

            //con un deporte que no existe no sale ninguna clase
            selectPO.BuscarClases(null, "Futbol", null, null);

            Assert.True(selectPO.SaleAvisoNoHayClases());
        }

        [Theory]
        [InlineData(null, "Tenis", claseTenis, "Tenis", "Laura Gómez")]
        [InlineData("carlos", null, clasePadel, "Pádel", "Carlos Ruiz")]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA1_FiltrarPorDeporteYMonitor(string? monitor, string? deporte,
            string descripcionEsperada, string deporteEsperado, string monitorEsperado)
        {
            IrAlSelect();

            selectPO.BuscarClases(monitor, deporte, null, null);

            var filasEsperadas = new List<string[]> {
                new string[] { descripcionEsperada, deporteEsperado, monitorEsperado }
            };
            Assert.True(selectPO.ComprobarTablaClases(filasEsperadas));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA1_FechaDesdeMayorQueHasta_SaleError()
        {
            IrAlSelect();

            selectPO.BuscarClases(null, null, DateTime.Today.AddDays(10), DateTime.Today.AddDays(1));

            Assert.True(selectPO.SaleError("La fecha desde no puede ser despues de la fecha hasta"));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_Paso3_AñadirClaseActualizaPrecio()
        {
            IrAlSelect();

            //pádel vale 8 euros, con 2 plazas son 16
            selectPO.AñadirClase(clasePadel, 2);

            Assert.True(selectPO.CarritoContiene(clasePadel));
            Assert.Contains("16,00", selectPO.PrecioTotal());
            //no se puede añadir dos veces la misma clase
            Assert.False(selectPO.BotonAñadirActivo(clasePadel));

            //tenis vale 10,50 con 1 plaza, en total 26,50
            selectPO.AñadirClase(claseTenis, 1);
            Assert.Contains("26,50", selectPO.PrecioTotal());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA2_QuitarClasesDelCarrito()
        {
            IrAlSelect();
            selectPO.AñadirClase(clasePadel, 2);
            selectPO.AñadirClase(claseTenis, 1);

            //quito el tenis y se queda solo lo del pádel
            selectPO.QuitarClase(claseTenis);
            Assert.False(selectPO.CarritoContiene(claseTenis));
            Assert.Contains("16,00", selectPO.PrecioTotal());

            //quito todas y se queda a cero
            selectPO.QuitarTodas();
            Assert.Contains("0,00", selectPO.PrecioTotal());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA3_CarritoVacio_NoSePuedeContinuar()
        {
            IrAlSelect();

            //sin nada en el carrito el boton esta desactivado
            Assert.False(selectPO.BotonInscribirseActivo());

            //al añadir una clase ya se activa
            selectPO.AñadirClase(clasePadel, 1);
            Assert.True(selectPO.BotonInscribirseActivo());
        }

        //==================== CREATE ====================

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_Paso5_SeMuestraElResumenYLosDatosDelUsuario()
        {
            IrAlCreateConPadel();

            //datos del perfil de peter que crea el SeedData
            Assert.Equal("Peter", createPO.Nombre());
            Assert.Equal("Jackson", createPO.Apellidos());
            Assert.Equal("33333333C", createPO.Dni());
            Assert.Equal(emailCliente, createPO.Email());

            //la clase con sus datos y el precio de 2 plazas
            var filasEsperadas = new List<string[]> {
                new string[] { clasePadel, "Pádel", "Principiante" }
            };
            Assert.True(createPO.ComprobarTablaClases(filasEsperadas));
            Assert.Contains("16,00", createPO.PrecioTotal());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA2_QuitarClaseEnElResumen()
        {
            IrAlSelect();
            selectPO.AñadirClase(clasePadel, 2);
            selectPO.AñadirClase(claseTenis, 1);
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();
            Assert.Contains("26,50", createPO.PrecioTotal());

            createPO.QuitarClase(claseTenis);

            Assert.Contains("16,00", createPO.PrecioTotal());
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA4_FaltanDatosObligatorios_SaleError()
        {
            IrAlCreateConPadel();

            //no relleno los datos del pago y le doy a guardar
            createPO.RellenarTelefonoSiHaceFalta("600123456");
            createPO.PulsarGuardar();

            Assert.True(createPO.SaleErrorDeDatos());
            //y no se ha guardado nada, sigo en la misma pagina
            Assert.Contains("createinscripcion", _driver.Url);
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA5_ModificarClasesSinPerderDatos()
        {
            IrAlCreateConPadel();
            createPO.EscribirObservaciones(clasePadel, "tengo una lesion en la rodilla");

            //vuelvo al select y luego otra vez al create
            createPO.PulsarModificarClases();
            selectPO.EsperarPagina();
            Assert.True(selectPO.CarritoContiene(clasePadel));
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();

            //lo que habia escrito sigue ahi
            Assert.Equal("tengo una lesion en la rodilla", createPO.Observaciones(clasePadel));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_Paso6_CancelarElDialogoNoGuarda()
        {
            IrAlCreateConPadel();
            createPO.RellenarTelefonoSiHaceFalta("600123456");
            createPO.RellenarPago("Bizum", "600123456");
            createPO.PulsarGuardar();

            Assert.True(createPO.SaleDialogo());
            createPO.CancelarDialogo();

            //se cierra el dialogo y sigo en el create
            Assert.True(createPO.DialogoCerrado());
            Assert.Contains("createinscripcion", _driver.Url);
        }

        //==================== FLUJO BASICO COMPLETO Y DETAILS ====================

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_InscripcionCompleta_SeMuestranLosDetalles()
        {
            IrAlCreateConPadel();
            createPO.EscribirObservaciones(clasePadel, "primera vez que juego");
            createPO.RellenarTelefonoSiHaceFalta("600123456");
            createPO.RellenarPago("Bizum", "600123456");

            //paso 6: guardar y confirmar
            createPO.PulsarGuardar();
            Assert.True(createPO.SaleDialogo());
            createPO.ConfirmarDialogo();

            //paso 7: se muestran los detalles de la inscripcion
            detailPO.EsperarPagina();
            Assert.Equal("Peter", detailPO.Nombre());
            Assert.Equal("Jackson", detailPO.Apellidos());
            Assert.Equal("33333333C", detailPO.Dni());
            Assert.Equal(emailCliente, detailPO.Email());
            Assert.Equal("Bizum", detailPO.MetodoPago());
            Assert.Contains("16,00", detailPO.PrecioTotal());
            Assert.Contains(DateTime.Today.ToString("dd/MM/yyyy"), detailPO.FechaInscripcion());

            var filasEsperadas = new List<string[]> {
                new string[] { clasePadel, "Pádel" }
            };
            Assert.True(detailPO.ComprobarTablaClases(filasEsperadas));
            Assert.Contains("primera vez que juego", Reintentar.Hacer(() => _driver.FindElement(By.Id("TablaClasesInscritas")).Text));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_Details_InscripcionQueNoExiste_SaleError()
        {
            Login();

            _driver.Navigate().GoToUrl(_URI + "inscribirseclasedeportiva/detailinscripcion?InscripcionId=99999");

            Assert.True(detailPO.SaleError("No se ha encontrado esa inscripcion"));
        }
    }
}
