using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave23LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave23Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L98ToL194_TreasuryComplementPettyCashAllyAgreementsInvoicesAndTires_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var acct = new BankAccount(0, CompanyOne, "BBVA", "77889900", "012180007788990011", "Banco 23");
        ctx.BankAccounts.Add(acct);
        var mov = new BankMovement(0, CompanyOne, 1, "COMP-23", "INGRESO", "COMPLEMENTO", 500m, "Comp", "REF23");
        ctx.BankMovements.Add(mov);
        var fund = new PettyCashFund { CompanyId = CompanyOne, FundCode = "CC-23", FundName = "Caja 23", AssignedLimitAmount = 8000m, CreatedBy = "seed" };
        ctx.PettyCashFunds.Add(fund);
        await ctx.SaveChangesAsync();

        var trSvc = new TreasuryService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.ManageComplementReconcileOrAccountingWave23Async(new TreasuryComplementReconcileAccountingWave23Request(CompanyOne, acct.Id, "DEPOSITOS", null, 1500m, "DEP-23")))
            .IsSuccess.Should().BeTrue();
        (await trSvc.ManageComplementReconcileOrAccountingWave23Async(new TreasuryComplementReconcileAccountingWave23Request(CompanyOne, acct.Id, "DELETE_COMPLEMENT", mov.Id, 0m, "COMP-23")))
            .Value.Should().Be("El registro se eliminó correctamente.");

        var pcSvc = new PettyCashService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await pcSvc.RecordExpenseVerificationOrCxpConceptWave23Async(new PettyCashExpenseVerificationWave23Request(CompanyOne, fund.Id, "VIATICOS", 420m, "ALIM")))
            .IsSuccess.Should().BeTrue();

        var comSvc = new CommercialAgreementsPricingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);
        (await comSvc.SaveAllyTollOrSaleAgreementConfigWave23Async(new AllyTollAgreementConfigWave23Request(CompanyOne, null, 1, "CAS1", 100m)))
            .Error.Should().Be("Es necesario seleccionar un Aliado.");
        (await comSvc.SaveAllyTollOrSaleAgreementConfigWave23Async(new AllyTollAgreementConfigWave23Request(CompanyOne, 1, null, "CAS1", 100m)))
            .Error.Should().Be("Es necesario seleccionar un convenio.");
        (await comSvc.SaveAllyTollOrSaleAgreementConfigWave23Async(new AllyTollAgreementConfigWave23Request(CompanyOne, 1, 1, "", 100m)))
            .Error.Should().Be("El campo caseta es obligatorio.");
        (await comSvc.SaveAllyTollOrSaleAgreementConfigWave23Async(new AllyTollAgreementConfigWave23Request(CompanyOne, 1, 1, "CAS-MTY", 0m)))
            .Error.Should().Be("El importe debe ser mayor a cero.");
        (await comSvc.SaveAllyTollOrSaleAgreementConfigWave23Async(new AllyTollAgreementConfigWave23Request(CompanyOne, 1, 1, "CAS-MTY", 350m)))
            .IsSuccess.Should().BeTrue();

        var invSvc = new InvoiceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());
        (await invSvc.SaveProviderConceptOrBulkDownloadWave23Async(new InvoiceProviderConceptBulkDownloadWave23Request(CompanyOne, "CONCEPTO_NC", "NC01", "Descuento")))
            .IsSuccess.Should().BeTrue();

        var tireSvc = new TireManagementService(ctx, Mock.Of<ITenantContext>(), Mock.Of<ITenantPolicyProvider>());
        (await tireSvc.ManageTireEntryConditionOrDamageWave23Async(new TireEntryConditionDamageWave23Request(CompanyOne, "DELETE", null, "C1", "Cond")))
            .Error.Should().Be("Debe seleccionar un registro para poder eliminarlo");
        (await tireSvc.ManageTireEntryConditionOrDamageWave23Async(new TireEntryConditionDamageWave23Request(CompanyOne, "ADD", null, "CE-23", "Entrada Optimas")))
            .Value.Should().Be("La condición de entrada se agregó correcamente");

        new AllyTollAgreementConfigWave23RequestValidator()
            .Validate(new AllyTollAgreementConfigWave23Request(CompanyOne, null, 1, "C", 10m)).IsValid.Should().BeFalse();
    }
}
