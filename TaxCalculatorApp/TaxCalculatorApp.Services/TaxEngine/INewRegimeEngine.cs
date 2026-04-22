namespace TaxCalculatorApp.Services.TaxEngine
{
    public interface INewRegimeEngine
    {
        Task<decimal> CalculateTaxAsync(decimal taxableIncome);
    }
}
