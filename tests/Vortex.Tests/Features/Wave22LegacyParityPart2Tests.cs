using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave22LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave22Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L60ToL97_WorkshopSelfConsumptionYardCatalogsCgiTeamTiresAndClients_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var acct = new BankAccount(0, CompanyOne, "Banamex", "44332211", "002180004433221100", "Banco 22");
        ctx.BankAccounts.Add(acct);
        await ctx.SaveChangesAsync();

        var woSvc = new WorkshopService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());
        (await woSvc.RegisterSelfConsumptionOrPreventiveClassWave22Async(new FuelSelfConsumptionPreventiveTaskWave22Request(CompanyOne, "AUTOCONSUMO", "AUTO-01", 320m)))
            .IsSuccess.Should().BeTrue();

        var yardSvc = new YardManagementService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<YardManagementService>.Instance);
        (await yardSvc.ManageYardServiceOrDockCatalogWave22Async(new YardServiceAndDockCatalogWave22Request(CompanyOne, "MUELLE_DOCK", "DOCK-01", "Rampa Norte")))
            .IsSuccess.Should().BeTrue();

        var trSvc = new TreasuryService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.RegisterCgiCardOrTeamAdvanceWave22Async(new CgiAndTeamAdvanceCollectionWave22Request(CompanyOne, acct.Id, "TEAM-B1", 950m)))
            .IsSuccess.Should().BeTrue();

        var tireSvc = new TireManagementService(ctx, Mock.Of<ITenantContext>(), Mock.Of<ITenantPolicyProvider>());
        (await tireSvc.RegisterTireDamageClassificationWave22Async(new TireDamageClassificationWave22Request(CompanyOne, "CORTE_LATERAL", "Corte en costado")))
            .IsSuccess.Should().BeTrue();

        var comSvc = new CommercialAgreementsPricingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);
        (await comSvc.SaveCommercialClientRulesWave22Async(new CommercialClientRulesWave22Request(CompanyOne, 71, "Cliente Comercial 22", false)))
            .IsSuccess.Should().BeTrue();
        (await comSvc.SaveCommercialClientRulesWave22Async(new CommercialClientRulesWave22Request(CompanyOne, 71, "Cliente Comercial 22", false)))
            .Error.Should().Be("Elimine el registro anterior para poder guardar nuevamente.");
        (await comSvc.SaveCommercialClientRulesWave22Async(new CommercialClientRulesWave22Request(CompanyOne, 71, "Cliente Comercial 22", true)))
            .IsSuccess.Should().BeTrue();

        new CommercialClientRulesWave22RequestValidator()
            .Validate(new CommercialClientRulesWave22Request(CompanyOne, 0, "")).IsValid.Should().BeFalse();
    }
}
