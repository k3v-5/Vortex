using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Integrations;

public class DomainServicesExternalIntegrationWiringTests
{
    [Fact]
    public async Task TelemetryService_SyncExternalPositions_PersistsFixAndAlert()
    {
        using var db = CreateDb(nameof(TelemetryService_SyncExternalPositions_PersistsFixAndAlert));
        var unit = new Unit
        {
            CompanyId = 1,
            EconomicNumber = "TRK-500",
            Vin = "1HGCM82633A004352",
            Plate = "55-AA-1B",
            Status = "DISPONIBLE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        };
        db.Units.Add(unit);
        await db.SaveChangesAsync();

        var client = new FakeTelemetryClient(unit.EconomicNumber);
        var svc = new TelemetryService(db, CreatePolicyProvider(), client);

        var res = await svc.SyncExternalPositionsAsync(new TelemetrySyncRequest(1, DateTime.UtcNow.AddHours(-1), DateTime.UtcNow, "TRK-500", "Samsara"));

        res.IsSuccess.Should().BeTrue();
        (await db.VehiclePositionFixes.CountAsync()).Should().Be(1);
        (await db.TelemetryAlertEvents.CountAsync()).Should().Be(1);
        var fix = await db.VehiclePositionFixes.SingleAsync();
        fix.UnitId.Should().Be(unit.Id);
        fix.ProviderName.Should().Be("Samsara");
    }

    [Fact]
    public async Task CarHaulerService_DispatchExternalEdiBatch_PersistsExternalEdiRecord()
    {
        using var db = CreateDb(nameof(CarHaulerService_DispatchExternalEdiBatch_PersistsExternalEdiRecord));
        var svc = new CarHaulerService(
            db, CreatePolicyProvider(),
            new InlineValidator<CreateCarHaulerCarrierRequest>(),
            new InlineValidator<CreateVehicleVinMasterRequest>(),
            new InlineValidator<UpdateVinDealershipDestinationRequest>(),
            new InlineValidator<BatchUpdateVinDealershipRequest>(),
            new InlineValidator<CreateCarHaulerLoadingAssignmentRequest>(),
            new InlineValidator<StowVinInCarrierRequest>(),
            new InlineValidator<UnstowVinFromCarrierRequest>(),
            new InlineValidator<CreateAiagDamageClaimRequest>(),
            new InlineValidator<ApproveDamageClaimQualityRequest>(),
            new InlineValidator<AssessDriverDamageLiabilityRequest>(),
            new InlineValidator<CreateVinDeliveryPreManifestRequest>(),
            new InlineValidator<CompleteVinDeliveryRequest>(),
            new FakeEdiClient());

        var res = await svc.DispatchExternalEdiBatchAsync(
            new EdiOutboundDispatchRequest(1, "HYUNDAI_MX", "214", "1001", "SHIP-1", ["KMHDU46D18U123456"]),
            "qa.tester");

        res.IsSuccess.Should().BeTrue();
        var rec = await db.ExternalEdiOrderLegacyRecords.SingleAsync();
        rec.EdiReference.Should().Be("EDI-TEST-001");
        rec.ClientName.Should().Be("HYUNDAI_MX");
    }

    [Fact]
    public async Task CorporateGovernanceService_SendWhatsAppRuleAlert_UsesConfiguredGroup()
    {
        using var db = CreateDb(nameof(CorporateGovernanceService_SendWhatsAppRuleAlert_UsesConfiguredGroup));
        db.UserValidationRuleWhatsAppGroupRecords.Add(new UserValidationRuleWhatsAppGroupRecord
        {
            CompanyId = 1,
            TargetUserId = 10,
            TargetUsername = "qa.tester",
            RuleCode = "EXCESO_VELOCIDAD",
            RuleDescription = "Alertas velocidad",
            WhatsAppGroupId = "120363000000@g.us",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TEST"
        });
        await db.SaveChangesAsync();

        var fakeMsg = new FakeMessagingClient();
        var tenant = new TenantContext();
        tenant.SetTenant(1, "TEST");
        var svc = new CorporateGovernanceService(db, CreatePolicyProvider(), tenant, NullLogger<CorporateGovernanceService>.Instance, fakeMsg);

        var res = await svc.SendWhatsAppRuleAlertAsync(1, "exceso_velocidad", "Unidad TRK-10 excedió límite.");

        res.IsSuccess.Should().BeTrue();
        fakeMsg.LastRequest!.RecipientOrGroupId.Should().Be("120363000000@g.us");
        fakeMsg.LastRequest.MessageText.Should().Be("Unidad TRK-10 excedió límite.");
    }

    [Fact]
    public async Task DomainServices_WithoutOptionalClients_FailHonestlyWithIntegrationNotConfigured()
    {
        using var db = CreateDb(nameof(DomainServices_WithoutOptionalClients_FailHonestlyWithIntegrationNotConfigured));
        var tenant = new TenantContext();
        tenant.SetTenant(1, "TEST");
        var policy = CreatePolicyProvider();

        var telemetry = new TelemetryService(db, policy);
        var tolls = new TollBoothAndIaveService(db, policy, tenant,
            new InlineValidator<CreateTollBoothMasterDto>(), new InlineValidator<ImportIaveTagTransactionDto>(),
            new InlineValidator<AuthorizeTollTransactionDto>(), new InlineValidator<ReconcileTollWithCfdiDto>(),
            new InlineValidator<RegisterTollDisputeDto>(), new InlineValidator<AssignTollToTripLiquidationDto>());
        var banking = new BankingTreasuryService(db, policy, tenant,
            new InlineValidator<CreateBankInternalTransferRequest>(), new InlineValidator<ImportBankStatementRequest>(),
            new InlineValidator<RegisterBankBeneficiaryAccountRequest>(), new InlineValidator<GenerateDisbursementLayoutRequest>(),
            new InlineValidator<CloseBankConciliationRequest>());
        var fuel = new FuelCardAndDieselVoucherService(db, policy, tenant,
            new InlineValidator<CreateElectronicFuelCardRequest>(), new InlineValidator<AssignFuelCardRequest>(),
            new InlineValidator<CreateDieselFuelVoucherRequest>(), new InlineValidator<CreateFuelDispensationReconciliationRequest>(),
            new InlineValidator<CreateManeuverYardVoucherRequest>());
        var routes = new RoutePlanningService(db, policy, tenant, NullLogger<RoutePlanningService>.Instance);

        (await telemetry.GetExternalUnitPositionAsync(1, "TRK-1")).ErrorCode.Should().Be("INTEGRATION_NOT_CONFIGURED");
        (await tolls.GetExternalTagBalanceAsync(1, "IMDM1")).ErrorCode.Should().Be("INTEGRATION_NOT_CONFIGURED");
        (await banking.VerifyExternalSpeiCepAsync(new SpeiCepVerifyRequest(1, DateTime.UtcNow, "KEY12345", "002", "012", "002180000118359710", 100m))).ErrorCode.Should().Be("INTEGRATION_NOT_CONFIGURED");
        (await fuel.GetExternalFuelCardBalanceAsync(1, "4915-1")).ErrorCode.Should().Be("INTEGRATION_NOT_CONFIGURED");
        (await routes.ReverseGeocodeExternalAsync(new MapsReverseGeocodeRequest(1, 19.43, -99.13))).ErrorCode.Should().Be("INTEGRATION_NOT_CONFIGURED");
    }

    private static ITenantPolicyProvider CreatePolicyProvider() =>
        new TenantPolicyProvider(new ServiceCollection().BuildServiceProvider());

    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>().UseInMemoryDatabase(name).Options;
        return new VortexDbContext(opts);
    }

    private sealed class FakeTelemetryClient(string unitCode) : ITelemetryIntegrationClient
    {
        public Task<Result<TelemetrySyncResult>> SyncPositionsAsync(TelemetrySyncRequest request, CancellationToken ct = default) =>
            Task.FromResult(Result<TelemetrySyncResult>.Success(new TelemetrySyncResult("Samsara", request.CompanyId, DateTime.UtcNow,
                [new TelemetryUnitPositionDto(unitCode, "Samsara", 20.58, -100.38, 92.0, 120.0, 150000.0, 70.0, 1400, 88.0, true, DateTime.UtcNow, "EXCESO_VELOCIDAD")])));

        public Task<Result<TelemetryUnitPositionDto>> GetUnitPositionAsync(int companyId, string code, string? provider = null, CancellationToken ct = default) =>
            throw new NotImplementedException();

        public Task<Result<TelemetryWebhookAckDto>> IngestWebhookPingAsync(TelemetryWebhookPingRequest request, CancellationToken ct = default) =>
            throw new NotImplementedException();
    }

    private sealed class FakeEdiClient : IEdiIntegrationClient
    {
        public Task<Result<EdiOutboundDispatchResult>> DispatchOutboundAsync(EdiOutboundDispatchRequest request, CancellationToken ct = default) =>
            Task.FromResult(Result<EdiOutboundDispatchResult>.Success(
                new EdiOutboundDispatchResult("EDI-TEST-001", "DISPATCHED", request.TransactionSet, "ISA*...~", DateTime.UtcNow, "HyundaiEdi")));

        public Task<Result<EdiInboundParseResult>> ParseInboundAsync(EdiInboundParseRequest request, CancellationToken ct = default) =>
            throw new NotImplementedException();

        public Task<Result<EdiBatchStatusDto>> GetBatchStatusAsync(int companyId, string batchId, string? provider = null, CancellationToken ct = default) =>
            throw new NotImplementedException();
    }

    private sealed class FakeMessagingClient : IInstantMessagingIntegrationClient
    {
        public WhatsAppSendRequest? LastRequest { get; private set; }

        public Task<Result<MessagingDispatchResult>> SendWhatsAppAsync(WhatsAppSendRequest request, CancellationToken ct = default)
        {
            LastRequest = request;
            return Task.FromResult(Result<MessagingDispatchResult>.Success(
                new MessagingDispatchResult("wamid.FAKE", "WHATSAPP", "QUEUED", request.RecipientOrGroupId, DateTime.UtcNow, "WhatsAppCloud")));
        }

        public Task<Result<MessagingDispatchResult>> SendSmsAsync(SmsSendRequest request, CancellationToken ct = default) =>
            throw new NotImplementedException();

        public Task<Result<MessagingDeliveryStatusDto>> GetMessageStatusAsync(int companyId, string messageId, string? provider = null, CancellationToken ct = default) =>
            throw new NotImplementedException();
    }
}
