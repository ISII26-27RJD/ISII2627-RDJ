using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseClaseDeportiva
{
    // el page object de la pantalla del CREATE
    // es la pagina del resumen donde salen tus datos, rellenas el pago,
    // pones observaciones y le das a guardar
    public class CreateInscripcionClaseDeportiva_PO : PageObject
    {
        // 1. DONDE ESTA CADA COSA EN LA PAGINA
        // los ids son los que puse en CreateInscripcionClaseDeportiva.razor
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

        // 2. CONSTRUCTOR
        public CreateInscripcionClaseDeportiva_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // 3. ESPERAR A QUE CARGE
        // hay que esperar a que la api devuelva el perfil del usuario
        public void EsperarPagina()
        {
            WaitForBeingVisible(_botonGuardar);
            //espero a que carge el perfil del usuario (hasta que el dni tenga algo)
            var espera = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            espera.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(_dni).GetAttribute("value")));
            Thread.Sleep(1500);
        }

        // 4. LEER LOS DATOS DEL USUARIO
        // como son input desactivados el texto esta en "value", no en .Text
        public string Nombre() => _driver.FindElement(_nombre).GetAttribute("value") ?? "";
        public string Apellidos() => _driver.FindElement(_apellidos).GetAttribute("value") ?? "";
        public string Dni() => _driver.FindElement(_dni).GetAttribute("value") ?? "";
        public string Email() => _driver.FindElement(_email).GetAttribute("value") ?? "";

        // 5. RELLENAR EL FORMULARIO (telefono y pago)
        //si el perfil no trae telefono el campo se puede escribir, si lo trae no hace falta
        public void RellenarTelefonoSiHaceFalta(string telefono)
        {
            var campo = _driver.FindElement(_telefono);
            if (campo.Enabled && string.IsNullOrWhiteSpace(campo.GetAttribute("value")))
            {
                campo.SendKeys(telefono);
            }
        }

        public void RellenarPago(string metodoPago, string datosPago)
        {
            new SelectElement(_driver.FindElement(_metodoPago)).SelectByValue(metodoPago);
            var campo = _driver.FindElement(_datosPago);
            campo.Clear();
            campo.SendKeys(datosPago);
        }

        //rellena de una vez el telefono (si hace falta) y el pago
        public void RellenarFormulario(string telefono, string metodoPago, string datosPago)
        {
            RellenarTelefonoSiHaceFalta(telefono);
            RellenarPago(metodoPago, datosPago);
        }

        // 6. LA TABLA DE CLASES (observaciones y quitar, FA2)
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
            var campo = FilaDeClase(descripcion).FindElement(By.TagName("input"));
            campo.Clear();
            campo.SendKeys(observaciones);
            //salgo del campo para que blazor lo guarde
            campo.SendKeys(Keys.Tab);
            Thread.Sleep(1500);
        }

        public string Observaciones(string descripcion)
        {
            return FilaDeClase(descripcion).FindElement(By.TagName("input")).GetAttribute("value") ?? "";
        }

        public void QuitarClase(string descripcion)
        {
            FilaDeClase(descripcion).FindElement(By.TagName("button")).Click();
            Thread.Sleep(1500);
        }

        public bool ComprobarTablaClases(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaClases);
        }

        // 7. PRECIO Y BOTONES (guardar y modificar clases, FA5)
        public string PrecioTotal() => _driver.FindElement(_precioTotal).Text;

        //mira de una vez los datos del cliente, las clases de la tabla y el precio total
        //si le paso una clase, mira tambien que tenga esas observaciones
        public bool ComprobarResumen(string nombre, string apellidos, string dni, string email,
            List<string[]> filasEsperadas, string precioTotal, string? clase = null, string? observaciones = null)
        {
            bool result = true;
            result = result && Nombre() == nombre;
            result = result && Apellidos() == apellidos;
            result = result && Dni() == dni;
            result = result && Email() == email;
            result = result && ComprobarTablaClases(filasEsperadas);
            result = result && PrecioTotal().Contains(precioTotal);
            if (clase != null)
            {
                result = result && Observaciones(clase) == observaciones;
            }
            return result;
        }

        public void PulsarGuardar()
        {
            _driver.FindElement(_botonGuardar).Click();
        }

        public void PulsarModificarClases()
        {
            _driver.FindElement(_botonModificar).Click();
        }

        // 8. ERRORES (FA4 faltan datos obligatorios)
        //cuando falta algo puede salir el error del formulario o el nuestro, vale cualquiera de los dos
        public bool SaleErrorDeDatos()
        {
            Thread.Sleep(1500);
            var errores = _driver.FindElements(_erroresFormulario).Concat(_driver.FindElements(_mensajeError));
            return errores.Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text));
        }

        // 9. EL DIALOGO DE CONFIRMAR
        // es la ventanita que pregunta si quieres guardar o no
        public bool SaleDialogo()
        {
            WaitForBeingVisible(_dialogo);
            return _driver.FindElement(_dialogo).Displayed;
        }

        public void ConfirmarDialogo() => PressOkModalDialog();

        public void CancelarDialogo()
        {
            WaitForBeingVisible(_botonNoGuardar);
            _driver.FindElement(_botonNoGuardar).Click();
            Thread.Sleep(1500);
        }

        public bool DialogoCerrado() => !_driver.FindElements(_dialogo).Any();

        //el dialogo se ha cerrado y sigo en el resumen sin haber guardado
        //(miro la url porque si se guardara iria al details, y ahi tampoco hay dialogo)
        public bool DialogoCerradoSinGuardar()
        {
            return DialogoCerrado() && _driver.Url.Contains("createinscripcion");
        }
    }
}
