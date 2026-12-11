using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseClaseDeportiva
{
    // ======================================================================
    // QUE ES ESTO: el page object de la pantalla del DETAILS
    // es la ultima pagina, la que sale despues de guardar con el resumen
    // de la inscripcion (paso 7 del caso de uso)
    // ======================================================================
    //page object de la pagina de detalles de la inscripcion
    public class DetailInscripcionClaseDeportiva_PO : PageObject
    {
        // ----- PARTE 1: DONDE ESTA CADA COSA EN LA PAGINA -----
        private By _datosCliente = By.Id("DatosCliente");
        private By _nombre = By.Id("Nombre");
        private By _apellidos = By.Id("Apellidos");
        private By _dni = By.Id("Dni");
        private By _email = By.Id("Email");
        private By _metodoPago = By.Id("MetodoPago");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _fechaInscripcion = By.Id("FechaInscripcion");
        private By _tablaClases = By.Id("TablaClasesInscritas");
        private By _errores = By.Id("ErrorsShown");

        // ----- PARTE 2: CONSTRUCTOR -----
        public DetailInscripcionClaseDeportiva_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // ----- PARTE 3: ESPERAR A QUE CARGE -----
        public void EsperarPagina() => Reintentar.Hacer(() => WaitForBeingVisible(_datosCliente));

        // ----- PARTE 4: LEER LOS DATOS QUE SALEN -----
        // aqui si se usa .Text porque son celdas de una tabla normal
        public string Nombre() => Reintentar.Hacer(() => _driver.FindElement(_nombre).Text);
        public string Apellidos() => Reintentar.Hacer(() => _driver.FindElement(_apellidos).Text);
        public string Dni() => Reintentar.Hacer(() => _driver.FindElement(_dni).Text);
        public string Email() => Reintentar.Hacer(() => _driver.FindElement(_email).Text);
        public string MetodoPago() => Reintentar.Hacer(() => _driver.FindElement(_metodoPago).Text);
        public string PrecioTotal() => Reintentar.Hacer(() => _driver.FindElement(_precioTotal).Text);
        public string FechaInscripcion() => Reintentar.Hacer(() => _driver.FindElement(_fechaInscripcion).Text);

        // ----- PARTE 5: COMPROBAR LA TABLA Y LOS ERRORES -----
        public bool ComprobarTablaClases(List<string[]> filasEsperadas)
        {
            return Reintentar.Hacer(() => CheckBodyTable(filasEsperadas, _tablaClases));
        }

        public bool SaleError(string textoEsperado)
        {
            return Reintentar.Hacer(() =>
            {
                WaitForBeingVisible(_errores);
                return _driver.FindElement(_errores).Text.Contains(textoEsperado);
            });
        }
    }
}
