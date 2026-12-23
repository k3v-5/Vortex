using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.Validators;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Application.Features.SystemAdministration.Validators;
using Vortex.Application.Validators;

namespace Vortex.Api.Extensions;

internal static class ApiValidationWave1Extensions
{
    internal static IServiceCollection AddWave1Validators(this IServiceCollection services)
    {
        // Accounting
        services.AddScoped<IValidator<CreateChartOfAccountRequest>, CreateChartOfAccountValidator>();
        services.AddScoped<IValidator<GenerateTrialBalanceRequest>, GenerateTrialBalanceValidator>();
        services.AddScoped<IValidator<CreateAccountingVoucherRequest>, CreateAccountingVoucherValidator>();
        services.AddScoped<IValidator<ClosePeriodRequest>, ClosePeriodValidator>();
        services.AddScoped<IValidator<ReopenPeriodRequest>, ReopenPeriodValidator>();

        // Advanced Tires & RFID
        services.AddScoped<IValidator<CreateTireRfidPairingDto>, CreateTireRfidPairingValidator>();
        services.AddScoped<IValidator<RecordRfidScanDto>, RecordRfidScanValidator>();
        services.AddScoped<IValidator<CreateTireDismountRecordDto>, CreateTireDismountRecordValidator>();
        services.AddScoped<IValidator<CreateTireAxleWearAnalysisDto>, CreateTireAxleWearAnalysisValidator>();
        services.AddScoped<IValidator<CreateTireCasingRetreadEvaluationDto>, CreateTireCasingRetreadEvaluationValidator>();
        services.AddScoped<IValidator<CreateTireConditionCatalogDto>, CreateTireConditionCatalogValidator>();
        services.AddScoped<IValidator<SaveTireEntryConditionLegacyDto>, SaveTireEntryConditionLegacyValidator>();
        services.AddScoped<IValidator<CreateTireSizeSpecificationCatalogDto>, CreateTireSizeSpecificationCatalogValidator>();
        services.AddScoped<IValidator<CreateTireDamageTypeCatalogDto>, CreateTireDamageTypeCatalogValidator>();
        services.AddScoped<IValidator<CreateTireBrandModelCatalogDto>, CreateTireBrandModelCatalogValidator>();

        // Trip Incidents & SLAs
        services.AddScoped<IValidator<CreateTripOperationalIncidentDto>, CreateTripOperationalIncidentValidator>();
        services.AddScoped<IValidator<UpdateTripOperationalIncidentStatusDto>, UpdateTripOperationalIncidentStatusValidator>();
        services.AddScoped<IValidator<ResolveTripOperationalIncidentDto>, ResolveTripOperationalIncidentValidator>();
        services.AddScoped<IValidator<CreateCustomerIncidentNotificationDto>, CreateCustomerIncidentNotificationValidator>();
        services.AddScoped<IValidator<AcknowledgeCustomerNotificationDto>, AcknowledgeCustomerNotificationValidator>();
        services.AddScoped<IValidator<CreateCustomerSlaIncidentDto>, CreateCustomerSlaIncidentValidator>();
        services.AddScoped<IValidator<CreateTripIncidentTypeCatalogDto>, CreateTripIncidentTypeCatalogValidator>();

        // Corporate Security & Credentials
        services.AddScoped<IValidator<ChangePasswordRequest>, ChangePasswordRequestValidator>();
        services.AddScoped<IValidator<AdminResetPasswordRequest>, AdminResetPasswordRequestValidator>();
        services.AddScoped<IValidator<GenerateSingleUseTokenRequest>, GenerateSingleUseTokenRequestValidator>();
        services.AddScoped<IValidator<ValidateSingleUseTokenRequest>, ValidateSingleUseTokenRequestValidator>();
        services.AddScoped<IValidator<ConfirmEmailRequest>, ConfirmEmailRequestValidator>();
        services.AddScoped<IValidator<UnlockAccountRequest>, UnlockAccountRequestValidator>();
        services.AddScoped<IValidator<UpdateUserProfilePreferenceRequest>, UpdateUserProfilePreferenceRequestValidator>();
        services.AddScoped<IValidator<SendEmailNotificationRequest>, SendEmailNotificationRequestValidator>();
        services.AddScoped<IValidator<RegisterFileRepositoryItemRequest>, RegisterFileRepositoryItemRequestValidator>();
        services.AddScoped<IValidator<CreateShareholderRecordRequest>, CreateShareholderRecordRequestValidator>();
        services.AddScoped<IValidator<UpdateShareholderRecordRequest>, UpdateShareholderRecordRequestValidator>();
        services.AddScoped<IValidator<CreateCorporateBranchBaseLocationRequest>, CreateCorporateBranchBaseLocationRequestValidator>();
        services.AddScoped<IValidator<UpdateCorporateBranchBaseLocationRequest>, UpdateCorporateBranchBaseLocationRequestValidator>();

        // System Administration
        services.AddScoped<IValidator<CreateSystemModuleCommand>, CreateSystemModuleCommandValidator>();
        services.AddScoped<IValidator<CreateSecurityProfileCommand>, CreateSecurityProfileCommandValidator>();
        services.AddScoped<IValidator<CreateScreenPonderationCommand>, CreateScreenPonderationCommandValidator>();
        services.AddScoped<IValidator<CreateBroadcastNoticeCommand>, CreateBroadcastNoticeCommandValidator>();
        services.AddScoped<IValidator<CreateTechnicalDocumentationCommand>, CreateTechnicalDocumentationCommandValidator>();
        services.AddScoped<IValidator<RecordPageVisitCommand>, RecordPageVisitCommandValidator>();
        services.AddScoped<IValidator<UpdateConfigurationParameterCommand>, UpdateConfigurationParameterCommandValidator>();
        services.AddScoped<IValidator<ToggleValidationRuleCommand>, ToggleValidationRuleCommandValidator>();
        services.AddScoped<IValidator<CreateStatusColorCommand>, CreateStatusColorCommandValidator>();
        services.AddScoped<IValidator<PasswordRecoveryRequestCommand>, PasswordRecoveryRequestCommandValidator>();
        services.AddScoped<IValidator<AttachTrainingModulesRequest>, AttachTrainingModulesRequestValidator>();

        return services;
    }
}
