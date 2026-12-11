using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseClaseDeportiva
{
    // ======================================================================
    // QUE ES ESTO: el "page object" de la pantalla del SELECT
    // un page object es una clase que sabe manejar UNA pagina de la web:
    // donde esta cada boton/campo y que hay que hacer para usarlos.
    // asi los tests no tienen que saber nada de ids ni de html, solo llaman
    // a metodos como BuscarClases() o AñadirClase() y ya
    // ======================================================================
    //page object de la pagina del select (la lista de clases con los filtros y el carrito)
    public class SelectClasesDeportivas_PO : PageObject
    {
        // ----- PARTE 1: DONDE ESTA CADA COSA EN LA PAGINA -----
        // cada By es como una "direccion" para encontrar un elemento.
        // el texto de dentro del By.Id es el id="..." que le puse en el .razor
        //los ids que tienen las cosas en SelectClasesDeportivas.razor
        private By _inputMonitor = By.Id("inputMonitor");
        private By _inputTipoDeporte = By.Id("inputTipoDeporte");
        private By _inputFromDate = By.Id("inputFromDate");
        private By _inputToDate = By.Id("inputToDate");
        private By _botonBuscar = By.Id("searchClases");
        private By _tablaClases = By.Id("TablaOfClases");
        private By _avisoNoHayClases = By.Id("NoClasesWarning");
        private By _errores = By.Id("ErrorsShown");
        private By _carrito = By.Id("InscripcionCart");
        private By _precioTotal = By.Id("TotalPrice");
        private By _botonQuitarTodas = By.Id("clearCart");
        private By _botonInscribirse = By.Id("inscribirseButton");

        // ----- PARTE 2: CONSTRUCTOR -----
        // solo le pasa el navegador (driver) y la salida de errores a la clase padre
        public SelectClasesDeportivas_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // ----- PARTE 3: ESPERAR A QUE CARGE -----
        //espera a que la pagina este cargada del todo (el carrito sale siempre)
        public void EsperarPagina()
        {
            Reintentar.Hacer(() => WaitForBeingVisible(_carrito));
            //blazor tarda un poco en estar listo para los clicks
            Thread.Sleep(1500);
        }

        // ----- PARTE 4: LOS FILTROS (flujo alternativo FA1) -----
        // escribe monitor, deporte y fechas y pulsa el boton de buscar
        //rellena los filtros y le da a buscar, si algo es null no lo toca
        public void BuscarClases(string? monitor, string? tipoDeporte, DateTime? desde, DateTime? hasta)
        {
            Reintentar.Hacer(() =>
            {
                var campoMonitor = _driver.FindElement(_inputMonitor);
                campoMonitor.Clear();
                if (monitor != null) campoMonitor.SendKeys(monitor);
            });

            Reintentar.Hacer(() =>
            {
                var campoDeporte = _driver.FindElement(_inputTipoDeporte);
                campoDeporte.Clear();
                if (tipoDeporte != null) campoDeporte.SendKeys(tipoDeporte);
            });

            if (desde != null) Reintentar.Hacer(() => InputDateInDatePicker(_inputFromDate, desde.Value));
            if (hasta != null) Reintentar.Hacer(() => InputDateInDatePicker(_inputToDate, hasta.Value));

            Reintentar.Hacer(() => _driver.FindElement(_botonBuscar).Click());
            Thread.Sleep(1000);
        }

        // ----- PARTE 5: COMPROBAR LO QUE SALE EN PANTALLA -----
        // estos metodos no hacen nada, solo miran y devuelven true/false o un texto
        // para que el test pueda hacer el Assert
        //mira que las filas de la tabla empiezen como le digo
        public bool ComprobarTablaClases(List<string[]> filasEsperadas)
        {
            return Reintentar.Hacer(() => CheckBodyTable(filasEsperadas, _tablaClases));
        }

        public bool SaleAvisoNoHayClases()
        {
            return Reintentar.Hacer(() =>
            {
                WaitForBeingVisible(_avisoNoHayClases);
                return _driver.FindElement(_avisoNoHayClases).Displayed;
            });
        }

        public bool SaleError(string textoEsperado)
        {
            return Reintentar.Hacer(() =>
            {
                WaitForBeingVisible(_errores);
                return _driver.FindElement(_errores).Text.Contains(textoEsperado);
            });
        }

        // ----- PARTE 6: EL CARRITO (añadir y quitar clases) -----
        // este es un metodo de ayuda privado, lo usan los de abajo
        //busca la fila de la tabla que tiene esa descripcion
        private IWebElement FilaDeClase(string descripcion)
        {
            WaitForBeingVisible(_tablaClases);
            return _driver.FindElement(_tablaClases)
                .FindElements(By.TagName("tr"))
                .First(fila => fila.Text.Contains(descripcion));
        }

        //elige las plazas en el desplegable de esa clase y le da a añadir
        public void AñadirClase(string descripcion, int plazas)
        {
            Reintentar.Hacer(() =>
            {
                var desplegable = new SelectElement(FilaDeClase(descripcion).FindElement(By.TagName("select")));
                desplegable.SelectByValue(plazas.ToString());
            });
            Thread.Sleep(500);

            //la fila se vuelve a pintar al cambiar las plazas, asi que la busco otra vez
            Reintentar.Hacer(() => FilaDeClase(descripcion).FindElement(By.TagName("button")).Click());
            Thread.Sleep(500);
        }

        public bool BotonAñadirActivo(string descripcion)
        {
            return Reintentar.Hacer(() => FilaDeClase(descripcion).FindElement(By.TagName("button")).Enabled);
        }

        //quita una clase del carrito con su boton de quitar
        public void QuitarClase(string descripcion)
        {
            Reintentar.Hacer(() => _driver.FindElement(_carrito)
                .FindElements(By.CssSelector("div.d-flex"))
                .First(l => l.Text.Contains(descripcion))
                .FindElement(By.TagName("button")).Click());
            Thread.Sleep(500);
        }

        public void QuitarTodas()
        {
            Reintentar.Hacer(() => _driver.FindElement(_botonQuitarTodas).Click());
            Thread.Sleep(500);
        }

        public string PrecioTotal()
        {
            return Reintentar.Hacer(() => _driver.FindElement(_precioTotal).Text);
        }

        public bool CarritoContiene(string descripcion)
        {
            return Reintentar.Hacer(() => _driver.FindElement(_carrito).Text.Contains(descripcion));
        }

        // ----- PARTE 7: EL BOTON DE INSCRIBIRSE (FA3 y pasar al create) -----
        public bool BotonInscribirseActivo()
        {
            return Reintentar.Hacer(() => _driver.FindElement(_botonInscribirse).Enabled);
        }

        public void PulsarInscribirse()
        {
            Reintentar.Hacer(() =>
            {
                WaitForBeingClickable(_botonInscribirse);
                _driver.FindElement(_botonInscribirse).Click();
            });
        }
    }
}
