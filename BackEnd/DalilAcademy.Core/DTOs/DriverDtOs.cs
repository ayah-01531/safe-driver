using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
    public record DriverResponse(int Id, string FullName, string Email, string PhoneNumber, string? PhotoUrl, string? LicenceNumber, double CurrentScore, RiskLevel RiskLevel);
    public record DriverQuery(int Page=1, int PageSize=10, string? Search=null,  string? SortBy=null, RiskLevel? RiskLevel=null,bool Desc = false);
}
