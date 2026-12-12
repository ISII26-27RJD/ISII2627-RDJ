using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.AlquilarMaterialUIT
{
    
    public class SelectMaterial_PO : PageObject
    {
        
        private By _botonAlquilar = By.Id("BotonAlquilar");
        private By _mostrarAlquilercart = By.Id("MostrarAlquilarcart");
        private By _filtroPrecio = By.Id("filtroPrecio");
        private By _filtroTipo = By.Id("filtroTipo");
        private By _buscarMateriales = By.Id("BuscarMateriales");
        private By _tablaMateriales = By.Id("TablaMateriales");
        private By _modal = By.Id("DialogOKSaveDelete");
        
        private IWebElement _botonAlquilarIW() => _driver.FindElement(_botonAlquilar);
        private IWebElement _mostrarAlquilarcartIW() => _driver.FindElement(_mostrarAlquilercart);
        private IWebElement _filtroPrecioIW() => _driver.FindElement(_filtroPrecio);
        private IWebElement _filtroTipoIW() => _driver.FindElement(_filtroTipo);
        private IWebElement _buscarMaterialesIW() => _driver.FindElement(_buscarMateriales);
         

        public SelectMaterial_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output){}

        public void FiltroMaterial(string precioFiltro, string tipoFiltro)
        {

            WaitForBeingVisible(_filtroPrecio);
            _filtroPrecioIW().Clear();
            _filtroPrecioIW().SendKeys(precioFiltro);

            WaitForBeingVisible(_filtroTipo);
            _filtroTipoIW().Clear();
            _filtroTipoIW().SendKeys(tipoFiltro);

            WaitForBeingClickable(_buscarMateriales);
            _buscarMaterialesIW().Click();

        }
        public void SelectMateriales(Dictionary<string, int> nombreMateriales)
        {
            foreach (var nombreMaterial in nombreMateriales)
            {
                string nombre = nombreMaterial.Key;
                string cantidad = nombreMaterial.Value.ToString();
                
                WaitForBeingVisible(By.Id($"cantidadComprar_{nombre}"));
                _driver.FindElement(By.Id($"cantidadComprar_{nombre}")).SendKeys(cantidad);
                WaitForBeingVisible(By.Id($"materialaComprar_{nombre}"));
                _driver.FindElement(By.Id($"materialaComprar_{nombre}")).Click();
            }
        }

        public void AlquilarMaterial()
        {
             WaitForBeingClickable(_botonAlquilar);
            _botonAlquilarIW().Click();
        }

        public void ModificarAlquilerCart(string nombre)
        {
            _mostrarAlquilarcartIW().Click();
            WaitForBeingVisible(By.Id($"removeMaterial_{nombre}"));
            _driver.FindElement(By.Id($"removeMaterial_{nombre}")).Click();
        }

        public bool CheckListaMateriales(List<string[]> expectedMateriales)
        {
            return  CheckBodyTable(expectedMateriales, _tablaMateriales);
        }

        public bool ChekAlquilerDisabled()
        {
            return !(_botonAlquilarIW().Enabled);
        }

        public bool CheckAlquilerCart(string precio)
        {
            return _mostrarAlquilarcartIW().Text.Contains(precio);
        }

        public bool CheckMessageErrorMaterialesNoDisponibles(string expectedError)
        {
            return _driver.PageSource.Contains(expectedError);
        }

        public bool CheckMessageError(string expectedError)
        {
            return CheckModalBodyText(expectedError, _modal);
        }
    }

}