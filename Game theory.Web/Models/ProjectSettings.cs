public class ProjectSettings
{
    // Первоначальные инвестиции
    public double InitialInvestment { get; set; } = 1000000;

    // Годовая прибыль за фактор
    public double AnnualProfit { get; set; } = 200000;

    // Период расчёта
    public int ProjectYears { get; set; } = 5;

    // Ставка дисконтирования
    public double DiscountRate { get; set; } = 15;
}