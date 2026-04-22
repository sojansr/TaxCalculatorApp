using TaxCalculatorApp.Domain.Brackets;

namespace TaxCalculatorApp.Services.TaxRates
{
    internal class TaxRateService : ITaxRateService
    {
        public async Task<IEnumerable<Bracket>> GetTaxRatesAsync() 
        { 
            return await Task.FromResult( new List<Bracket>() 
            {
                new Bracket() { Regime = Regime.NewRegime, LowerLimit = 0, UpperLimit = 400000, Rate = 0.0m, Deduction = 75000 },
                new Bracket() { Regime = Regime.NewRegime, LowerLimit = 400000, UpperLimit = 800000, Rate = 0.05m, Deduction = 75000 },
                new Bracket() { Regime = Regime.NewRegime, LowerLimit = 800000, UpperLimit = 1200000, Rate = 0.10m, Deduction = 75000 },
                new Bracket() { Regime = Regime.NewRegime, LowerLimit = 1200000, UpperLimit = 1600000, Rate = 0.15m, Deduction = 75000 },
                new Bracket() { Regime = Regime.NewRegime, LowerLimit = 1600000, UpperLimit = 2000000, Rate = 0.20m, Deduction = 75000 },
                new Bracket() { Regime = Regime.NewRegime, LowerLimit = 2000000, UpperLimit = 2400000, Rate = 0.25m, Deduction = 75000},
                new Bracket() { Regime = Regime.NewRegime, LowerLimit = 2400000, UpperLimit = Decimal.MaxValue, Rate = 0.30m, Deduction = 75000 }
            });
        }
    }
}
