namespace Vortex.Application.Features.Payroll;

public record EmployerObligationCatalogItemDto(
    int Id,
    string PayrollCode,
    string ConceptName
);

public record ResolveEmployerContributionAccountResultDto(
    int AccountId,
    string AccountNumber,
    string AccountName
);

public record EmployerContributionAccountMapDto(
    int Id,
    int CompanyId,
    string PayrollCode,
    string Name,
    string DebitAccountNumber,
    int DebitAccountId,
    string CreditAccountNumber,
    int CreditAccountId,
    string Status,
    string Message
);

public record SaveEmployerContributionAccountMapRequest(
    int Id,
    int CompanyId,
    string PayrollCode,
    string Name,
    string DebitAccountNumber,
    string CreditAccountNumber,
    int? DebitAccountId,
    int? CreditAccountId,
    string? User
);
