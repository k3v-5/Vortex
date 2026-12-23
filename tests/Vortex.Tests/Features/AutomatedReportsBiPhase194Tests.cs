using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Services;
using Vortex.Application.Features.AutomatedReportsBi.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class AutomatedReportsBiPhase194Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _mockPolicyProvider;
    private readonly Mock<ITenantContext> _mockTenantContext;
    private readonly IAutomatedReportsBiService _service;
    private readonly DefaultReportDistributionPolicy _defaultPolicy;
    private readonly StrictProfileReportDistributionPolicy _specializedPolicy;

    public AutomatedReportsBiPhase194Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"ReportsBiDb_{Guid.NewGuid()}")
            .Options;

        _mockTenantContext = new Mock<ITenantContext>();
        _mockTenantContext.Setup(c => c.CurrentCompanyId).Returns(0);

        _dbContext = new VortexDbContext(options, _mockTenantContext.Object);

        _defaultPolicy = new DefaultReportDistributionPolicy();
        _specializedPolicy = new StrictProfileReportDistributionPolicy();

        _mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        _mockPolicyProvider.Setup(p => p.GetPolicy<IReportDistributionPolicy>(It.Is<int>(c => c == 2)))
            .Returns(_specializedPolicy);
        _mockPolicyProvider.Setup(p => p.GetPolicy<IReportDistributionPolicy>(It.Is<int>(c => c != 2)))
            .Returns(_defaultPolicy);

        var logger = NullLogger<AutomatedReportsBiService>.Instance;

        _service = new AutomatedReportsBiService(
            _dbContext,
            _mockPolicyProvider.Object,
            _mockTenantContext.Object,
            logger,
            new CreateAutomatedReportScheduleRequestValidator(),
            new EnqueueAsyncReportRequestValidator(),
            new CreateGraphicDashboardGroupRequestValidator(),
            new CreateGraphicDashboardItemRequestValidator(),
            new CreateAnalyticsMetricRequestValidator(),
            new QueueNotificationMessageRequestValidator(),
            new ExecuteBiInsightQueryRequestValidator()
        );
    }

    [Fact]
    public async Task CreateSchedule_WithValidData_ShouldSucceed_AndCalculateNextExecution()
    {
        var req = new CreateAutomatedReportScheduleRequest(
            ScheduleCode: "SCH-DIESEL-01",
            ReportName: "Reporte Diario de Rendimiento de Diesel",
            ReportType: "COMBUSTIBLE",
            ExportFormat: "EXCEL",
            Frequency: "DIARIO",
            ExecutionTime: "06:30",
            DayOfWeek: null,
            DayOfMonth: null,
            Description: "Envío matutino de consumos y anomalías",
            Recipients: new List<CreateReportRecipientRequest>
            {
                new("Dirección de Operaciones", "operaciones@empresa.com", "TO", "TRÁFICO"),
                new("Jefe de Combustible", "diesel@empresa.com", "CC", "COMBUSTIBLE")
            },
            FilterParameters: new List<CreateReportFilterParameterRequest>
            {
                new("IdBase", "1", "INT", "Base Matriz"),
                new("RangoRelativo", "AYER", "STRING", "Día anterior completo")
            }
        );

        var result = await _service.CreateScheduleAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.ScheduleCode.Should().Be("SCH-DIESEL-01");
        result.Value.Status.Should().Be("ACTIVO");
        result.Value.NextExecutionUtc.Should().NotBeNull();
        result.Value.Recipients.Should().HaveCount(2);
        result.Value.FilterParameters.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateSchedule_ExceedingMaxRecipientsPolicy_ShouldFail()
    {
        var recipients = new List<CreateReportRecipientRequest>();
        for (int i = 1; i <= 15; i++)
        {
            recipients.Add(new($"Usuario {i}", $"user{i}@empresa.com", "TO", null));
        }

        var req = new CreateAutomatedReportScheduleRequest(
            ScheduleCode: "SCH-EXCESS-01",
            ReportName: "Reporte Masivo",
            ReportType: "OPERATIVO",
            ExportFormat: "PDF",
            Frequency: "DIARIO",
            ExecutionTime: "08:00",
            DayOfWeek: null,
            DayOfMonth: null,
            Description: "Prueba de exceso de destinatarios",
            Recipients: recipients,
            FilterParameters: new List<CreateReportFilterParameterRequest>()
        );

        var result = await _service.CreateScheduleAsync(req);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede el máximo");
    }

    [Fact]
    public void SpecializedPolicy_RejectsFreeEmailDomain_ForFinancialReports()
    {
        var validation = _specializedPolicy.ValidateRecipient("auditor@gmail.com", "FINANCIERO");

        validation.IsValid.Should().BeFalse();
        validation.ErrorMessage.Should().Contain("no se permiten dominios de correo genéricos/gratuitos");
    }

    [Fact]
    public void DefaultPolicy_RejectsAttachments_ExceedingMax15Mb()
    {
        long twentyMb = 20L * 1024 * 1024;
        var validation = _defaultPolicy.ValidateAttachmentSize(twentyMb);

        validation.IsValid.Should().BeFalse();
        validation.ErrorMessage.Should().Contain("excede el límite permitido");
    }

    [Fact]
    public async Task TriggerScheduleExecution_ShouldUpdateLastExecution_AndQueueOutboxEmail()
    {
        var req = new CreateAutomatedReportScheduleRequest(
            ScheduleCode: "SCH-TRIGGER-01",
            ReportName: "Reporte Flota Disponible",
            ReportType: "OPERATIVO",
            ExportFormat: "PDF",
            Frequency: "DIARIO",
            ExecutionTime: "07:00",
            DayOfWeek: null,
            DayOfMonth: null,
            Description: "Reporte de disponibilidad",
            Recipients: new List<CreateReportRecipientRequest>
            {
                new("Gerente Flota", "flota@vortexerp.com", "TO", "FLOTA")
            },
            FilterParameters: new List<CreateReportFilterParameterRequest>()
        );

        var created = await _service.CreateScheduleAsync(req);
        created.IsSuccess.Should().BeTrue();

        var triggerResult = await _service.TriggerScheduleExecutionAsync(created.Value.Id);

        triggerResult.IsSuccess.Should().BeTrue();
        var scheduleInDb = await _service.GetScheduleByIdAsync(created.Value.Id);
        scheduleInDb.Value.LastExecutionUtc.Should().NotBeNull();
        scheduleInDb.Value.LastExecutionMessage.Should().Contain("Ejecutado con éxito");

        var outboxList = await _service.GetOutboxMessagesAsync();
        outboxList.Value.Should().Contain(m => m.Subject.Contains("Reporte Flota Disponible") && m.HasAttachments);
    }

    [Fact]
    public async Task EnqueueAsyncReport_ShouldGenerateFolio_AndQueueInStatusEnCola()
    {
        var req = new EnqueueAsyncReportRequest(
            ReportIdentifier: "RPT_KILOMETRAJE_DETALLADO",
            ReportTitle: "Reporte Histórico de Kilometraje y Despachos 2024-2026",
            RequestedByUsername: "analista.bi",
            RequestParametersJson: "{\"idEmpresa\": 1, \"anio\": 2026}",
            DesiredFormat: "EXCEL"
        );

        var result = await _service.EnqueueAsyncReportAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.RequestFolio.Should().StartWith("ASYNC-");
        result.Value.Status.Should().Be("EN_COLA");
        result.Value.ProgressPercent.Should().Be(0);

        var queue = await _service.GetAsyncReportQueueAsync();
        queue.Value.Should().Contain(r => r.RequestFolio == result.Value.RequestFolio);
    }

    [Fact]
    public async Task CancelAsyncReport_ShouldSetStatusToCancelado()
    {
        var req = new EnqueueAsyncReportRequest(
            ReportIdentifier: "RPT_COMISIONES_MASIVAS",
            ReportTitle: "Cálculo Masivo de Comisiones de Operadores",
            RequestedByUsername: "nominas",
            RequestParametersJson: "{}",
            DesiredFormat: "ZIP"
        );

        var enqueued = await _service.EnqueueAsyncReportAsync(req);
        var cancelResult = await _service.CancelAsyncReportAsync(enqueued.Value.Id);

        cancelResult.IsSuccess.Should().BeTrue();
        var status = await _service.GetAsyncReportStatusAsync(enqueued.Value.Id);
        status.Value.Status.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task CreateDashboardGroup_AndItems_ShouldPersistHierarchicalDashboard()
    {
        var groupReq = new CreateGraphicDashboardGroupRequest(
            GroupCode: "GRP-TRAFICO-01",
            Name: "Tablero Central de Tráfico y Operaciones",
            OperationalArea: "TRÁFICO",
            Description: "Monitoreo en tiempo real de viajes, entregas y demoras",
            DisplayOrder: 1
        );

        var groupResult = await _service.CreateDashboardGroupAsync(groupReq);
        groupResult.IsSuccess.Should().BeTrue();

        var itemReq = new CreateGraphicDashboardItemRequest(
            GroupId: groupResult.Value.Id,
            ItemCode: "CHART-VIAJES-DIA",
            Title: "Viajes Despachados vs Entregados (Últimos 7 días)",
            ChartType: "BAR",
            MetricSourceKey: "METRIC_TRIPS_DELIVERED",
            RefreshIntervalMinutes: "10",
            SortOrder: 1,
            ChartConfigJson: "{\"stacked\": true}"
        );

        var itemResult = await _service.CreateDashboardItemAsync(itemReq);
        itemResult.IsSuccess.Should().BeTrue();

        var items = await _service.GetDashboardItemsByGroupAsync(groupResult.Value.Id);
        items.Value.Should().HaveCount(1);
        items.Value[0].ItemCode.Should().Be("CHART-VIAJES-DIA");
    }

    [Fact]
    public async Task CreateAndGetMetrics_ShouldPersistBenchmarkValues()
    {
        var metricReq = new CreateAnalyticsMetricRequest(
            MetricCode: "KPI-CPK-FLOTA",
            Name: "Costo por Kilómetro Ponderado Flota",
            BusinessCategory: "OPERACIONES",
            FormulaExpression: "(GastoCombustible + GastoLlantas + GastoMtto) / KmRecorridos",
            UnitOfMeasure: "MXN/KM",
            TargetBenchmarkValue: 21.50m,
            WarningThresholdValue: 24.00m,
            CriticalThresholdValue: 27.50m
        );

        var result = await _service.CreateMetricAsync(metricReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.MetricCode.Should().Be("KPI-CPK-FLOTA");
        result.Value.TargetBenchmarkValue.Should().Be(21.50m);

        var list = await _service.GetMetricsAsync();
        list.Value.Should().Contain(m => m.MetricCode == "KPI-CPK-FLOTA");
    }

    [Fact]
    public async Task ExecuteBiQuery_ShouldGenerateExecutiveSummary_AndDuration()
    {
        var req = new ExecuteBiInsightQueryRequest(
            UserPrompt: "Analizar el comportamiento del costo de combustible en las rutas del norte durante el último trimestre.",
            AnalysisCategory: "COMBUSTIBLE"
        );

        var result = await _service.ProcessBiQueryAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.QueryCode.Should().StartWith("BI-");
        result.Value.GeneratedExecutiveSummary.Should().NotBeNullOrEmpty();
        result.Value.ProcessingDurationMs.Should().BeGreaterThan(0);

        var recents = await _service.GetRecentBiQueriesAsync();
        recents.Value.Should().Contain(q => q.QueryCode == result.Value.QueryCode);
    }

    [Fact]
    public async Task GetKpis_ShouldReturnAggregatedMetrics()
    {
        var kpis = await _service.GetKpisAsync();

        kpis.IsSuccess.Should().BeTrue();
        kpis.Value.Should().NotBeNull();
        kpis.Value.TotalActiveSchedules.Should().BeGreaterThanOrEqualTo(0);
    }
}
