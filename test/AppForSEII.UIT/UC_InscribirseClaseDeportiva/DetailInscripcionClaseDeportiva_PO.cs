using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseClaseDeportiva
{
    // el page object de la pantalla del DETAILS
    // es la ultima pagina, la que sale despues de guardar con el resumen
    // de la inscripcion
    public class DetailInscripcionClaseDeportiva_PO : PageObject
    {
        // 1. DONDE ESTA CADA COSA EN LA PAGINA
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

        // 2. CONSTRUCTOR
        public DetailInscripcionClaseDeportiva_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // 3. ESPERAR A QUE CARGE
        public void EsperarPagina() => WaitForBeingVisible(_datosCliente);

        // 4. LEER LOS DATOS QUE SALEN
        // aqui si se usa .Text porque son celdas de una tabla normal
        public string Nombre() => _driver.FindElement(_nombre).Text;
        public string Apellidos() => _driver.FindElement(_apellidos).Text;
        public string Dni() => _driver.FindElement(_dni).Text;
        public string Email() => _driver.FindElement(_email).Text;
        public string MetodoPago() => _driver.FindElement(_metodoPago).Text;
        public string PrecioTotal() => _driver.FindElement(_precioTotal).Text;
        public string FechaInscripcion() => _driver.FindElement(_fechaInscripcion).Text;

        // 5. COMPROBAR LA TABLA Y LOS ERRORES
        public bool ComprobarTablaClases(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaClases);
        }

        //mira de una vez todos los datos de la inscripcion: cliente, pago, precio,
        //que la fecha sea la de hoy y las clases de la tabla
        //si le paso una clase, mira tambien que tenga esas observaciones
        public bool ComprobarDetalle(string nombre, string apellidos, string dni, string email,
            string metodoPago, string precioTotal, List<string[]> filasEsperadas,
            string? clase = null, string? observaciones = null)
        {
            WaitForBeingVisible(_datosCliente);
            bool result = true;
            result = result && Nombre() == nombre;
            result = result && Apellidos() == apellidos;
            result = result && Dni() == dni;
            result = result && Email() == email;
            result = result && MetodoPago() == metodoPago;
            result = result && PrecioTotal().Contains(precioTotal);
            result = result && FechaInscripcion().Contains(DateTime.Today.ToString("dd/MM/yyyy"));
            result = result && ComprobarTablaClases(filasEsperadas);
            if (clase != null)
            {
                result = result && ObservacionesDe(clase) == observaciones;
            }
            return result;
        }

        //las observaciones de una clase de la tabla (son la columna 6, la 5 empezando en 0)
        public string ObservacionesDe(string descripcion)
        {
            WaitForBeingVisible(_tablaClases);
            var fila = _driver.FindElement(_tablaClases)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"))
                .First(f => f.Text.Contains(descripcion));
            return fila.FindElements(By.TagName("td"))[5].Text;
        }

        public bool SaleError(string textoEsperado)
        {
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            return espera.Until(d => d.FindElement(_errores).Text.Contains(textoEsperado));
        }
    }
}
