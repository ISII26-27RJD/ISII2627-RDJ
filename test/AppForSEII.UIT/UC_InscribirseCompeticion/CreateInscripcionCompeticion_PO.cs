using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseCompeticion
{
    public class CreateInscripcionCompeticion_PO : PageObject
    {
        private readonly By _nombre = By.Id("Nombre");
        private readonly By _apellidos = By.Id("Apellidos");
        private readonly By _dni = By.Id("Dni");
        private readonly By _email = By.Id("Email");
        private readonly By _telefono = By.Id("Telefono");
        private readonly By _metodoPago = By.Id("MetodoPago");
        private readonly By _datosPago = By.Id("DatosPago");
        private readonly By _botonGuardar = By.Id("Submit");
        private readonly By _precioTotal = By.Id("TotalPrice");
        private readonly By _tabla = By.Id("TablaCompeticionesInscritas");
        private readonly By _erroresFormulario = By.Id("ValidationError");
        private readonly By _mensajeError = By.Id("MessageError");
        private readonly By _botonModificar = By.Id("ModificarCompeticiones");
        private readonly By _dialogo = By.Id("DialogOKSaveDelete");

        public CreateInscripcionCompeticion_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void EsperarPagina()
        {
            WaitForBeingVisible(_botonGuardar);
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            espera.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(_dni).GetAttribute("value")));
            Thread.Sleep(1000);
        }

        public string Nombre() => _driver.FindElement(_nombre).GetAttribute("value") ?? "";
        public string Apellidos() => _driver.FindElement(_apellidos).GetAttribute("value") ?? "";
        public string Dni() => _driver.FindElement(_dni).GetAttribute("value") ?? "";
        public string Email() => _driver.FindElement(_email).GetAttribute("value") ?? "";

        public void RellenarTelefonoSiHaceFalta(string telefono)
        {
            var campo = _driver.FindElement(_telefono);
            if (campo.Enabled && string.IsNullOrWhiteSpace(campo.GetAttribute("value")))
                campo.SendKeys(telefono);
        }

        public void RellenarPago(string metodoPago, string datosPago)
        {
            new SelectElement(_driver.FindElement(_metodoPago)).SelectByValue(metodoPago);
            var campo = _driver.FindElement(_datosPago);
            campo.Clear();
            campo.SendKeys(datosPago);
        }

        public string PrecioTotal() => _driver.FindElement(_precioTotal).Text;

        public bool ComprobarTabla(List<string[]> filasEsperadas) =>
            CheckBodyTable(filasEsperadas, _tabla);

        public void EscribirProblemasFisicos(string nombre, string texto)
        {
            WaitForBeingVisible(_tabla);
            var fila = _driver.FindElement(_tabla)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"))
                .First(r => r.Text.Contains(nombre));
            var campo = fila.FindElement(By.TagName("input"));
            campo.Clear();
            campo.SendKeys(texto);
            campo.SendKeys(Keys.Tab);
            Thread.Sleep(500);
        }

        public void QuitarCompeticion(string nombre)
        {
            WaitForBeingVisible(_tabla);
            var fila = _driver.FindElement(_tabla)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"))
                .First(r => r.Text.Contains(nombre));
            fila.FindElement(By.TagName("button")).Click();
            Thread.Sleep(1500);
        }

        public string ProblemasFisicos(string nombre)
        {
            WaitForBeingVisible(_tabla);
            var fila = _driver.FindElement(_tabla)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"))
                .First(r => r.Text.Contains(nombre));
            return fila.FindElement(By.TagName("input")).GetAttribute("value") ?? "";
        }

        public void PulsarModificarCompeticiones()
        {
            _driver.FindElement(_botonModificar).Click();
        }

        public void PulsarGuardar() => _driver.FindElement(_botonGuardar).Click();

        public bool SaleErrorDeDatos()
        {
            Thread.Sleep(1000);
            var errores = _driver.FindElements(_erroresFormulario).Concat(_driver.FindElements(_mensajeError));
            return errores.Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text));
        }

        public bool SaleDialogo() => _driver.FindElements(By.Id("DialogOKSaveDelete")).Any(e => e.Displayed);

        public void CancelarDialogo()
        {
            WaitForBeingVisible(By.Id("Button_DialogCancel"));
            _driver.FindElement(By.Id("Button_DialogCancel")).Click();
        }

        public void ConfirmarDialogo()
        {
            WaitForBeingVisible(By.Id("Button_DialogOK"));
            _driver.FindElement(By.Id("Button_DialogOK")).Click();
        }

        public bool DialogoCerrado() => !_driver.FindElements(_dialogo).Any();
    }
}
