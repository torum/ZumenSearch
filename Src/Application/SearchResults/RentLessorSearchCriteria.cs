using ZumenSearch.Domain.Enums;

namespace ZumenSearch.Application.SearchResults;

public sealed class RentLessorSearchCriteria
{
    public PersonKindType? PersonKind { get; set; }
    public string Keyword { get; set; } = string.Empty;
    public string NameLast { get; set; } = string.Empty;
    public string NameFirst { get; set; } = string.Empty;
    public string MobilePhoneNumber { get; set; } = string.Empty;
    public string NameCompany { get; set; } = string.Empty;
    public string NameCompanyType { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;

    public RentLessorSearchCriteria Clone() => (RentLessorSearchCriteria)MemberwiseClone();
}
