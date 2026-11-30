namespace ZumenSearch.Domain.Entities.Rent;

public enum ListingChargeFrequencyType { OneTime, Monthly, Yearly, ContractAndRenewal }

public sealed class ListingAdditionalCharge(string id, string name, long? amountYen, ListingChargeFrequencyType frequency)
{
    public string Id { get; } = string.IsNullOrWhiteSpace(id) ? throw new ArgumentException("Charge ID is required.", nameof(id)) : id;

    public string Name { get; private set; } = name;

    public long? AmountYen { get; private set; } = ValidateAmount(amountYen);

    public ListingChargeFrequencyType Frequency { get; private set; } = ValidateFrequency(frequency);

    public void SetName(string value) => Name = value;

    public void SetAmountYen(long? value) => AmountYen = ValidateAmount(value);

    public void SetFrequency(ListingChargeFrequencyType value) => Frequency = ValidateFrequency(value);

    private static long? ValidateAmount(long? value)
    {
        if (value is < 0 or > 1_000_000_000_000)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Charge amount must be between 0 and 1,000,000,000,000 yen.");
        }

        return value;
    }

    private static ListingChargeFrequencyType ValidateFrequency(ListingChargeFrequencyType value) =>
        Enum.IsDefined(value) ? value : throw new ArgumentOutOfRangeException(nameof(value), "Invalid charge frequency.");
}
