using TaxCalculatorApp.Domain.Brackets;

namespace TaxCalculatorApp.Services.TaxRates
{
    public interface ITaxRateService
    {
        Task<IEnumerable<Bracket>> GetTaxRatesAsync();
    }
}
