using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseClaseDeportiva
{
    // los tests de verdad (las pruebas funcionales)
    // cada metodo con [Fact] o [Theory] es una prueba que abre chrome
    // y hace sola lo que haria una persona. usa los 3 page objects
    // para no tener que tocar el html directamente
    // IMPORTANTE: antes de ejecutarlos tienen que estar arrancadas la API y la Web
    public class UC_InscribirseClaseDeportiva_UIT : UC_UIT
    {
        // 1. LOS PAGE OBJECTS QUE VAMOS A USAR
        private SelectClasesDeportivas_PO selectPO;
        private CreateInscripcionClaseDeportiva_PO createPO;
        private DetailInscripcionClaseDeportiva_PO detailPO;

        // 2. DATOS FIJOS QUE USAN TODOS LOS TESTS
        // son los que crea el SeedData de la API, si se cambian alli hay que cambiarlos aqui
        private const string emailCliente = "peter@uclm.es";
        private const string passwordCliente = "OtherPass12$";

        //las dos clases que crea el SeedData de la API
        private const string clasePadel = "Clase introductoria de pádel para principiantes.";
        private const string claseTenis = "Clase de tenis nivel intermedio, enfocada en el saque.";

        //los datos de esas clases que salen en las tablas
        private const string deportePadel = "Pádel";
        private const string monitorPadel = "Carlos Ruiz";
        private const string nivelPadel = "Principiante";
        private const string deporteTenis = "Tenis";
        private const string monitorTenis = "Laura Gómez";
        private const string nivelTenis = "Intermedio";

        //los datos de peter (el cliente del SeedData) que salen en el resumen y en el detalle
        private const string nombreCliente = "Peter";
        private const string apellidosCliente = "Jackson";
        private const string dniCliente = "33333333C";

        //lo que se rellena solo en el formulario del create
        private const string telefonoCliente = "600123456";
        private const string metodoPago = "Bizum";
        private const string datosPago = "600123456";
        private const string observacionesPadel = "tengo una lesion en la rodilla";

        // 3. CONSTRUCTOR
        // se ejecuta antes de CADA test, crea los 3 page objects con el mismo navegador
        public UC_InscribirseClaseDeportiva_UIT(ITestOutputHelper output) : base(output)
        {
            selectPO = new SelectClasesDeportivas_PO(_driver, output);
            createPO = new CreateInscripcionClaseDeportiva_PO(_driver, output);
            detailPO = new DetailInscripcionClaseDeportiva_PO(_driver, output);
        }

        // 4. METODOS DE AYUDA (no son tests)
        // son pasos que se repiten en muchos tests, asi no copio lo mismo 15 veces
        //hago yo el login porque el del UC_UIT usa un xpath que no coincide con nuestra pagina
        private void Login()
        {
            _driver.Navigate().GoToUrl(_URI + "Account/Login");
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            espera.IgnoreExceptionTypes(typeof(NoSuchElementException));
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
            //espero a salir de la pagina de login
            espera.Until(d => !d.Url.Contains("Account/Login"));
        }

        //entrar logueado y pulsar la opcion del menu
        private void IrAlSelect()
        {
            Login();
            Initial_step_opening_the_web_page();
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            //busco el enlace del menu por su ruta, asi da igual el texto que tenga
            var enlaceMenu = By.CssSelector("a[href='/inscribirseclasedeportiva/selectclasesdeportivas']");
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            espera.Until(d => d.FindElements(enlaceMenu).Any(e => e.Displayed));
            _driver.FindElement(enlaceMenu).Click();
            selectPO.EsperarPagina();
        }

        //elegir el pádel con 2 plazas y darle a inscribirse
        private void IrAlCreateConPadel()
        {
            IrAlSelect();
            selectPO.AñadirClase(clasePadel, 2);
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();
        }

        // 5. PRECONDICION

        // si no te has logueado y entras en la pagina, te manda al login
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_Precondicion_SinLogin_MandaAlLogin()
        {
            //si no esta conectado y entra en la pagina le tiene que mandar al login
            _driver.Navigate().GoToUrl(_URI + "inscribirseclasedeportiva/selectclasesdeportivas");
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            espera.Until(d => d.Url.Contains("Account/Login"));

            Assert.True(_driver.Url.Contains("Account/Login"), "Error: sin login no te manda al login");
        }

        // 6. SELECT

        // al entrar salen las 2 clases con sus datos (flujo basico)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_Paso2_SeMuestranLasClases()
        {
            IrAlSelect();

            //las filas salen ordenadas por descripcion, compruebo descripcion, deporte, monitor y nivel
            var filasEsperadas = new List<string[]> {
                new string[] { claseTenis, deporteTenis, monitorTenis, nivelTenis },
                new string[] { clasePadel, deportePadel, monitorPadel, nivelPadel }
            };

            Assert.True(selectPO.ComprobarTablaClases(filasEsperadas), "Error: las clases que salen no son las que tocan");
        }

        // si no hay ninguna clase sale el aviso amarillo (FA0)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA0_NoHayClases_SaleAviso()
        {
            IrAlSelect();

            //con un deporte que no existe no sale ninguna clase
            selectPO.BuscarClases(null, "Futbol", null, null);

            Assert.True(selectPO.SaleAvisoNoHayClases(), "Error: no sale el aviso de que no hay clases");
        }

        // los filtros de deporte y monitor funcionan (FA1)
        // es un Theory, se ejecuta 2 veces, una con cada InlineData de abajo
        // el monitor lo pongo en minusculas a proposito para ver que tambien funciona asi
        [Theory]
        [InlineData(null, deporteTenis, claseTenis, deporteTenis, monitorTenis)]
        [InlineData("carlos", null, clasePadel, deportePadel, monitorPadel)]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA1_FiltrarPorDeporteYMonitor(string? monitor, string? deporte,
            string descripcionEsperada, string deporteEsperado, string monitorEsperado)
        {
            IrAlSelect();

            selectPO.BuscarClases(monitor, deporte, null, null);

            var filasEsperadas = new List<string[]> {
                new string[] { descripcionEsperada, deporteEsperado, monitorEsperado }
            };
            Assert.True(selectPO.ComprobarTablaClases(filasEsperadas), "Error: el filtro no devuelve la clase que toca");
        }

        // si pones las fechas al reves sale error (FA1)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA1_FechaDesdeMayorQueHasta_SaleError()
        {
            IrAlSelect();

            selectPO.BuscarClases(null, null, DateTime.Today.AddDays(10), DateTime.Today.AddDays(1));

            Assert.True(selectPO.SaleError("La fecha desde no puede ser despues de la fecha hasta"),
                "Error: no sale el error de las fechas");
        }

        // añadir clases al carrito y que el precio se calcule bien (flujo basico)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_Paso3_AñadirClaseActualizaPrecio()
        {
            IrAlSelect();

            //pádel con 2 plazas (8 x 2 = 16) y tenis con 1 plaza (10,50), en total 26,50
            selectPO.AñadirClase(clasePadel, 2);
            selectPO.AñadirClase(claseTenis, 1);

            //estan las dos en el carrito con el precio bien
            //y el boton de añadir del pádel se desactiva para no meterla dos veces
            Assert.True(selectPO.ComprobarCarrito(new List<string> { clasePadel, claseTenis }, "26,50")
                && !selectPO.BotonAñadirActivo(clasePadel),
                "Error: el carrito no tiene las clases o el precio que tocan");
        }

        // quitar una clase del carrito (FA2)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA2_QuitarClasesDelCarrito()
        {
            IrAlSelect();
            selectPO.AñadirClase(clasePadel, 2);
            selectPO.AñadirClase(claseTenis, 1);

            //quito el tenis
            selectPO.QuitarClase(claseTenis);

            //se queda solo el pádel con su precio
            Assert.True(selectPO.ComprobarCarrito(new List<string> { clasePadel }, "16,00"),
                "Error: no se ha quitado bien la clase del carrito");
        }

        // con el carrito vacio no deja darle a inscribirse (FA3)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA3_CarritoVacio_NoSePuedeContinuar()
        {
            IrAlSelect();

            //añado una clase y luego las quito todas
            selectPO.AñadirClase(clasePadel, 1);
            selectPO.QuitarTodas();

            //el carrito se queda vacio, a cero, y el boton de inscribirse desactivado
            Assert.True(selectPO.ComprobarCarrito(new List<string>(), "0,00")
                && !selectPO.BotonInscribirseActivo(),
                "Error: con el carrito vacio se puede seguir");
        }

        // 7. CREATE

        // en el create salen tus datos y el resumen de las clases (flujo basico)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_Paso5_SeMuestraElResumenYLosDatosDelUsuario()
        {
            IrAlCreateConPadel();

            //los datos de peter, la clase de pádel y el precio de sus 2 plazas
            var filasEsperadas = new List<string[]> {
                new string[] { clasePadel, deportePadel, nivelPadel }
            };

            Assert.True(createPO.ComprobarResumen(nombreCliente, apellidosCliente, dniCliente, emailCliente,
                filasEsperadas, "16,00"),
                "Error: el resumen no tiene los datos que tocan");
        }

        // quitar una clase en el create (FA2)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA2_QuitarClaseEnElResumen()
        {
            IrAlSelect();
            selectPO.AñadirClase(clasePadel, 2);
            selectPO.AñadirClase(claseTenis, 1);
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();

            //quito el tenis en el resumen
            createPO.QuitarClase(claseTenis);

            //se queda solo el pádel y el precio baja a 16
            var filasEsperadas = new List<string[]> {
                new string[] { clasePadel, deportePadel, nivelPadel }
            };
            Assert.True(createPO.ComprobarResumen(nombreCliente, apellidosCliente, dniCliente, emailCliente,
                filasEsperadas, "16,00"),
                "Error: no se ha quitado bien la clase del resumen");
        }

        // si no pones los datos del pago sale error y no guarda (FA4)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA4_FaltanDatosObligatorios_SaleError()
        {
            IrAlCreateConPadel();

            //relleno todo menos los datos del pago y le doy a guardar
            createPO.RellenarFormulario(telefonoCliente, metodoPago, "");
            createPO.PulsarGuardar();

            //sale el error y sigo en la misma pagina, no se ha guardado nada
            Assert.True(createPO.SaleErrorDeDatos() && _driver.Url.Contains("createinscripcion"),
                "Error: deja guardar sin los datos del pago");
        }

        // ir al select y volver sin perder lo escrito (FA5)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FA5_ModificarClasesSinPerderDatos()
        {
            IrAlCreateConPadel();
            createPO.EscribirObservaciones(clasePadel, observacionesPadel);

            //vuelvo al select y luego otra vez al create
            createPO.PulsarModificarClases();
            selectPO.EsperarPagina();
            selectPO.PulsarInscribirse();
            createPO.EsperarPagina();

            //sigue la misma clase con su precio y lo que habia escrito
            var filasEsperadas = new List<string[]> {
                new string[] { clasePadel, deportePadel, nivelPadel }
            };
            Assert.True(createPO.ComprobarResumen(nombreCliente, apellidosCliente, dniCliente, emailCliente,
                filasEsperadas, "16,00")
                && createPO.Observaciones(clasePadel) == observacionesPadel,
                "Error: al volver del select se ha perdido algo");
        }

        // si en el dialogo le das a no guardar, no se guarda nada (flujo basico)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_Paso6_CancelarElDialogoNoGuarda()
        {
            IrAlCreateConPadel();
            createPO.RellenarFormulario(telefonoCliente, metodoPago, datosPago);
            createPO.PulsarGuardar();
            createPO.CancelarDialogo();

            //se cierra el dialogo y sigo en el create
            Assert.True(createPO.DialogoCerrado() && _driver.Url.Contains("createinscripcion"),
                "Error: al cancelar el dialogo no se queda en el resumen");
        }

        // 8. FLUJO BASICO COMPLETO Y DETAILS

        // el flujo basico entero, de principio a fin
        // se inscribe de verdad y comprueba que en el details sale todo bien
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_CD_FB_InscripcionCompleta_SeMuestranLosDetalles()
        {
            IrAlCreateConPadel();
            createPO.EscribirObservaciones(clasePadel, observacionesPadel);
            createPO.RellenarFormulario(telefonoCliente, metodoPago, datosPago);

            //guardar y confirmar
            createPO.PulsarGuardar();
            createPO.ConfirmarDialogo();
            detailPO.EsperarPagina();

            //todos los datos de la inscripcion, la clase y lo que escribio en observaciones
            var filasEsperadas = new List<string[]> {
                new string[] { clasePadel, deportePadel }
            };
            Assert.True(detailPO.ComprobarDetalle(nombreCliente, apellidosCliente, dniCliente, emailCliente,
                metodoPago, "16,00", filasEsperadas)
                && detailPO.ObservacionesDe(clasePadel) == observacionesPadel,
                "Error: el detalle de la inscripcion no esta bien");
        }

        // si pones a mano un id de inscripcion que no existe sale error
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
