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

        
    }//De la clase
}//DEl namespace