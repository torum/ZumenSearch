namespace ZumenSearch.Domain.Entities.Rent.Parkings;

public sealed class ListingSummary(string id, string name)
{
    public string Id { get; } = id;
    public string Name { get; } = name;
}
