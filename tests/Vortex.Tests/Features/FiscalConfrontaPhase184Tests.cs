using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Application.Features.FiscalAudit.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class FiscalConfrontaPhase184Tests
{
    private static (VortexDbContext Context, IImssFiscalConfrontaService Service) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultImssFiscalAuditPolicy>();
        services.AddTransient<StrictProfileImssFiscalAuditPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IImssFiscalConfrontaService, ImssFiscalConfrontaService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IImssFiscalConfrontaService>();

        ImssFiscalConfrontaCatalogSeeder.SeedAsync(context, companyId).GetAwaiter().GetResult();
        return (context, service);
    }

    [Fact]
    public async Task GetKpisAsync_ShouldReturnValidKpisAndEnsureSeeded()
    {

        var (_, service) = CreateTestEnvironment(1);

        var result = await service.GetKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalConfrontaBatches.Should().BeGreaterThan(0);
        result.Value.ConfiguredLayoutsCount.Should().BeGreaterThan(0);
        result.Value.AuditedXmlsCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateBatchAsync_WithSmallVarianceWithinPolicy_ShouldProcessOk()
    {

        var (_, service) = CreateTestEnvironment(1);
        var req = new CreateImssConfrontaBatchRequest(
            FiscalYear: 2026,
            FiscalMonth: 10,
            BatchType: "SUA_VS_EMIS",
            SourceFileName: "SUA_OCT_2026.TXT",
            TotalRecordsProcessed: 150,
            DiscrepanciesCount: 0,
            TotalErpSbcSumMxn: 125000.50m,
            TotalImssSbcSumMxn: 125000.90m, 
            ProcessedBy: "AUDITOR_FISCAL",
            SummaryNotes: "Confronta preliminar de prueba"
        );

        var result = await service.CreateBatchAsync(req, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.BatchFolio.Should().StartWith("CONF-2026-10-");
        result.Value.Status.Should().Be("PROCESSED");
        result.Value.TotalVarianceMxn.Should().Be(0.40m);
    }

    [Fact]
    public async Task CreateBatchAsync_WithLargeVariance_ShouldFlagHasDiscrepancies()
    {

        var (_, service) = CreateTestEnvironment(1);
        var req = new CreateImssConfrontaBatchRequest(
            FiscalYear: 2026,
            FiscalMonth: 10,
            BatchType: "SUA_VS_EMIS",
            SourceFileName: "SUA_OCT_2026_MISMATCH.TXT",
            TotalRecordsProcessed: 150,
            DiscrepanciesCount: 5,
            TotalErpSbcSumMxn: 125000.00m,
            TotalImssSbcSumMxn: 128500.00m, 
            ProcessedBy: "AUDITOR_FISCAL",
            SummaryNotes: "Inconsistencias en salarios variables"
        );

        var result = await service.CreateBatchAsync(req, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("HAS_DISCREPANCIES");
        result.Value.TotalVarianceMxn.Should().Be(3500.00m);
    }

    [Fact]
    public async Task ResolveDiscrepancyAsync_ShouldUpdateStatusToResolved()
    {

        var (_, service) = CreateTestEnvironment(1);
        var discList = await service.GetDiscrepanciesAsync(1);
        discList.IsSuccess.Should().BeTrue();
        var targetDisc = discList.Value.First(x => x.Status == "OPEN");

        var resolveReq = new ResolveDiscrepancyRequest(
            Id: targetDisc.Id,
            ResolutionNotes: "Se presentó aviso afiliatorio IDSE complementario.",
            ResolvedBy: "JEFE_NOMINA"
        );

        var result = await service.ResolveDiscrepancyAsync(resolveReq, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("RESOLVED");
        result.Value.ResolutionNotes.Should().Contain("IDSE complementario");
        result.Value.ResolvedBy.Should().Be("JEFE_NOMINA");
    }

    [Fact]
    public async Task CreateCedulaAsync_AndRegisterPayment_ShouldTransitionPaymentStatusToPaid()
    {

        var (_, service) = CreateTestEnvironment(1);
        var createReq = new CreateImssDeterminationCedulaRequest(
            FiscalYear: 2026,
            FiscalBimester: 5,
            EmployerRegistrationNumber: "Y6812345101",
            ActiveWorkersCount: 88,
            FixedPatronalQuotaMxn: 45000m,
            ExcedentObreroQuotaMxn: 5000m,
            CashBenefitsQuotaMxn: 8000m,
            DisabilityAndLifeQuotaMxn: 6000m,
            SeveranceAndOldAgeQuotaMxn: 32000m,
            DaycareAndBenefitsQuotaMxn: 4500m,
            OccupationalRiskQuotaMxn: 12000m,
            InfonavitTotalAmortizationMxn: 28000m,
            PaymentDueDateUtc: DateTime.UtcNow.AddDays(15)
        );

        var createResult = await service.CreateCedulaAsync(createReq, 1);
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.PaymentStatus.Should().Be("PENDING");

        var payReq = new RegisterCedulaPaymentRequest(
            Id: createResult.Value.Id,
            BankPaymentReference: "REF-BCOM-202610-88992",
            ActualPaymentDateUtc: DateTime.UtcNow
        );
        var payResult = await service.CreateCedulaPaymentAsync(payReq, 1);

        payResult.IsSuccess.Should().BeTrue();
        payResult.Value.PaymentStatus.Should().Be("PAID");
        payResult.Value.BankPaymentReference.Should().Be("REF-BCOM-202610-88992");
    }

    [Fact]
    public async Task CreateAnnualTaxAdjustmentAsync_ShouldCalculateBalancesAccurately()
    {

        var (_, service) = CreateTestEnvironment(1);
        var req = new CreateAnnualTaxAdjustmentRequest(
            FiscalYear: 2026,
            EmployeeId: 101,
            EmployeeNumber: "EMP-101",
            EmployeeFullName: "MATEO LOPEZ HERNANDEZ",
            Rfc: "LOHM880415AA1",
            TotalTaxableEarningsMxn: 350000m,
            TotalTaxExemptEarningsMxn: 25000m,
            TotalIsrWithheldDuringYearMxn: 54000m,
            CalculatedAnnualIsrMxn: 48000m, 
            EmployeePresentsOwnDeclaration: false,
            AppliedInPayrollPeriod: "2026-24-QUINCENAL"
        );

        var result = await service.CreateAnnualTaxAdjustmentAsync(req, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.BalanceInFavorMxn.Should().Be(6000m);
        result.Value.BalancePayableMxn.Should().Be(0m);
        result.Value.Status.Should().Be("CALCULATED");
    }

    [Fact]
    public async Task CreateLayoutFieldMappingAsync_WhenLimitExceeded_ShouldReturnFailure()
    {

        var (_, service) = CreateTestEnvironment(1);
        var layouts = await service.GetLayoutMastersAsync(1);
        layouts.IsSuccess.Should().BeTrue();
        var layoutId = layouts.Value.First().Id;

        for (int i = 1; i <= 60; i++)
        {
            var mapReq = new CreateGenericLayoutFieldMappingRequest(
                LayoutMasterId: layoutId,
                FieldName: $"Field_{i}",
                TargetColumnName: $"Col_{i}",
                ColumnIndex: i,
                DataType: "STRING",
                IsRequired: false,
                DefaultValue: string.Empty,
                ValidationRegex: string.Empty,
                TransformationRule: "NONE"
            );
            var mapRes = await service.CreateLayoutFieldMappingAsync(mapReq, 1);
            if (!mapRes.IsSuccess)
            {

                mapRes.Error.Should().Contain("LAYOUT_COLUMNS_EXCEEDED");
                return;
            }
        }

        var overReq = new CreateGenericLayoutFieldMappingRequest(
            LayoutMasterId: layoutId,
            FieldName: "Field_Over",
            TargetColumnName: "Col_Over",
            ColumnIndex: 61,
            DataType: "STRING",
            IsRequired: false,
            DefaultValue: string.Empty,
            ValidationRegex: string.Empty,
            TransformationRule: "NONE"
        );
        var overRes = await service.CreateLayoutFieldMappingAsync(overReq, 1);
        overRes.IsSuccess.Should().BeFalse();
        overRes.Error.Should().Contain("LAYOUT_COLUMNS_EXCEEDED");
    }

    [Fact]
    public async Task IngestXmlCfdiAuditAsync_WhenSignatureInvalid_ShouldReturnFailureUnderStrictPolicy()
    {

        var (_, service) = CreateTestEnvironment(1);
        var req = new IngestXmlCfdiAuditRequest(
            Uuid: Guid.NewGuid().ToString(),
            Folio: "FAC-99120",
            Series: "F",
            CfdiType: "I",
            IssuerRfc: "PEM010101AA1",
            IssuerName: "PETROMAX SA DE CV",
            ReceiverRfc: "VTX901201XX1",
            ReceiverName: "TRANSPORTES VORTEX SA DE CV",
            EmissionDateUtc: DateTime.UtcNow,
            StampedDateUtc: DateTime.UtcNow,
            SubtotalMxn: 10000m,
            TotalTaxesMxn: 1600m,
            TotalAmountMxn: 11600m,
            PacRfc: "SAT970701NN3",
            HasValidDigitalStamp: false, 
            HasValidXmlSchema: true,
            ValidationNotes: "Sello corrupto",
            XmlContentSnippet: "<cfdi:Comprobante ... />"
        );

        var result = await service.IngestXmlCfdiAuditAsync(req, 1);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("INVALID_DIGITAL_STAMP");
    }
}
