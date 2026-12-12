using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.AlquilarMaterialUIT
{
    public class DetailAlquiler_PO : PageObject
    {
        public DetailAlquiler_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public bool CheckAlquilerDetail(string nombreCliente, string apellidoCliente, string fecha, string metodoPago, string precioTotal)
        {
            WaitForBeingVisible(By.Id("PrecioTotal"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("Usuario")).Text.Contains(nombreCliente);
            result = result && _driver.FindElement(By.Id("Usuario")).Text.Contains(apellidoCliente);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotal);
            result = result && _driver.FindElement(By.Id("FechaCompra")).Text.Contains(fecha);

            return result;
        }

        public bool CheckAlquilerMateriales(List<string[]> expectedCompraBonos)
        {
            return CheckBodyTable(expectedCompraBonos, By.Id("MaterialesAlquilados"));
        }

    }
}