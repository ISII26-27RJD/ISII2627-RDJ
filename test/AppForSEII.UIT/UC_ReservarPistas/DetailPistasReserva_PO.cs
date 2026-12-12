using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using AppForSEII.UIT.Shared;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_ReservarPistas
{
    public class DetailPistasReserva_PO : PageObject
    {
        // Localizadores exclusivos de DetailPistasParaReservar.razor
        private readonly By _tablaClienteDatosBy = By.Id("ReservaClienteDatos");
        private readonly By _tablaPistasReservadasBy = By.Id("PistasReservadas");

        private readonly By _clienteNombreBy = By.Id("ClienteNombre");
        private readonly By _clienteApellidosBy = By.Id("ClienteApellidos");
        private readonly By _clienteDniBy = By.Id("ClienteDNI");
        private readonly By _clienteEmailBy = By.Id("ClienteEmail");
        private readonly By _clienteTelefonoBy = By.Id("ClienteTelefono");
        private readonly By _fechaReservaBy = By.Id("FechaReserva");
        private readonly By _metodoPagoBy = By.Id("MetodoPago");
        private readonly By _totalPriceBy = By.Id("TotalPrice");
        private readonly By _errorsShownBy = By.Id("ErrorsShown");

        public DetailPistasReserva_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckReservaDetail(
            string nombre, string apellidos, string dni, string email, string telefono, DateTime fechaReserva, string metodoPagoEsperado, string precioTotal)
        {
            // Esperamos a elementos exclusivos de DETAILS (no a TotalPrice, esta también en POST)
            WaitForBeingVisible(_tablaClienteDatosBy);
            WaitForBeingVisible(_tablaPistasReservadasBy);

            bool result = true;
            result = result && CheckField(_clienteNombreBy, nombre, "Nombre");
            result = result && CheckField(_clienteApellidosBy, apellidos, "Apellidos");
            result = result && CheckField(_clienteDniBy, dni, "DNI");
            result = result && CheckField(_clienteEmailBy, email, "Email");
            result = result && CheckField(_clienteTelefonoBy, telefono, "Teléfono", exactMatch: true);
            result = result && CheckField(_fechaReservaBy, fechaReserva.ToString("dd/MM/yyyy"), "FechaReserva");
            result = result && CheckField(_metodoPagoBy, metodoPagoEsperado, "MetodoPago");
            result = result && CheckField(_totalPriceBy, precioTotal, "TotalPrice");

            return result;
        }

        private bool CheckField(By locator, string expected, string fieldName, bool exactMatch = false)
        {
            string actual = _driver.FindElement(locator).Text.Trim();
            bool ok = exactMatch
                ? string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase)
                : actual.Contains(expected, StringComparison.OrdinalIgnoreCase);

            if (!ok)
            {
                _output.WriteLine($"Error en DETAILS [{fieldName}]: esperado '{expected}', obtenido '{actual}'");
            }

            return ok;
        }

        public bool CheckListOfPistas(List<string[]> expectedPistas)
        {
            // CheckBodyTable inspecciona únicamente <tbody>, por lo que <tfoot> (esto se refiere al precio total) no interfiere
            return CheckBodyTable(expectedPistas, _tablaPistasReservadasBy);
        }

        public string GetErrorMessage()
        {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text;
        }

    }//De la clase
}//Del namespace