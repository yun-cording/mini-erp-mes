namespace ERP.Modules.Production.Services;

// OEE(설비종합효율) = 가동률 x 성능(속도)가동률 x 양품률.
// 표준 CAPA(WorkCenter.StandardCapacity)는 "시간당 표준 생산수량"으로 해석한다.
public static class OeeCalculator
{
    public readonly record struct OeeResult(decimal Availability, decimal Performance, decimal Quality, decimal Oee);

    public static OeeResult Calculate(
        decimal plannedMinutes,
        decimal downtimeMinutes,
        decimal standardCapacityPerHour,
        decimal producedQuantity,
        decimal goodQuantity)
    {
        var operatingMinutes = Math.Max(0m, plannedMinutes - downtimeMinutes);
        var availability = plannedMinutes <= 0 ? 0m : operatingMinutes / plannedMinutes;

        var expectedQuantity = standardCapacityPerHour * (operatingMinutes / 60m);
        var performance = expectedQuantity <= 0 ? 0m : producedQuantity / expectedQuantity;

        var quality = producedQuantity <= 0 ? 0m : goodQuantity / producedQuantity;

        return new OeeResult(availability, performance, quality, availability * performance * quality);
    }
}
