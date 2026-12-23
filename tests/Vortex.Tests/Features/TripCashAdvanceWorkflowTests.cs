using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class TripCashAdvanceWorkflowTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TripCashAdvanceWorkflowTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private static TripCashAdvanceService CreateService(VortexDbContext context)
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<ITripCashAdvanceDisbursementPolicy>(1))
            .Returns(new DefaultTripCashAdvanceDisbursementPolicy());
        mock.Setup(p => p.GetPolicy<ITripCashAdvanceDisbursementPolicy>(2))
            .Returns(new StrictProfileTripCashAdvanceDisbursementPolicy());

        var logger = NullLogger<TripCashAdvanceService>.Instance;
        return new TripCashAdvanceService(context, mock.Object, logger);
    }

    [Fact]
    public async Task GenerateTreasuryBatch_ShouldGenerateLayoutAndDisburseItems()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var adv1 = new TripCashAdvanceDisbursement
        {
            CompanyId = 1,
            AdvanceNumber = "ADV-001",
            AssignmentOrderId = 401,
            TripReference = "VIAJE-401",
            OperatorId = 21,
            OperatorName = "Op 1",
            Amount = 2500.0m,
            DisbursementMethod = "SPEI",
            RecipientBank = "BBVA",
            RecipientAccount = "1234567890",
            Status = "AUTORIZADO"
        };
        var adv2 = new TripCashAdvanceDisbursement
        {
            CompanyId = 1,
            AdvanceNumber = "ADV-002",
            AssignmentOrderId = 402,
            TripReference = "VIAJE-402",
            OperatorId = 22,
            OperatorName = "Op 2",
            Amount = 3500.0m,
            DisbursementMethod = "SPEI",
            RecipientBank = "SANTANDER",
            RecipientAccount = "9876543210",
            Status = "AUTORIZADO"
        };
        context.TripCashAdvanceDisbursements.AddRange(adv1, adv2);
        await context.SaveChangesAsync();

        var batchRequest = new GenerateTreasuryLayoutBatchRequest(
            CompanyId: 1,
            BankCode: "BBVA",
            OriginAccountNumber: "0100987654",
            AdvanceIds: new List<int> { adv1.Id, adv2.Id },
            GeneratedBy: "TESORERIA_CENTRAL",
            Notes: "Lote de dispersión matutino"
        );

        var result = await service.GenerateTreasuryBatchAsync(batchRequest, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalAmount.Should().Be(6000.0m);
        result.Value.ItemCount.Should().Be(2);
        result.Value.Status.Should().Be("GENERADO");
        result.Value.LayoutPayload.Should().Contain("VTX-CASH-ADVANCE-SHA256");

        var updatedAdv1 = await context.TripCashAdvanceDisbursements.FindAsync(adv1.Id);
        updatedAdv1!.Status.Should().Be("DISPERSADO");
        updatedAdv1.TreasuryDisbursementBatchId.Should().Be(result.Value.Id);
    }

    [Fact]
    public async Task ConfirmBankDisbursement_ShouldReconcileBatchAndItems()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var batch = new TreasuryDisbursementBatch
        {
            CompanyId = 1,
            BatchFolio = "BATCH-20261015-001",
            BankCode = "BBVA",
            OriginAccountNumber = "0100987654",
            TotalAmount = 5000.0m,
            ItemCount = 1,
            Status = "GENERADO",
            GenerationToken = "TOKEN12345",
            GeneratedBy = "TESORERIA"
        };
        context.TreasuryDisbursementBatches.Add(batch);
        await context.SaveChangesAsync();

        var adv = new TripCashAdvanceDisbursement
        {
            CompanyId = 1,
            AdvanceNumber = "ADV-555",
            AssignmentOrderId = 501,
            TripReference = "VIAJE-501",
            OperatorId = 33,
            OperatorName = "Op 3",
            Amount = 5000.0m,
            DisbursementMethod = "SPEI",
            Status = "DISPERSADO",
            TreasuryDisbursementBatchId = batch.Id
        };
        context.TripCashAdvanceDisbursements.Add(adv);
        await context.SaveChangesAsync();

        var confirmRequest = new ApplyBankDisbursementConfirmationRequest(
            BatchId: batch.Id,
            BankResponseFolio: "SPEI-BBVA-ACK-998877",
            ProcessedAtUtc: DateTime.UtcNow,
            UpdatedBy: "BANCO_INTERFACE",
            Notes: "Dispersión confirmada por core bancario"
        );

        var result = await service.ConfirmBankDisbursementAsync(confirmRequest, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("CONCILIADO");
        result.Value.BankResponseFolio.Should().Be("SPEI-BBVA-ACK-998877");

        var updatedAdv = await context.TripCashAdvanceDisbursements.FindAsync(adv.Id);
        updatedAdv!.BankReference.Should().Be("SPEI-BBVA-ACK-998877");
    }

    [Fact]
    public async Task RequestVendorAdvance_ShouldValidateAndCreateForCompany1()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateVendorSubcontractorAdvanceRequest(
            CompanyId: 1,
            VendorId: 77,
            VendorBusinessName: "Autotransportes Fleteros del Norte SA de CV",
            AssignmentOrderId: 601,
            TripFolio: "VIAJE-601",
            BankName: "Banamex",
            BankAccountNumber: "002180012345678901",
            Clabe: "002180012345678901",
            Amount: 12000.0m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Notes: "Anticipo de flete permisionario 50%"
        );

        var result = await service.RequestVendorAdvanceAsync(request, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.AdvanceNumber.Should().StartWith("VADV-");
        result.Value.AuthorizationStatus.Should().Be("PENDIENTE");
        result.Value.Amount.Should().Be(12000.0m);
    }

    [Fact]
    public async Task RequestVendorAdvance_ShouldEnforce18DigitClabe_Company2()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var invalidClabeRequest = new CreateVendorSubcontractorAdvanceRequest(
            CompanyId: 2,
            VendorId: 99,
            VendorBusinessName: "Cross-Border Logistics Carrier LLC",
            AssignmentOrderId: 701,
            TripFolio: "VIAJE-VTXSEC-701",
            BankName: "Chase",
            BankAccountNumber: "12345",
            Clabe: "12345",
            Amount: 15000.0m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Notes: "Anticipo transfer"
        );

        var result = await service.RequestVendorAdvanceAsync(invalidClabeRequest, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("CLABE interbancaria válida de 18 dígitos");
    }

    [Fact]
    public async Task CalculateTeamDriverSplit_ShouldSplitEqually_UnderCtpat()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateTeamDriverAdvanceSettlementRequest(
            CompanyId: 2,
            AssignmentOrderId: 801,
            TripFolio: "VIAJE-TEAM-001",
            ConceptId: 5,
            ConceptName: "ANTICIPO_TEAM_DIESEL",
            PrimaryDriverId: 10,
            PrimaryDriverName: "Operador Titular",
            SecondaryDriverId: 11,
            SecondaryDriverName: "Operador Relevo",
            TotalAdvanceAmount: 10000.0m,
            PrimaryDriverSplitPercentage: 80.0m,
            SecondaryDriverSplitPercentage: 20.0m,
            Notes: "Deducción de viaje en equipo transfronterizo"
        );

        var result = await service.CreateTeamDriverSettlementAsync(request, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.PrimaryDriverDeductionAmount.Should().Be(5000.0m);
        result.Value.SecondaryDriverDeductionAmount.Should().Be(5000.0m);
    }

    [Fact]
    public async Task UpsertFixedPolicy_ShouldSaveAndCalculateTope()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new UpsertRouteFixedCashAdvancePolicyRequest(
            Id: null,
            CompanyId: 1,
            PolicyCode: "FX-MTY-NLD-T3",
            RouteId: 15,
            RouteName: "Monterrey - Nuevo Laredo",
            OriginCity: "Monterrey",
            DestinationCity: "Nuevo Laredo",
            VehicleTypeId: 1,
            VehicleTypeName: "TRACTOCAMION_T3S2",
            CargoType: "GENERAL",
            FixedAdvanceAmount: 4500.0m,
            MaxAdvanceAllowed: 6000.0m,
            Currency: "MXN",
            IsActive: true,
            Notes: "Tabulador fijo ruta frontera"
        );

        var result = await service.UpdateFixedPolicyAsync(request, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.FixedAdvanceAmount.Should().Be(4500.0m);
        result.Value.MaxAdvanceAllowed.Should().Be(6000.0m);

        var policies = await service.GetFixedPoliciesAsync(1, CancellationToken.None);
        policies.Value!.Should().HaveCount(1);
    }

    [Fact]
    public async Task GenerateCashAdvanceVoucher_ShouldProduceFormattedDigitalVoucher()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var advance = new TripCashAdvanceDisbursement
        {
            CompanyId = 1,
            AdvanceNumber = "ADV-20261015-8888",
            AssignmentOrderId = 999,
            TripReference = "VIAJE-999-EXPORT",
            OperatorId = 77,
            OperatorName = "Esteban Dido",
            Amount = 4500.0m,
            Currency = "MXN",
            DisbursementMethod = "CARD",
            RecipientBank = "EDENRED",
            RecipientAccount = "**** 8899",
            Status = "AUTORIZADO",
            AuthorizedBy = "DIRECTOR_LOGISTICA",
            AuthorizedAtUtc = DateTime.UtcNow,
            VoucherToken = "TOK-VALE-XYZ"
        };
        context.TripCashAdvanceDisbursements.Add(advance);
        await context.SaveChangesAsync();

        var result = await service.GenerateCashAdvanceVoucherAsync(advance.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Contain("VALE DE ANTICIPO OPERATIVO DE VIAJE");
        result.Value.Should().Contain("ADV-20261015-8888");
        result.Value.Should().Contain("TOK-VALE-XYZ");
        result.Value.Should().Contain("VTX-CASH-ADVANCE-SHA256");
    }
}
