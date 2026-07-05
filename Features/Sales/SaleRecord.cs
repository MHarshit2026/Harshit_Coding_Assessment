namespace Harshit_Coding_Assessment.Features.Sales;

public class SaleRecord
{
    public int Id { get; set; }
    public int DrugId { get; set; }
    public string DrugName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime SoldAtUtc { get; set; }
}
