using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01128LegacyParityTests
{
    private readonly DbContextOptions<VortexDbContext> _dbOptions;

    public SubLotD01128LegacyParityTests()
    {
        _dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_D01128_{Guid.NewGuid()}")
            .Options;
    }

    [Fact]
    public async Task OrderAdditionalChargeAuthorization_ShouldAuthorizeAndGuardAgainstDuplicates()
    {
        using var context = new VortexDbContext(_dbOptions);
        var service = new CommercialAgreementsPricingService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<CommercialAgreementsPricingService>.Instance);

        var charge = new OrderAdditionalChargeAuthorizationRecord
        {
            CompanyId = 1,
            OrderId = 1001,
            OrderFolio = "ORD-1001",
            AdditionalChargeTypeCode = "ESTADIA",
            AdditionalChargeDescription = "Estadía en planta 4 horas extras",
            RequestedAmount = 2500.00m,
            AuthorizedAmount = 0m,
            CurrencyCode = "MXN",
            AuthorizationStatus = "PENDIENTE",
            RequestedBy = "operaciones"
        };
        context.OrderAdditionalChargeAuthorizationRecords.Add(charge);
        await context.SaveChangesAsync();

        // 1. Búsqueda
        var searchReq = new OrderAdditionalChargeAuthorizationSearchRequest(1, "PENDIENTE", "ORD-1001");
        var searchRes = await service.SearchOrderAdditionalChargeAuthorizationsLegacyAsync(searchReq);
        searchRes.IsSuccess.Should().BeTrue();
        searchRes.Value!.Items.Should().ContainSingle();

        // 2. Autorizar
        var authReq = new AuthorizeOrderAdditionalChargeRequest(charge.Id, 1, "AUTORIZAR", 2500.00m, "Aprobado por tráfico");
        var authRes = await service.AuthorizeOrderAdditionalChargeLegacyAsync(authReq, "gerenteComercial");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.Status.Should().Be("AUTORIZADO");
        authRes.Value.AuthorizedAmount.Should().Be(2500.00m);

        // 3. Candado de idempotencia
        var dupRes = await service.AuthorizeOrderAdditionalChargeLegacyAsync(authReq, "gerenteComercial");
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.Error.Should().Contain("ya fue procesada");
    }

    [Fact]
    public async Task CommercialQuoteAuthorization_ShouldAuthorizeBatchAndEnforceRules()
    {
        using var context = new VortexDbContext(_dbOptions);
        var service = new CommercialAgreementsPricingService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<CommercialAgreementsPricingService>.Instance);

        var q1 = new CommercialQuoteAuthorizationRecord
        {
            CompanyId = 1,
            QuoteFolio = "COT-2026-001",
            CustomerId = 50,
            CustomerName = "Aceros del Norte SA",
            OriginLocation = "Monterrey",
            DestinationLocation = "Querétaro",
            TotalFreightRate = 38000.00m,
            DiscountPercentage = 5.0m,
            NetFreightRate = 36100.00m,
            AuthorizationStatus = "PENDIENTE",
            RequestedBy = "ejecutivoVentas"
        };
        var q2 = new CommercialQuoteAuthorizationRecord
        {
            CompanyId = 1,
            QuoteFolio = "COT-2026-002",
            CustomerId = 51,
            CustomerName = "Bebidas Monterrey SA",
            OriginLocation = "Monterrey",
            DestinationLocation = "Guadalajara",
            TotalFreightRate = 42000.00m,
            DiscountPercentage = 0m,
            NetFreightRate = 42000.00m,
            AuthorizationStatus = "PENDIENTE",
            RequestedBy = "ejecutivoVentas"
        };
        context.CommercialQuoteAuthorizationRecords.AddRange(q1, q2);
        await context.SaveChangesAsync();

        // 1. Autorizar individual
        var authReq = new AuthorizeCommercialQuoteRequest(q1.Id, 1, "AUTORIZAR", "Tarifa autorizada para cliente recurrente");
        var authRes = await service.AuthorizeCommercialQuoteLegacyAsync(authReq, "directorComercial");
        authRes.IsSuccess.Should().BeTrue();

        // Candado: "LA COTIZACION YA FUE AUTORIZADA."
        var dupRes = await service.AuthorizeCommercialQuoteLegacyAsync(authReq, "directorComercial");
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.Error.Should().Be("LA COTIZACION YA FUE AUTORIZADA.");

        // 2. Batch authorize
        var batchReq = new BatchAuthorizeCommercialQuotesRequest(1, new List<long> { q2.Id }, "AUTORIZAR", "Autorización masiva");
        var batchRes = await service.BatchAuthorizeCommercialQuotesLegacyAsync(batchReq, "directorComercial");
        batchRes.IsSuccess.Should().BeTrue();
        batchRes.Value!.ProcessedCount.Should().Be(1);
    }

    [Fact]
    public async Task TripComplementaryExpense_ShouldRespectStatusTransitionsAndGuards()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new TreasuryService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            Mock.Of<Vortex.PacEmulator.Contracts.IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankAccountRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.ReconcileBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreatePaymentComplementRequest>>());

        var exp = new TripComplementaryExpenseAuthorizationRecord
        {
            CompanyId = 1,
            ExpenseTypeCode = "MANIOBRA",
            ExpenseConcept = "Descarga en bodega cliente",
            TripFolio = "VIAJE-5501",
            DispatchOrderFolio = "DSP-5501",
            UnitNumber = "TRK-101",
            OperatorEmployeeId = 202,
            OperatorName = "Juan Pérez",
            Amount = 1800.00m,
            AuthorizationStatus = "PENDIENTE",
            RequestedBy = "trafico"
        };
        context.TripComplementaryExpenseAuthorizationRecords.Add(exp);
        await context.SaveChangesAsync();

        // 1. Autorizar
        var authReq = new AuthorizeTripComplementaryExpenseRequest(exp.Id, 1, "AUTORIZAR", "Aprobado");
        var authRes = await service.AuthorizeTripComplementaryExpenseLegacyAsync(authReq, "auditorTesoreria");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.CurrentStatus.Should().Be("AUTORIZADO");

        // 2. Candado: "EL GASTO YA FUE AUTORIZADO."
        var dupRes = await service.AuthorizeTripComplementaryExpenseLegacyAsync(authReq, "auditorTesoreria");
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.Error.Should().Be("EL GASTO YA FUE AUTORIZADO.");
    }

    [Fact]
    public async Task EcmDownloadExpense_ShouldValidateDeductionAndPreventDuplicateAuth()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new FleetMasterService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            NullLogger<FleetMasterService>.Instance,
            Mock.Of<FluentValidation.IValidator<CreateUnitRequest>>(),
            Mock.Of<FluentValidation.IValidator<UpdateUnitRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateCompanyRequest>>(),
            Mock.Of<FluentValidation.IValidator<UpdateCompanyRequest>>());

        var ecm = new EcmDownloadExpenseAuthorizationRecord
        {
            CompanyId = 1,
            UnitNumber = "TRK-202",
            DownloadDate = DateTime.UtcNow,
            OperatorEmployeeId = 305,
            OperatorName = "Carlos Mendoza",
            OriginalExpenseAmount = 3200.00m,
            DeductibleExpenseAmount = 0m,
            AuthorizationStatus = "PENDIENTE",
            RequestedBy = "telematica"
        };
        context.EcmDownloadExpenseAuthorizationRecords.Add(ecm);
        await context.SaveChangesAsync();

        // 1. Autorizar
        var req = new AuthorizeEcmDownloadExpenseRequest(ecm.Id, 1, "AUTORIZAR", 3200.00m, "Exceso de ralentí validado");
        var res = await service.AuthorizeEcmDownloadExpenseLegacyAsync(req, "gerenteMantenimiento");
        res.IsSuccess.Should().BeTrue();
        res.Value!.CurrentStatus.Should().Be("AUTORIZADO");

        // 2. Candado: "Ya se habia autorizado este gasto anteriormente."
        var dupRes = await service.AuthorizeEcmDownloadExpenseLegacyAsync(req, "gerenteMantenimiento");
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.Error.Should().Be("Ya se habia autorizado este gasto anteriormente.");
    }

    [Fact]
    public async Task PerDiemViaticos_ShouldAuthorizeAndGuardStatus()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new TreasuryService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            Mock.Of<Vortex.PacEmulator.Contracts.IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankAccountRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.ReconcileBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreatePaymentComplementRequest>>());

        var viatico = new PerDiemViaticosAuthorizationRecord
        {
            CompanyId = 1,
            EmployeeId = 401,
            EmployeeName = "Roberto Gómez",
            TravelPurpose = "Capacitación operadores frontera Laredo",
            DepartureDate = DateTime.UtcNow.AddDays(1),
            ReturnDate = DateTime.UtcNow.AddDays(4),
            TransportMode = "AUTOBUS",
            RequestedAmount = 5500.00m,
            AuthorizedAmount = 0m,
            AuthorizationStatus = "PENDIENTE",
            RequestedBy = "recursosHumanos"
        };
        context.PerDiemViaticosAuthorizationRecords.Add(viatico);
        await context.SaveChangesAsync();

        // 1. Autorizar
        var req = new AuthorizePerDiemViaticosRequest(viatico.Id, 1, "AUTORIZAR", 5500.00m, "Viáticos autorizados");
        var res = await service.AuthorizePerDiemViaticosLegacyAsync(req, "tesoreroGeneral");
        res.IsSuccess.Should().BeTrue();
        res.Value!.CurrentStatus.Should().Be("AUTORIZADO");

        // 2. Candado: "El viático ya fue autorizado previamente."
        var dup = await service.AuthorizePerDiemViaticosLegacyAsync(req, "tesoreroGeneral");
        dup.IsSuccess.Should().BeFalse();
        dup.Error.Should().Be("El viático ya fue autorizado previamente.");
    }

    [Fact]
    public async Task ProcurementPurchaseOrder_ShouldAuthorizeAndEnforceIdempotency()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new CorporateGovernanceService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        var po = new ProcurementPurchaseOrderAuthorizationRecord
        {
            CompanyId = 1,
            PurchaseOrderFolio = "OC-2026-880",
            VendorId = 601,
            VendorName = "Filtros y Lubricantes del Centro SA",
            DestinationWarehouse = "Almacén Central Monterrey",
            PaymentTerms = "Crédito 30 días",
            InvoiceSeries = "A",
            InvoiceNumber = "9940",
            TotalAmount = 87500.00m,
            AuthorizationStatus = "PENDIENTE",
            RequestedBy = "jefeCompras"
        };
        context.ProcurementPurchaseOrderAuthorizationRecords.Add(po);
        await context.SaveChangesAsync();

        // 1. Autorizar
        var req = new AuthorizeProcurementPurchaseOrderRequest(po.Id, 1, "AUTORIZAR", "Compra refacciones autorizada");
        var res = await service.AuthorizeProcurementPurchaseOrderLegacyAsync(req, "directorFinanzas");
        res.IsSuccess.Should().BeTrue();
        res.Value!.CurrentStatus.Should().Be("AUTORIZADA");

        // 2. Candado: "La orden de compra ya fue autorizada."
        var dup = await service.AuthorizeProcurementPurchaseOrderLegacyAsync(req, "directorFinanzas");
        dup.IsSuccess.Should().BeFalse();
        dup.Error.Should().Be("La orden de compra ya fue autorizada.");
    }
}
