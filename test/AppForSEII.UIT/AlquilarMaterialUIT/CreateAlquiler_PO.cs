using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.AlquilarMaterialUIT
{
    public class CreateAlquiler_PO : PageObject
    {
        public CreateAlquiler_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        private By _nombreCliente = By.Id("NombreCliente");
        private By _tablaAlquilerMaterial = By.Id("TablaAlquilerMaterial");

        private IWebElement _nombreClienteIW() => _driver.FindElement(By.Id("NombreCliente"));
        private IWebElement _apellidoCliente() => _driver.FindElement(By.Id("Apellido"));
        private IWebElement _DNI() => _driver.FindElement(By.Id("DNI"));
        private IWebElement _Telefono() => _driver.FindElement(By.Id("Telefono"));
        private IWebElement _Fecha() => _driver.FindElement(By.Id("Fecha"));
        private IWebElement _metodoPago() => _driver.FindElement(By.Id("MetodoPago"));


        public void rellenarAlquiler(string nombre, string apellido, string dni, string telefono,string fecha, string metodoPago)
        {
            WaitForBeingVisible(_nombreCliente);
            _nombreClienteIW().Clear();
            _nombreClienteIW().SendKeys(nombre);

            _apellidoCliente().Clear();
            _apellidoCliente().SendKeys(apellido);

            _DNI().Clear();
            _DNI().SendKeys(dni);

            _Telefono().Clear();
            _Telefono().SendKeys(telefono);

            _Fecha().Clear();
            _Fecha().SendKeys(fecha);

            SelectElement select = new SelectElement(_metodoPago());
            select.SelectByText(metodoPago);

            Console.WriteLine("Nombre: " + _nombreClienteIW().GetAttribute("value"));
            Console.WriteLine("Apellido: " + _apellidoCliente().GetAttribute("value"));
            Console.WriteLine("DNI: " + _DNI().GetAttribute("value"));

        }

        public void botonAlquilar()
        {
            _driver.FindElement(By.Id("submit")).Click();
        }

        public void botonModificar()
        {
            _driver.FindElement(By.Id("ModificarAlquiler")).Click();
        }
        
        public bool CheckListAlquilerItems(List<string[]>expectedAlquilerItems)
        {
            return CheckBodyTable(expectedAlquilerItems, By.Id("TablaAlquilerMaterial"));
        }

        public bool CheckValidationError(string expectederror)
        {
            return _driver.PageSource.Contains(expectederror);
        }
    }
}