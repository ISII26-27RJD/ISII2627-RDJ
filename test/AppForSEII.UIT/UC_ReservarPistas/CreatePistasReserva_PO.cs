using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AppForSEII.UIT.Shared;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_ReservarPistas
{
    public class CreatePistasReserva_PO : PageObject
    {
        // Localizadores de solo lectura del perfil del cliente
        private readonly By _clienteNombreBy = By.Id("ClienteNombre");
        private readonly By _clienteApellidosBy = By.Id("ClienteApellidos");
        private readonly By _clienteDniBy = By.Id("ClienteDNI");
        private readonly By _clienteEmailBy = By.Id("ClienteEmail");
        private readonly By _clienteTelefonoBy = By.Id("ClienteTelefono");

        // Localizadores del formulario de pago y acciones
        private readonly By _paymentMethodBy = By.Id("PaymentMethod");
        private readonly By _datosPagoBy = By.Id("DatosPago");
        private readonly By _submitButtonBy = By.Id("Submit");
        private readonly By _modifyPistasBy = By.Id("ModifyPistas");

        // Resumen, tabla, diálogo y mensajes de error
        private readonly By _totalPriceBy = By.Id("TotalPrice");
        private readonly By _tableOfReservaItemsBy = By.Id("TableOfReservaItems");
        private readonly By _validationErrorBy = By.Id("ValidationError");
        private readonly By _messageErrorBy = By.Id("MessageError");
        private readonly By _cancelModalDialogBy = By.Id("Button_DialogCancel");

        public CreatePistasReserva_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Comprueba que los 5 datos del perfil se cargan precargados desde GetClientePerfil
        public bool CheckClientProfile(string nombre, string apellidos, string dni, string email, string telefono)
        {
            WaitForBeingVisible(_clienteNombreBy);

            // En etiquetas <input> de HTML, el contenido se lee con GetAttribute("value"), no con .Text
            bool result = true;
            result = result && _driver.FindElement(_clienteNombreBy).GetAttribute("value") == nombre;
            result = result && _driver.FindElement(_clienteApellidosBy).GetAttribute("value") == apellidos;
            result = result && _driver.FindElement(_clienteDniBy).GetAttribute("value") == dni;
            result = result && _driver.FindElement(_clienteEmailBy).GetAttribute("value") == email;
            result = result && _driver.FindElement(_clienteTelefonoBy).GetAttribute("value") == telefono;
            return result;
        }

        public void FillInPaymentInfo(string paymentMethodText, string datosPago)
        {
            WaitForBeingVisible(_datosPagoBy);

            SelectElement selectElement = new SelectElement(_driver.FindElement(_paymentMethodBy));
            selectElement.SelectByText(paymentMethodText);

            var datosPagoInput = _driver.FindElement(_datosPagoBy);
            datosPagoInput.Clear();
            if (!string.IsNullOrEmpty(datosPago))
            {
                datosPagoInput.SendKeys(datosPago);
            }
            // Tab dispara el evento onchange para que Blazor actualice el StateContainer
            datosPagoInput.SendKeys(Keys.Tab);
        }

        public void FillInObservaciones(string nombrePista, string observaciones)
        {
            var rowBy = By.Id($"PistaData_{nombrePista}");
            WaitForBeingVisible(rowBy);

            var obsInput = _driver.FindElement(rowBy).FindElement(By.TagName("input"));
            obsInput.Clear();
            obsInput.SendKeys(observaciones);
            obsInput.SendKeys(Keys.Tab);
        }
        public string GetDatosPagoValue()
        {
            WaitForBeingVisible(_datosPagoBy);
            return _driver.FindElement(_datosPagoBy).GetAttribute("value") ?? "";
        }

        public string GetObservacionesValue(string nombrePista)
        {
            var rowBy = By.Id($"PistaData_{nombrePista}");
            WaitForBeingVisible(rowBy);
            return _driver.FindElement(rowBy).FindElement(By.TagName("input")).GetAttribute("value") ?? "";
        }

        public void RemovePista(string nombrePista)
        {
            var removeBy = By.Id($"removePista_{nombrePista}");
            WaitForBeingClickable(removeBy);
            _driver.FindElement(removeBy).Click();
        }

        public void PressFinalizar()
        {
            WaitForBeingClickable(_submitButtonBy);
            _driver.FindElement(_submitButtonBy).Click();
        }

        public void PressModifyPistas()
        {
            WaitForBeingClickable(_modifyPistasBy);
            _driver.FindElement(_modifyPistasBy).Click();
        }

        // PressOkModalDialog() ya viene heredado de PageObject.cs (pulsa Button_DialogOK) (NO ES NECESARIO AÑADIR EL METODO)
        public void PressCancelModalDialog()
        {
            WaitForBeingClickable(_cancelModalDialogBy);
            _driver.FindElement(_cancelModalDialogBy).Click();
        }

        public bool CheckListOfReservaItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfReservaItemsBy);
        }

        public bool CheckTotalPrice(string expectedPrice)
        {
            WaitForBeingVisible(_totalPriceBy);
            return _driver.FindElement(_totalPriceBy).Text.Contains(expectedPrice);
        }

        public string GetValidationError()
        {
            WaitForBeingVisible(_validationErrorBy);
            return _driver.FindElement(_validationErrorBy).Text;
        }

        public string GetMessageError()
        {
            WaitForBeingVisible(_messageErrorBy);
            return _driver.FindElement(_messageErrorBy).Text;
        }
    }//De la clase
}//DEl namespace