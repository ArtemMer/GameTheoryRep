public class CalculationService
{
    private readonly Alternative[] alternatives =
    {
        new FullLocalization(),
        new ScrewdriverAssembly(),
        new Hybrid()
    };

    // Общие параметры проекта
    public ProjectSettings Settings { get; } = new ProjectSettings();

    // Получение всех стратегий
    public Alternative[] GetAlternatives()
    {
        return alternatives;
    }

    // Расчёт критерия Гурвица
    public double CalculateHurwicz(
        Alternative alternative,
        double annualProfit,
        double optimismCoefficient)
    {
        return alternative.CalculateHurwicz(
            annualProfit,
            optimismCoefficient);
    }
}