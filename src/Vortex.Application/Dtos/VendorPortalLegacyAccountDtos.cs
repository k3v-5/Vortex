namespace Vortex.Application.Dtos;

public record VendorPortalLegacyAccountItemDto(
    int Id,
    int CompanyId,
    int VendorId,
    string VendorLegalName,
    string UserName,
    bool IsActive,
    bool HasPasswordSet,
    string Message
);

public record SaveVendorPortalLegacyAccountRequest(
    int Id,
    int CompanyId,
    int VendorId,
    string UserPortal,
    string Password,
    string? ContactName,
    string? ContactEmail,
    string? ContactPhone,
    string? User
);
