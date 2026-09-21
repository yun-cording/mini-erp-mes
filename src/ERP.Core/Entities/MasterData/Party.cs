namespace ERP.Core.Entities.MasterData;

// 거래처: 공급사/고객 공용 (구매·영업 공용)
public class Party
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public PartyType Type { get; set; }
    public string? BusinessRegistrationNumber { get; set; }
    public string? ContactName { get; set; }
    public string? PaymentTerms { get; set; }
    public decimal? CreditLimit { get; set; }
    public bool IsActive { get; set; } = true;
}

public enum PartyType
{
    Supplier,
    Customer,
    Both
}
