using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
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

public class Wave19LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave19Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2510ToL2551_SecurityScaleBillingWarehouseAndVoucherReviews_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        ctx.AccountsReceivableInvoices.Add(new AccountsReceivableInvoice
        {
            CompanyId = CompanyOne,
            InvoiceFolio = "FAC-19",
            FiscalUuid = "UUID-19",
            CustomerId = 5,
            CustomerName = "Cliente 19",
            TotalAmount = 8000m,
            OutstandingBalance = 3200m,
            CreatedBy = "seed"
        });
        ctx.CfdiCartaPorteDocuments.Add(new CfdiCartaPorteDocument
        {
            CompanyId = CompanyOne,
            Folio = "CCP-19",
            ClientName = "Cliente 19",
            CreatedBy = "seed"
        });
        ctx.WarehouseStockItems.Add(new WarehouseStockItem
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 1,
            ProductCode = "FIL-19",
            Description = "Filtro",
            CreatedBy = "seed"
        });
        ctx.WorkOrders.Add(new WorkOrder(CompanyOne, "OS-19", "PREVENTIVO", 1, "ECO-19", 1, "TALLER", 500, "Prev", null, "seed"));
        ctx.DieselFuelVouchers.Add(new DieselFuelVoucher
        {
            CompanyId = CompanyOne,
            Folio = "VD-19",
            UnitId = 1,
            UnitCode = "ECO-19",
            DriverId = 1,
            DriverFullName = "Op 19",
            CreatedBy = "seed"
        });
        ctx.PettyCashFunds.Add(new PettyCashFund { CompanyId = CompanyOne, FundCode = "CC-19", FundName = "Caja 19", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var govSvc = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.RequestPasswordRecoveryOrRegisterWave19Async(new PasswordRecoveryOrRegisterWave19Request(CompanyOne, "user@vortex.test", false, false)))
            .Error.Should().Be("favor de acercarse a su departamento de sistemas!");
        (await govSvc.RequestPasswordRecoveryOrRegisterWave19Async(new PasswordRecoveryOrRegisterWave19Request(CompanyOne, "user@vortex.test", false, true)))
            .Value.Should().Be("Solicitud enviada por correo");
        var scaleDoc = await govSvc.ManageDocumentScaleOrIsoReportWave19Async(new DocumentScaleIsoWave19Request(CompanyOne, "BASCULA", "BAS-19", 34500m));
        scaleDoc.IsSuccess.Should().BeTrue();
        (await govSvc.ManageDocumentScaleOrIsoReportWave19Async(new DocumentScaleIsoWave19Request(CompanyOne, "CONF", "BAS-19", null, true)))
            .IsSuccess.Should().BeTrue();

        var invSvc = new InvoiceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());
        (await invSvc.SaveClientStampingRequirementWave19Async(new ClientStampingRequirementWave19Request(CompanyOne, 5, "")))
            .Error.Should().Be("Por favor seleccione el subtipo de beneficiario.");
        (await invSvc.SaveClientStampingRequirementWave19Async(new ClientStampingRequirementWave19Request(CompanyOne, 5, "PROPIO")))
            .IsSuccess.Should().BeTrue();
        (await invSvc.SaveClientStampingRequirementWave19Async(new ClientStampingRequirementWave19Request(CompanyOne, 5, "PROPIO", ReplaceExisting: false)))
            .Error.Should().Be("Elimine el registro anterior para poder guardar nuevamente.");
        var fc = await invSvc.GetBillingForecastAndClientBalancesWave19Async(CompanyOne, 5);
        fc.Value!.TotalOutstandingBalance.Should().Be(3200m);

        var woSvc = new WorkshopService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());
        var rep = await woSvc.GetWarehousePreventiveAndDieselReportWave19Async(CompanyOne);
        rep.Value!.StockItemsCount.Should().Be(1);
        rep.Value!.PreventiveWorkOrdersCount.Should().Be(1);
        rep.Value!.DieselVouchersCount.Should().Be(1);

        var pcSvc = new PettyCashService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await pcSvc.ReviewPettyCashOrTravelVouchersWave19Async(new ReviewPettyCashOrTravelVouchersWave19Request(CompanyOne, "VIATICOS", true, Array.Empty<int>())))
            .Error.Should().Be("No se seleccionó ningun regristro.");
        (await pcSvc.ReviewPettyCashOrTravelVouchersWave19Async(new ReviewPettyCashOrTravelVouchersWave19Request(CompanyOne, "VIATICOS", true, new List<int> { 10, 11 })))
            .IsSuccess.Should().BeTrue();

        new ClientStampingRequirementWave19RequestValidator()
            .Validate(new ClientStampingRequirementWave19Request(CompanyOne, 5, "")).IsValid.Should().BeFalse();
    }
}
