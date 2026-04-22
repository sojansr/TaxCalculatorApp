namespace TaxCalculatorApp.Domain.Brackets
{
    public record Bracket
    {
        public Regime Regime { get; init; }
        public decimal LowerLimit { get; init; }
        public decimal UpperLimit { get; init; }
        public decimal Rate { get; init; }
        public decimal Deduction { get; init; }
    }
}
