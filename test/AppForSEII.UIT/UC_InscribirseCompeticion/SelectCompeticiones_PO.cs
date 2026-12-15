using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.UC_InscribirseCompeticion
{
    public class SelectCompeticiones_PO : PageObject
    {
        private readonly By _inputNombre = By.Id("inputNombre");
        private readonly By _inputTipoDeporte = By.Id("inputTipoDeporte");
        private readonly By _inputLugar = By.Id("inputLugar");
        private readonly By _botonBuscar = By.Id("searchCompeticiones");
        private readonly By _tabla = By.Id("TablaOfCompeticiones");
        private readonly By _aviso = By.Id("NoCompeticionesWarning");
        private readonly By _errores = By.Id("ErrorsShown");
        private readonly By _carrito = By.Id("InscripcionCart");
        private readonly By _precioTotal = By.Id("TotalPrice");
        private readonly By _botonInscribirse = By.Id("inscribirseButton");

        public SelectCompeticiones_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void EsperarPagina()
        {
            WaitForBeingVisible(_carrito);
            Thread.Sleep(1500);
        }

        public void Buscar(string? nombre, string? deporte, string? lugar)
        {
            Rellenar(_inputNombre, nombre);
            Rellenar(_inputTipoDeporte, deporte);
            Rellenar(_inputLugar, lugar);
            _driver.FindElement(_botonBuscar).Click();
            Thread.Sleep(1500);
        }

        private void Rellenar(By locator, string? valor)
        {
            var campo = _driver.FindElement(locator);
            campo.Clear();
            if (!string.IsNullOrWhiteSpace(valor))
                campo.SendKeys(valor);
        }

        public bool ComprobarTabla(List<string[]> filasEsperadas) =>
            CheckBodyTable(filasEsperadas, _tabla);

        public bool SaleAvisoSinResultados()
        {
            WaitForBeingVisible(_aviso);
            return _driver.FindElement(_aviso).Displayed;
        }

        public bool SaleError(string textoEsperado)
        {
            WaitForBeingVisible(_errores);
            return _driver.FindElement(_errores).Text.Contains(textoEsperado);
        }

        private IWebElement FilaDeCompeticion(string nombre)
        {
            WaitForBeingVisible(_tabla);
            return _driver.FindElement(_tabla)
                .FindElements(By.TagName("tr"))
                .First(fila => fila.Text.Contains(nombre));
        }

        public void AnadirCompeticion(string nombre)
        {
            var fila = FilaDeCompeticion(nombre);
            fila.FindElement(By.TagName("button")).Click();
            Thread.Sleep(1500);
        }

        public bool BotonAnadirActivo(string nombre) =>
            FilaDeCompeticion(nombre).FindElement(By.TagName("button")).Enabled;

        public bool CarritoContiene(string nombre) =>
            _driver.FindElement(_carrito).Text.Contains(nombre);

        public string PrecioTotal() => _driver.FindElement(_precioTotal).Text;

        public void QuitarCompeticion(string nombre)
        {
            var linea = _driver.FindElement(_carrito)
                .FindElements(By.CssSelector("div.d-flex"))
                .First(l => l.Text.Contains(nombre));
            linea.FindElement(By.TagName("button")).Click();
            Thread.Sleep(500);
        }

        public void QuitarTodas()
        {
            _driver.FindElement(By.Id("clearCart")).Click();
            Thread.Sleep(500);
        }

        public bool BotonInscribirseActivo() =>
            _driver.FindElement(_botonInscribirse).Enabled;

        public void PulsarInscribirse()
        {
            WaitForBeingClickable(_botonInscribirse);
            _driver.FindElement(_botonInscribirse).Click();
        }
    }
}
