
namespace Crm.Api.Models;

public record LoginRequest(string Email, string Password);

public record LoginResponse(string Token, string Email, string Role);

public record CustomerRequest(
    string Name,
    string Email,
    string? Phone,
    string? Company,
    CustomerStatus Status);

public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);

public record Summary(int Total, int Leads, int Active, int Inactive);
