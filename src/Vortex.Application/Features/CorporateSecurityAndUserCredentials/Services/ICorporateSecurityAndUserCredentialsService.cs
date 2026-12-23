using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CorporateSecurityAndUserCredentials.Services;

public interface ICorporateSecurityAndUserCredentialsService
{

    Task<Result<CorporateSecurityKpiDto>> GetSecurityKpiSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<UserSecurityCredentialDto>> ChangeUserPasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
    Task<Result<UserSecurityCredentialDto>> AdminResetPasswordAsync(AdminResetPasswordRequest request, CancellationToken ct = default);
    Task<Result<string>> GenerateSingleUseTokenAsync(GenerateSingleUseTokenRequest request, CancellationToken ct = default);
    Task<Result<TokenValidationResultDto>> ValidateSingleUseTokenAsync(ValidateSingleUseTokenRequest request, CancellationToken ct = default);
    Task<Result<bool>> ConfirmUserEmailAsync(ConfirmEmailRequest request, CancellationToken ct = default);
    Task<Result<bool>> UnlockUserAccountAsync(UnlockAccountRequest request, CancellationToken ct = default);

    Task<Result<UserProfilePreferenceDto>> GetUserProfileAsync(int userId, int companyId, CancellationToken ct = default);
    Task<Result<UserProfilePreferenceDto>> UpdateUserProfileAsync(UpdateUserProfilePreferenceRequest request, CancellationToken ct = default);

    Task<Result<SystemEmailNotificationMessageDto>> SendEmailNotificationAsync(SendEmailNotificationRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<SystemEmailNotificationMessageDto>>> GetEmailNotificationsAsync(EmailNotificationFilterRequest filter, CancellationToken ct = default);

    Task<Result<CorporateFileRepositoryItemDto>> CreateFileRepositoryItemAsync(RegisterFileRepositoryItemRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CorporateFileRepositoryItemDto>>> GetFileRepositoryItemsAsync(FileRepositoryFilterRequest filter, CancellationToken ct = default);

    Task<Result<CompanyShareholderRecordDto>> CreateShareholderRecordAsync(CreateShareholderRecordRequest request, CancellationToken ct = default);
    Task<Result<CompanyShareholderRecordDto>> UpdateShareholderRecordAsync(UpdateShareholderRecordRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CompanyShareholderRecordDto>>> GetShareholdersAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<bool>> DeleteShareholderRecordAsync(int companyId, int id, CancellationToken ct = default);

    Task<Result<CorporateBranchBaseLocationDto>> CreateBranchBaseLocationAsync(CreateCorporateBranchBaseLocationRequest request, CancellationToken ct = default);
    Task<Result<CorporateBranchBaseLocationDto>> UpdateBranchBaseLocationAsync(UpdateCorporateBranchBaseLocationRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CorporateBranchBaseLocationDto>>> GetBranchBaseLocationsAsync(int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CorporateGroupCompanyDto>>> GetCorporateGroupCompaniesAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<StatusColorDefinitionDto>>> GetStatusColorDefinitionsAsync(int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<CompanyLogosLegacyResponseDto>> GetCompanyLogosLegacyAsync(int companyId, string requestUser, CancellationToken ct = default);
    Task<Result<UploadCompanyLogoLegacyResultDto>> UploadCompanyLogoLegacyAsync(UploadCompanyLogoLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyLogoLegacyAsync(int companyId, int id, string requestUser, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.UserPasswordUpdateContextLegacyDto>> GetUserPasswordUpdateContextLegacyAsync(int companyId, int userId, bool isActorAdmin, bool isActorAdminVortex, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UpdatePasswordLegacyResultDto>> UpdatePasswordLegacyAsync(Vortex.Application.Dtos.UpdatePasswordLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.EmailDomainConfirmationResultDto>> SendEmailConfirmationTokenLegacyAsync(Vortex.Application.Dtos.SendEmailDomainConfirmationRequest request, CancellationToken ct = default);
    Task<Result<bool>> ConfirmEmailByTokenLegacyAsync(Vortex.Application.Dtos.ConfirmEmailByTokenRequest request, CancellationToken ct = default);
}
