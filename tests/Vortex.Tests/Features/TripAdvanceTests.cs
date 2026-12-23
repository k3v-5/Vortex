using System;
using Xunit;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class TripAdvanceTests
{
    #region Pruebas de Políticas Multi-Tenant (Strategy Pattern)

    [Fact]
    public void DefaultPolicy_RequestUnderThreshold_DoesNotRequireDualAuth()
    {
        var policy = new DefaultTripAdvancePolicy();

        var requiresDual = policy.RequiresDualAuthorization(5000.0m, "MXN");

        requiresDual.Should().BeFalse();
    }

    [Fact]
    public void DefaultPolicy_RequestOverThreshold_RequiresDualAuth()
    {
        var policy = new DefaultTripAdvancePolicy();

        var requiresDual = policy.RequiresDualAuthorization(7500.0m, "MXN");

        requiresDual.Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_Company2_RequiresDualAuthOverThreshold()
    {
        var policy = new StrictProfileTripAdvancePolicy();

        policy.RequiresDualAuthorization(12000.0m, "MXN").Should().BeTrue();
        policy.RequiresDualAuthorization(600.0m, "USD").Should().BeTrue();
        policy.RequiresDualAuthorization(400.0m, "USD").Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_Company2_ProhibitsCashDisbursement()
    {
        var policy = new StrictProfileTripAdvancePolicy();

        policy.AllowCashDisbursement.Should().BeFalse();
        policy.RequiresCfdiXmlValidation.Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_Company2_RejectsExpenseWithoutCfdi()
    {
        var policy = new StrictProfileTripAdvancePolicy();
        var voucher = new TripExpenseVoucherExpense
        {
            ExpenseCategory = "ALIMENTOS",
            IsFiscalCfdi = false,
            TotalAmount = 250.0m,
            Currency = "MXN"
        };

        var (isValid, errorMessage) = policy.ValidateExpenseVoucher(voucher);

        isValid.Should().BeFalse();
        errorMessage.Should().Contain("prohíbe comprobaciones sin CFDI 4.0");
    }

    [Fact]
    public void SpecializedPolicy_Company2_RejectsInvalidCfdiUuid()
    {
        var policy = new StrictProfileTripAdvancePolicy();
        var voucher = new TripExpenseVoucherExpense
        {
            ExpenseCategory = "HOSPEDAJE",
            IsFiscalCfdi = true,
            CfdiUuid = "INVALID-UUID",
            TotalAmount = 800.0m,
            Currency = "MXN"
        };

        var (isValid, errorMessage) = policy.ValidateExpenseVoucher(voucher);

        isValid.Should().BeFalse();
        errorMessage.Should().Contain("UUID fiscal SAT válido de 36 caracteres");
    }

    [Fact]
    public void SpecializedPolicy_Company2_EnforcesLisrDailyFoodCap()
    {
        var policy = new StrictProfileTripAdvancePolicy();
        var voucher = new TripExpenseVoucherExpense
        {
            ExpenseCategory = "ALIMENTOS",
            IsFiscalCfdi = true,
            CfdiUuid = "12345678-1234-1234-1234-123456789012",
            TotalAmount = 950.0m,
            Currency = "MXN"
        };

        var (isValid, errorMessage) = policy.ValidateExpenseVoucher(voucher);

        isValid.Should().BeFalse();
        errorMessage.Should().Contain("tope fiscal deducible diario de LISR Art. 28");
    }

    [Fact]
    public void DefaultPolicy_AllowsFoodExpenseUnderLimit()
    {
        var policy = new DefaultTripAdvancePolicy();
        var voucher = new TripExpenseVoucherExpense
        {
            ExpenseCategory = "ALIMENTOS",
            IsFiscalCfdi = false,
            TotalAmount = 300.0m,
            Currency = "MXN"
        };

        var (isValid, _) = policy.ValidateExpenseVoucher(voucher);

        isValid.Should().BeTrue();
    }

    #endregion

    #region Pruebas de Validadores FluentValidation

    [Fact]
    public void TripAdvanceValidators_ValidateRequiredFields()
    {
        var reqValidator = new CreateTripAdvanceRequestValidator();
        var invalidReq = new CreateTripAdvanceRequestDto(0, "", 0, "", "", "", "EUR", 0m, 0m, 0m, 0m, 0m, 0m, 0m, null);

        var voucherValidator = new RegisterExpenseVoucherValidator();
        var invalidVoucher = new RegisterExpenseVoucherDto(0, "", true, "SHORT", "", null, null, DateTime.UtcNow, 0m, 0m, 0m, 0m, 0m, "MXN", 1m, false, null, null, null);

        var reqResult = reqValidator.Validate(invalidReq);
        var voucherResult = voucherValidator.Validate(invalidVoucher);

        reqResult.IsValid.Should().BeFalse();
        reqResult.Errors.Should().Contain(e => e.PropertyName == "AssignmentOrderId");
        reqResult.Errors.Should().Contain(e => e.PropertyName == "OperatorName");
        reqResult.Errors.Should().Contain(e => e.PropertyName == "Currency");

        voucherResult.IsValid.Should().BeFalse();
        voucherResult.Errors.Should().Contain(e => e.PropertyName == "CfdiUuid");
        voucherResult.Errors.Should().Contain(e => e.PropertyName == "VendorRfc");
        voucherResult.Errors.Should().Contain(e => e.PropertyName == "TotalAmount");
    }

    #endregion
}
