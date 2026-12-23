using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    public static IEndpointRouteBuilder MapTreasuryEndpoints(this IEndpointRouteBuilder app)
    {
        var treasuryAccountsGroup = app.MapGroup("/api/v1/treasury/accounts")
            .WithTags("Treasury - Cuentas Bancarias");

        treasuryAccountsGroup.MapGet("/", async (
            int? companyId,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBankAccountsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetBankAccounts");

        treasuryAccountsGroup.MapGet("/{id:int}", async (
            int id,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBankAccountByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetBankAccountById");

        treasuryAccountsGroup.MapPost("/", async (
            CreateBankAccountRequest request,
            IValidator<CreateBankAccountRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<BankAccountDetailDto>.Failure(errors, "VALIDATION_FAILED"));
            }

            var result = await service.CreateBankAccountAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/treasury/accounts/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateBankAccount");

        treasuryAccountsGroup.MapGet("/{id:int}/health", async (
            int id,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAccountHealthAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("EvaluateAccountHealth");

        var treasuryMovementsGroup = app.MapGroup("/api/v1/treasury/movements")
            .WithTags("Treasury - Movimientos y Conciliación");

        treasuryMovementsGroup.MapGet("/", async (
            int? companyId,
            int? bankAccountId,
            string? status,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBankMovementsAsync(companyId, bankAccountId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetBankMovements");

        treasuryMovementsGroup.MapGet("/{id:int}", async (
            int id,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBankMovementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetBankMovementById");

        treasuryMovementsGroup.MapPost("/", async (
            CreateBankMovementRequest request,
            IValidator<CreateBankMovementRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<BankMovementDetailDto>.Failure(errors, "VALIDATION_FAILED"));
            }

            var result = await service.CreateBankMovementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/treasury/movements/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateBankMovement");

        treasuryMovementsGroup.MapPost("/{id:int}/reconcile", async (
            int id,
            ReconcileBankMovementRequest request,
            IValidator<ReconcileBankMovementRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<BankMovementDetailDto>.Failure(errors, "VALIDATION_FAILED"));
            }

            var result = await service.ReconcileMovementAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ReconcileBankMovement");

        var treasuryPaymentComplementsGroup = app.MapGroup("/api/v1/treasury/payment-complements")
            .WithTags("Treasury - Complementos de Pago SAT REP 2.0");

        treasuryPaymentComplementsGroup.MapGet("/", async (
            int? companyId,
            string? status,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPaymentComplementsAsync(companyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPaymentComplements");

        treasuryPaymentComplementsGroup.MapGet("/{id:int}", async (
            int id,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPaymentComplementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetPaymentComplementById");

        treasuryPaymentComplementsGroup.MapPost("/", async (
            CreatePaymentComplementRequest request,
            IValidator<CreatePaymentComplementRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<PaymentComplementDetailDto>.Failure(errors, "VALIDATION_FAILED"));
            }

            var result = await service.CreatePaymentComplementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/treasury/payment-complements/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreatePaymentComplement");

        treasuryPaymentComplementsGroup.MapPost("/{id:int}/stamp", async (
            int id,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.StampPaymentComplementAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("StampPaymentComplement");

        treasuryPaymentComplementsGroup.MapPost("/{id:int}/cancel", async (
            int id,
            string? motive,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelPaymentComplementAsync(id, motive ?? "02", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CancelPaymentComplement");

        MapBankAccountParityEndpoints(treasuryAccountsGroup);
        MapCashFlowExpenseCategoriesLegacyParityEndpoints(treasuryAccountsGroup);
        MapCashFlowIncomeCategoriesLegacyParityEndpoints(treasuryAccountsGroup);
        MapAccountToAccountTransfersLegacyParityEndpoints(treasuryAccountsGroup);
        MapSupplierLayoutPaymentsLegacyParityEndpoints(treasuryAccountsGroup);
        MapExternalAndLowesCardsLegacyParityEndpoints(treasuryAccountsGroup);
        MapD01105ExchangeRatesLegacyParityEndpoints(treasuryAccountsGroup);
        MapD01122SettledConceptsLegacyParity(treasuryAccountsGroup);
        MapD01123WorkerCardsAndAgingLegacyParity(treasuryAccountsGroup);
        MapD01124CxpApplicationsLegacyParity(treasuryAccountsGroup);
        MapD01125LowesCardsMassiveLegacyParity(treasuryAccountsGroup);
        MapD01126AuthorizationsLegacyParity(treasuryAccountsGroup);
        MapD01127VendorCxpAuthorizationLegacyParity(treasuryAccountsGroup);
        MapD01128ExpensesAuthorizationsLegacyParity(treasuryAccountsGroup);
        MapD01129SavingsBankContributionLegacyParity(treasuryAccountsGroup);
        MapD01130PettyCashAndExpensesLegacyParity(treasuryAccountsGroup);
        MapD01130DriverSettlementLegacyParity(treasuryAccountsGroup);
        MapD01131TreasuryLegacyParity(treasuryAccountsGroup);
        MapSubLotD01132TreasuryLegacyParityEndpoints(treasuryAccountsGroup);
        MapSubLotD01133BeneficiaryLegacyParity(treasuryAccountsGroup);
        MapSubLotD01135VendorAdvanceCancellationLegacyParity(treasuryAccountsGroup);
        MapSubLotD01136FuelDieselLegacyParity(treasuryAccountsGroup);
        MapSubLotD01138SatAccountsAndVouchersLegacyParity(treasuryAccountsGroup);
        MapSubLotD01140PaymentComplementBrowserLegacyParity(treasuryAccountsGroup);
        MapSubLotD01141VendorAndDepositsLegacyParity(treasuryAccountsGroup);
        MapSubLotD01141BankReconciliationLegacyParity(treasuryAccountsGroup);
        MapSubLotD01142CfdiExpenseAndCreditCardLegacyParity(treasuryAccountsGroup);
        MapSubLotD01142RefundAndSupervisorUnitsLegacyParity(treasuryAccountsGroup);
        MapSubLotD01144BeneficiaryCfdiXmlConfigLegacyParity(treasuryAccountsGroup);
        MapSubLotD01145SettlementRulesLegacyParity(treasuryAccountsGroup);
        MapSubLotD01147PaymentConfirmationLegacyParity(treasuryAccountsGroup);
        MapSubLotD01148ElectronicAccountingTrialBalanceLegacyParity(treasuryAccountsGroup);
        MapSubLotD01149ElectronicAccountingLegacyParity(treasuryAccountsGroup);
        MapSubLotD01150VendorReceiptVoucherLegacyParity(treasuryAccountsGroup);
        MapSubLotD01152DirectBankDepositsLegacyParity(treasuryAccountsGroup);
        MapSubLotD01153AuxiliaryAndVoucherOriginLegacyParity(treasuryAccountsGroup);
        MapSubLotD01154ClientDepositReturnLegacyParity(treasuryAccountsGroup);
        MapSubLotD01158SettlementEmailAndFinanceLegacyParity(treasuryAccountsGroup);
        MapSubLotD01159WeeklyCashFlowLegacyParity(treasuryAccountsGroup);
        MapD01163TravelExpenseInformativeLegacyParity(treasuryAccountsGroup);
        MapD01165SettlementsAndLedgerLegacyParity(treasuryAccountsGroup);
        MapD01166SettlementReportsAndMarginsLegacyParity(treasuryAccountsGroup);
        MapD01171PettyCashAuthLegacyParity(treasuryAccountsGroup);
        MapD01171PettyCashVouchersLegacyParity(treasuryAccountsGroup);
        MapD01171PettyCashReplenishmentLegacyParity(treasuryAccountsGroup);
        MapD01172BankMovementsLegacyParity(treasuryAccountsGroup);
        MapD01177MassPaymentsAndPolicyDepositsLegacyParity(treasuryAccountsGroup);
        MapD01178CxpInstallmentsLegacyParity(treasuryAccountsGroup);
        MapD01181UserBankAccountPermissionsLegacyParity(treasuryAccountsGroup);
        MapD01182AccountingPoliciesBrowseLegacyParity(treasuryAccountsGroup);
        MapD01199PettyCashClearanceReportLegacyParity(treasuryAccountsGroup);
        MapD01201BillingBalancesReportLegacyParity(treasuryAccountsGroup);
        MapD01202LogisticsBillingBalancesLegacyParity(treasuryAccountsGroup);
        MapWave02TreasuryReportsLegacyParity(treasuryAccountsGroup);
        MapWave03TransfersAndLitigationLegacyParity(treasuryAccountsGroup);
        MapWave07TreasuryEdiPickEndpoints(treasuryAccountsGroup);
        MapWave09TreasuryPickEndpoints(treasuryAccountsGroup);
        MapWave10TreasuryPickEndpoints(treasuryAccountsGroup);
        MapWave15TreasuryOtherEndpoints(treasuryAccountsGroup);
        MapWave16TreasuryOtherEndpoints(treasuryAccountsGroup);
        MapWave17TreasuryOtherEndpoints(treasuryAccountsGroup);
        MapWave18TreasuryOtherEndpoints(treasuryAccountsGroup);
        MapWave21TreasuryOtherEndpoints(treasuryAccountsGroup);
        MapWave22TreasuryOtherEndpoints(treasuryAccountsGroup);
        MapWave23TreasuryOtherEndpoints(treasuryAccountsGroup);
        MapWave25TreasuryOtherEndpoints(treasuryAccountsGroup);

        return app;
    }
}
