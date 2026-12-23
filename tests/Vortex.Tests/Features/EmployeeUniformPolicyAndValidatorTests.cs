using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class EmployeeUniformPolicyAndValidatorTests : EmployeeUniformTestBase
{
    [Fact]
    public void DefaultUniformPolicy_HasCorrectParameters()
    {
        var policy = new DefaultUniformPolicy();

        policy.DefaultIssuanceCycleMonths.Should().Be(6);
        policy.AnnualShoeQuota.Should().Be(1);
        policy.MissingItemDeductionRate.Should().Be(0.50m);
        policy.RequiresAntiCounterfeitPatch.Should().BeFalse();
        policy.MinimumReflectiveVestClass.Should().Contain("Clase 2");
        policy.IncludesReeferColdJacketByDefault.Should().BeFalse();
    }

    [Fact]
    public void StrictProfileUniformPolicy_HasCorrectParameters()
    {
        var policy = new StrictProfileUniformPolicy();

        policy.DefaultIssuanceCycleMonths.Should().Be(4);
        policy.AnnualShoeQuota.Should().Be(2);
        policy.MissingItemDeductionRate.Should().Be(1.00m);
        policy.RequiresAntiCounterfeitPatch.Should().BeTrue();
        policy.MinimumReflectiveVestClass.Should().Contain("Clase 3");
        policy.IncludesReeferColdJacketByDefault.Should().BeTrue();
    }

    [Fact]
    public void DefaultUniformPolicy_CalculatesMissingItemsPenaltyCorrectly()
    {
        var policy = new DefaultUniformPolicy();
        decimal missingCost = 1500.00m;

        decimal penalty = policy.CalculateMissingItemsPenalty(missingCost);

        penalty.Should().Be(750.00m);
    }

    [Fact]
    public void StrictProfileUniformPolicy_CalculatesMissingItemsPenaltyCorrectly()
    {
        var policy = new StrictProfileUniformPolicy();
        decimal missingCost = 1500.00m;

        decimal penalty = policy.CalculateMissingItemsPenalty(missingCost);

        penalty.Should().Be(1500.00m);
    }

    [Fact]
    public void DefaultUniformPolicy_CanRenewUniform_RespectsCycle()
    {
        var policy = new DefaultUniformPolicy();
        var lastIssuance = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        policy.CanRenewUniform(lastIssuance, new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc)).Should().BeFalse("4 meses no cumple el ciclo de 6 meses");
        policy.CanRenewUniform(lastIssuance, new DateTime(2026, 7, 2, 0, 0, 0, DateTimeKind.Utc)).Should().BeTrue("6+ meses cumple ciclo");
        policy.CanRenewUniform(null, DateTime.UtcNow).Should().BeTrue("Nuevo ingreso sin dotación previa puede recibir uniforme");
    }

    [Fact]
    public void StrictProfileUniformPolicy_CanRenewUniform_RespectsCycle()
    {
        var policy = new StrictProfileUniformPolicy();
        var lastIssuance = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        policy.CanRenewUniform(lastIssuance, new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc)).Should().BeFalse("3 meses no cumple el ciclo de 4 meses");
        policy.CanRenewUniform(lastIssuance, new DateTime(2026, 5, 2, 0, 0, 0, DateTimeKind.Utc)).Should().BeTrue("4+ meses cumple ciclo cuatrimestral");
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesUniformPolicyForDifferentCompanies()
    {
        var provider = CreateTestPolicyProvider();

        var policyEmpresa1 = provider.GetPolicy<IUniformPolicy>(1);
        var policyEmpresa2 = provider.GetPolicy<IUniformPolicy>(2);

        policyEmpresa1.Should().BeOfType<DefaultUniformPolicy>();
        policyEmpresa2.Should().BeOfType<StrictProfileUniformPolicy>();
    }

    [Fact]
    public async Task CreateUniformPpeItemValidator_FailsWhenRequiredFieldsMissing()
    {
        var validator = new CreateUniformPpeItemValidator();
        var invalidReq = new CreateUniformPpeItemRequest(
            "", "", UniformItemCategory.Camisa, "", 0m, 0, true, -1, -5, "", 0);

        var result = await validator.ValidateAsync(invalidReq);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.ItemCode));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.Name));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.UnitCost));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.StockQuantity));
    }

    [Fact]
    public async Task SaveEmployeeUniformProfileValidator_FailsWhenSizesMissing()
    {
        var validator = new SaveEmployeeUniformProfileValidator();
        var invalidReq = new SaveEmployeeUniformProfileRequest(
            0, "", "", "", "", "", "", "", "", null, 0);

        var result = await validator.ValidateAsync(invalidReq);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.EmployeeId));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.ShirtSize));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.ShoeSize));
    }

    [Fact]
    public async Task CreateUniformIssuanceOrderValidator_FailsWhenEmptyItems()
    {
        var validator = new CreateUniformIssuanceOrderValidator();
        var invalidReq = new CreateUniformIssuanceOrderRequest(
            101, "EMP-0101", "Juan Pérez", UniformIssuanceType.PeriodicaProgramada,
            "Patio Central", "USER1", "Observaciones", new List<CreateUniformIssuanceItemRequest>(), 1);

        var result = await validator.ValidateAsync(invalidReq);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.Items));
    }

    [Fact]
    public async Task CreateUniformReturnRecordValidator_FailsWhenNegativeCounts()
    {
        var validator = new CreateUniformReturnRecordValidator();
        var invalidReq = new CreateUniformReturnRecordRequest(
            101, "EMP-0101", "Juan Pérez", UniformReturnReason.BajaLaboralFiniquito,
            -1, -1, -1, -100m, false, "", UniformSecurityDisposition.DestruccionInsignias, null, 1);

        var result = await validator.ValidateAsync(invalidReq);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.TotalItemsExpected));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(invalidReq.MissingItemsCost));
    }
}
