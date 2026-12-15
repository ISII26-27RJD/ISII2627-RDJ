using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseCompeticion
{
    public class DetailInscripcionCompeticion_PO : PageObject
    {
        private readonly By _datosCliente = By.Id("DatosCliente");
        private readonly By _nombre = By.Id("Nombre");
        private readonly By _apellidos = By.Id("Apellidos");
        private readonly By _dni = By.Id("Dni");
        private readonly By _email = By.Id("Email");
        private readonly By _telefono = By.Id("Telefono");
        private readonly By _metodoPago = By.Id("MetodoPago");
        private readonly By _precioTotal = By.Id("PrecioTotal");
        private readonly By _fechaInscripcion = By.Id("FechaInscripcion");
        private readonly By _tabla = By.Id("TablaCompeticionesInscritas");
        private readonly By _errores = By.Id("ErrorsShown");

        public DetailInscripcionCompeticion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void EsperarPagina() => WaitForBeingVisible(_datosCliente);

        public string Nombre() => _driver.FindElement(_nombre).Text;
        public string Apellidos() => _driver.FindElement(_apellidos).Text;
        public string Dni() => _driver.FindElement(_dni).Text;
        public string Email() => _driver.FindElement(_email).Text;
        public string Telefono() => _driver.FindElement(_telefono).Text;
        public string MetodoPago() => _driver.FindElement(_metodoPago).Text;
        public string PrecioTotal() => _driver.FindElement(_precioTotal).Text;
        public string FechaInscripcion() => _driver.FindElement(_fechaInscripcion).Text;

        public bool ComprobarTabla(List<string[]> filasEsperadas) =>
            CheckBodyTable(filasEsperadas, _tabla);

        public string TextoTabla() =>
            _driver.FindElement(_tabla).Text;

        public bool SaleError(string textoEsperado)
        {
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            return espera.Until(d => d.FindElement(_errores).Text.Contains(textoEsperado));
        }
    }
}
