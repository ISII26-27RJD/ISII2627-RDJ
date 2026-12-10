using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseClaseDeportiva
{
    //page object de la pagina del create (resumen, datos del usuario, pago y guardar)
    public class CreateInscripcionClaseDeportiva_PO : PageObject
    {
        private By _nombre = By.Id("Nombre");
        private By _apellidos = By.Id("Apellidos");
        private By _dni = By.Id("Dni");
        private By _email = By.Id("Email");
        private By _telefono = By.Id("Telefono");
        private By _metodoPago = By.Id("MetodoPago");
        private By _datosPago = By.Id("DatosPago");
        private By _botonGuardar = By.Id("Submit");
        private By _botonModificar = By.Id("ModificarClases");
        private By _precioTotal = By.Id("TotalPrice");
        private By _tablaClases = By.Id("TablaClasesInscritas");
        private By _erroresFormulario = By.Id("ValidationError");
        private By _mensajeError = By.Id("MessageError");
        private By _dialogo = By.Id("DialogOKSaveDelete");
        private By _botonNoGuardar = By.Id("Button_DialogCancel");

        public CreateInscripcionClaseDeportiva_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void EsperarPagina()
        {
            Reintentar.Hacer(() => WaitForBeingVisible(_botonGuardar));
            //espero a que carge el perfil del usuario (hasta que el dni tenga algo)
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            espera.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(_dni).GetAttribute("value")));
            Thread.Sleep(1500);
        }

        //los datos del usuario se sacan del value de los input que estan desactivados
        public string Nombre() => Reintentar.Hacer(() => _driver.FindElement(_nombre).GetAttribute("value") ?? "");
        public string Apellidos() => Reintentar.Hacer(() => _driver.FindElement(_apellidos).GetAttribute("value") ?? "");
        public string Dni() => Reintentar.Hacer(() => _driver.FindElement(_dni).GetAttribute("value") ?? "");
        public string Email() => Reintentar.Hacer(() => _driver.FindElement(_email).GetAttribute("value") ?? "");

        //si el perfil no trae telefono el campo se puede escribir, si lo trae no hace falta
        public void RellenarTelefonoSiHaceFalta(string telefono)
        {
            Reintentar.Hacer(() =>
            {
                var campo = _driver.FindElement(_telefono);
                if (campo.Enabled && string.IsNullOrWhiteSpace(campo.GetAttribute("value")))
                {
                    campo.SendKeys(telefono);
                }
            });
        }

        public void RellenarPago(string metodoPago, string datosPago)
        {
            Reintentar.Hacer(() => new SelectElement(_driver.FindElement(_metodoPago)).SelectByValue(metodoPago));
            Reintentar.Hacer(() =>
            {
                var campo = _driver.FindElement(_datosPago);
                campo.Clear();
                campo.SendKeys(datosPago);
            });
        }

        //busca la fila de la clase en la tabla del resumen
        private IWebElement FilaDeClase(string descripcion)
        {
            WaitForBeingVisible(_tablaClases);
            return _driver.FindElement(_tablaClases)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"))
                .First(fila => fila.Text.Contains(descripcion));
        }

        public void EscribirObservaciones(string descripcion, string observaciones)
        {
            Reintentar.Hacer(() =>
            {
                var campo = FilaDeClase(descripcion).FindElement(By.TagName("input"));
                campo.Clear();
                campo.SendKeys(observaciones);
                //salgo del campo para que blazor lo guarde
                campo.SendKeys(Keys.Tab);
            });
            Thread.Sleep(500);
        }

        public string Observaciones(string descripcion)
        {
            return Reintentar.Hacer(() => FilaDeClase(descripcion).FindElement(By.TagName("input")).GetAttribute("value") ?? "");
        }

        public void QuitarClase(string descripcion)
        {
            Reintentar.Hacer(() => FilaDeClase(descripcion).FindElement(By.TagName("button")).Click());
            Thread.Sleep(500);
        }

        public bool ComprobarTablaClases(List<string[]> filasEsperadas)
        {
            return Reintentar.Hacer(() => CheckBodyTable(filasEsperadas, _tablaClases));
        }

        public string PrecioTotal() => Reintentar.Hacer(() => _driver.FindElement(_precioTotal).Text);

        public void PulsarGuardar()
        {
            Reintentar.Hacer(() => _driver.FindElement(_botonGuardar).Click());
        }

        public void PulsarModificarClases()
        {
            Reintentar.Hacer(() => _driver.FindElement(_botonModificar).Click());
        }

        //cuando falta algo puede salir el error del formulario o el nuestro, vale cualquiera de los dos
        public bool SaleErrorDeDatos()
        {
            Thread.Sleep(1000);
            return Reintentar.Hacer(() =>
            {
                var errores = _driver.FindElements(_erroresFormulario).Concat(_driver.FindElements(_mensajeError));
                return errores.Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text));
            });
        }

        public bool SaleDialogo()
        {
            return Reintentar.Hacer(() =>
            {
                WaitForBeingVisible(_dialogo);
                return _driver.FindElement(_dialogo).Displayed;
            });
        }

        public void ConfirmarDialogo() => Reintentar.Hacer(() => PressOkModalDialog());

        public void CancelarDialogo()
        {
            Reintentar.Hacer(() =>
            {
                WaitForBeingVisible(_botonNoGuardar);
                _driver.FindElement(_botonNoGuardar).Click();
            });
            Thread.Sleep(500);
        }

        public bool DialogoCerrado() => !_driver.FindElements(_dialogo).Any();
    }
}
