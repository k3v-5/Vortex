using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01152ExecutiveBiAndDamagesTests
{
    private static (VortexDbContext Db, ExecutiveBiService ExecService, InvoiceService InvoiceSvc) CreateSut()
    {
        var db = new VortexDbContext(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01152_ExecInv_{Guid.NewGuid():N}")
            .Options);

        var execService = new ExecutiveBiService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            new Mock<IValidator<CreateKpiTargetRequest>>().Object,
            new Mock<IValidator<ResolveControlTowerAlertRequest>>().Object,
            NullLogger<ExecutiveBiService>.Instance);

        var invoiceSvc = new InvoiceService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            new Mock<IPacTimbradoService>().Object);

        return (db, execService, invoiceSvc);
    }

    [Fact]
    public async Task L794_And_L799_SatelliteCustodiesAndSatBulkDownloads_ShouldEnforceLifecycleRules()
    {
        var (_, execService, _) = CreateSut();

        var custody = await execService.UpsertSatelliteCustodyLegacyAsync(
            new UpsertSatellitePatrimonialCustodyLegacyRequest(1, null, "CUST-01", "BIT-900", "T-22", "Pedro Diaz", "Custodias Norte", "Guardia 1", "Samsara", "ESC-99", "MTY", "CDMX", DateTime.UtcNow, 4500m, "ACTIVA", "Ruta controlada", "ops"));
        custody.IsSuccess.Should().BeTrue();
        custody.Value!.ReleasedAtUtc.Should().BeNull();

        var released = await execService.UpsertSatelliteCustodyLegacyAsync(
            new UpsertSatellitePatrimonialCustodyLegacyRequest(1, custody.Value.Id, "CUST-01", "BIT-900", "T-22", "Pedro Diaz", "Custodias Norte", "Guardia 1", "Samsara", "ESC-99", "MTY", "CDMX", DateTime.UtcNow, 4500m, "LIBERADA", "Entrega OK", "ops"));
        released.IsSuccess.Should().BeTrue();
        released.Value!.ReleasedAtUtc.Should().NotBeNull();

        var satReq = await execService.SubmitSatBulkDownloadLegacyAsync(
            new SubmitSatBulkDownloadLegacyRequest(1, "VTX180101AAA", "Recibidos", "CFDI", DateTime.UtcNow.AddDays(-7), DateTime.UtcNow, "fiscal"));
        satReq.IsSuccess.Should().BeTrue();
        satReq.Value!.Status.Should().Be("SOLICITADA");

        var badComplete = await execService.CompleteSatBulkDownloadLegacyAsync(
            new CompleteSatBulkDownloadLegacyRequest(1, satReq.Value.Id, "TERMINADA", 1, 15, "", null, "fiscal"));
        badComplete.IsSuccess.Should().BeFalse();
        badComplete.ErrorCode.Should().Be("PACKAGE_TOKEN_REQUIRED");

        var completed = await execService.CompleteSatBulkDownloadLegacyAsync(
            new CompleteSatBulkDownloadLegacyRequest(1, satReq.Value.Id, "TERMINADA", 1, 15, "PKG-SAT-01", null, "fiscal"));
        completed.IsSuccess.Should().BeTrue();
        completed.Value!.CfdiCount.Should().Be(15);
    }

    [Fact]
    public async Task L795_TransitDamages_ShouldCountByVinAndEnforceSupervisorCommentPermission()
    {
        var (_, _, invoiceSvc) = CreateSut();

        var d1 = await invoiceSvc.RegisterVehicleTransitDamageLegacyAsync(
            new RegisterVehicleTransitDamageLegacyRequest(1, "Nissan", "BAJIO", 501, "BIT-1", "CP-1", "MAD-01", "Operador", "3N1AB7AP0HY000001", "Sentra", "Operativo", "Puerta", "Rayon", "Media", "Izquierdo", "Puerta Delantera", "Rama", 1500m, "sup1"));
        d1.IsSuccess.Should().BeTrue();

        var d2 = await invoiceSvc.RegisterVehicleTransitDamageLegacyAsync(
            new RegisterVehicleTransitDamageLegacyRequest(1, "Nissan", "BAJIO", 501, "BIT-1", "CP-1", "MAD-01", "Operador", "3N1AB7AP0HY000001", "Sentra", "Origen", "Facia", "Abolladura", "Leve", "Frontal", "Defensa", "Origen planta", 0m, "sup1"));
        d2.IsSuccess.Should().BeTrue();
        d2.Value!.VinDamageCount.Should().Be(2);

        var forbidden = await invoiceSvc.UpdateVehicleDamageCommentLegacyAsync(
            new UpdateVehicleDamageCommentLegacyRequest(1, d1.Value.Id, false, "Autorizado sin cargo", null, "user"));
        forbidden.IsSuccess.Should().BeFalse();
        forbidden.ErrorCode.Should().Be("COMMENT_CAPTURE_FORBIDDEN");

        var updated = await invoiceSvc.UpdateVehicleDamageCommentLegacyAsync(
            new UpdateVehicleDamageCommentLegacyRequest(1, d1.Value.Id, true, "Procede reclamo aseguradora", "RESUELTO", "sup1"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.RowColorHex.Should().Be("#16A34A");
    }

    [Fact]
    public async Task L796_CrmExecutiveDashboard_ShouldAggregateRealQuotesContactsTasksAndGoals()
    {
        var (db, execService, _) = CreateSut();
        var now = DateTime.UtcNow;

        db.CrmSalesQuotationRecords.Add(new CrmSalesQuotationRecord
        {
            CompanyId = 1, CrmClientId = 10, ClientName = "Cli", ClientRfc = "AAA010101AAA",
            QuoteDateUtc = now, CurrencyCode = "PESOS", ExchangeRate = 1m, Description = "Cot1",
            Subtotal = 25000m, IvaAmount = 4000m, RetentionAmount = 1000m, TotalAmount = 28000m, Status = "ACTIVO"
        });
        db.CrmContactDirectoryRecords.Add(new CrmContactDirectoryRecord
        {
            CompanyId = 1, CrmCompanyId = 10, CrmCompanyName = "Cli", ContactName = "Nuevo Prospecto", ContactType = "PROSPECTO", IsActive = true
        });
        db.CrmContactTaskFollowUpRecords.Add(new CrmContactTaskFollowUpRecord
        {
            CompanyId = 1, CrmContactId = 1, EntryKind = "TAREA", Description = "Llamada seguimiento", ScheduledDateUtc = now.AddDays(1), Status = "ACTIVO"
        });
        await db.SaveChangesAsync();

        var dash = await execService.SaveCrmExecutiveDashboardGoalLegacyAsync(
            new SaveCrmExecutiveDashboardGoalLegacyRequest(1, now.Year, now.Month, 56000m, 5, 10, "Meta mes", "dir"));
        dash.IsSuccess.Should().BeTrue();
        dash.Value!.ActualQuotedSalesAmount.Should().Be(28000m);
        dash.Value.GoalAttainmentPct.Should().Be(50m);
        dash.Value.OpportunitiesCount.Should().Be(1);
        dash.Value.ProspectsCount.Should().Be(1);
        dash.Value.PendingTasks.Should().ContainSingle(t => t.Contains("Llamada seguimiento"));
    }
}
