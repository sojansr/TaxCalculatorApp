using TaxCalculatorApp.Services.TaxRates;

namespace TaxCalculatorApp.Services.TaxEngine
{
    internal class NewRegimeEngine(ITaxRateService taxRateService) : INewRegimeEngine
    {
        public async Task<decimal> CalculateTaxAsync(decimal taxableIncome) 
        {
            var taxBrackets = await taxRateService.GetTaxRatesAsync();

            //Find the tax bracket that applies to the user
            var currentBracket = taxBrackets.First(_ => _.LowerLimit >= taxableIncome && _.UpperLimit <= taxableIncome);

            var deductionAppliedIncome = taxableIncome - currentBracket.Deduction;

            //If deducted income is less than or equal to the minimum limit of the first tax bracket, then no tax is applicable
            if (deductionAppliedIncome <= taxBrackets.Min(_ => _.UpperLimit))
            {
                return 0;
            }

            return deductionAppliedIncome * currentBracket.Rate;
        }
    }
}
