using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AppForSEII.UIT.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.UC_ReservarPistas
{
    public class ListPistasParaReservar_PO : PageObject
    {
        // Localizadores exactos de ListPistasParaReservar.razor
    private readonly By _inputDeporteBy = By.Id("inputDeporte");
    private readonly By _inputFechaBy = By.Id("inputFecha");
    private readonly By _searchPistasBy = By.Id("searchPistas");

    private readonly By _tableOfPistasBy = By.Id("TablaOfPistas");
    private readonly By _reserveButtonBy = By.Id("reservePistasButton");
    private readonly By _totalPriceBy = By.Id("TotalPrice");

    private readonly By _errorsShownBy = By.Id("ErrorsShown");
    private readonly By _noPistasWarningBy = By.Id("NoPistasWarning");

    private IWebElement _inputDeporte() => _driver.FindElement(_inputDeporteBy);
    private IWebElement _searchPistasButton() => _driver.FindElement(_searchPistasBy);
    private IWebElement _reserveButton() => _driver.FindElement(_reserveButtonBy);

    public ListPistasParaReservar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
    {
    }

    // Si fechaReserva es null, mantiene fecha actual cargada por defecto
    public void FilterPistas(string deporteFilter, DateTime? fechaReserva = null)
    {
        WaitForBeingVisible(_inputDeporteBy);

        var deporteInput = _inputDeporte();
        deporteInput.Clear();
        if (!string.IsNullOrEmpty(deporteFilter))
        {
            deporteInput.SendKeys(deporteFilter);
        }

        if (fechaReserva.HasValue)
        {
            // Usa el helper heredado de PageObject.cs para <input type="date">
            // Si Google desordena formato, sustituye esto por:
            // _driver.FindElement(_inputFechaBy).SendKeys(fechaReserva.Value.ToString("ddMMyyyy"));
            InputDateInDatePicker(_inputFechaBy, fechaReserva.Value);
        }

        WaitForBeingClickable(_searchPistasBy);
        _searchPistasButton().Click();

        // Espera a que Blazor complete la llamada asíncrona de API y repinte el DOM
        System.Threading.Thread.Sleep(2000);
    }//De flter pistas

    public void SelectPistas(List<string> nombresPistas)
    {
        foreach (var nombre in nombresPistas)
        {
            var addButtonBy = By.Id($"pistaToReserve_{nombre}");
            WaitForBeingClickable(addButtonBy);
            _driver.FindElement(addButtonBy).Click();
        }
    }

    public void RemovePistaFromCart(string nombrePista)
    {
        var removeButtonBy = By.Id($"removePista_{nombrePista}");
        WaitForBeingClickable(removeButtonBy);
        _driver.FindElement(removeButtonBy).Click();
    }

    public void PressHacerReserva()
    {
        WaitForBeingClickable(_reserveButtonBy);
        _reserveButton().Click();
    }

    public bool CheckListOfPistas(List<string[]> expectedPistas)
    {
        return CheckBodyTable(expectedPistas, _tableOfPistasBy);
    }

    public bool CheckReserveButtonDisabled()
    {
        WaitForBeingVisible(_reserveButtonBy);
        return !_reserveButton().Enabled;
    }

    public bool CheckTotalPrice(string expectedPrice)
    {
        WaitForBeingVisible(_totalPriceBy);
        return _driver.FindElement(_totalPriceBy).Text.Contains(expectedPrice);
    }

    public bool CheckNoPistasAvailable(string expectedMessage)
    {
        WaitForBeingVisible(_noPistasWarningBy);
        return _driver.FindElement(_noPistasWarningBy).Text.Contains(expectedMessage);
    }

    public string GetErrorMessage()
    {
        WaitForBeingVisible(_errorsShownBy);
        return _driver.FindElement(_errorsShownBy).Text;
    }
    }//De la clase
    
}//Del namespace