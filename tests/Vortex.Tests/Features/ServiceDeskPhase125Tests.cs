using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Vortex.Application.Features.ServiceDesk.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features
{
    public class ServiceDeskPhase125Tests
    {
        private static (ServiceDeskService service, VortexDbContext dbContext) CreateService(int activeCompanyId = 1)
        {
            var tenantMock = new Mock<ITenantContext>();
            tenantMock.Setup(t => t.CurrentCompanyId).Returns(activeCompanyId);

            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase($"Phase125_ServiceDesk_{Guid.NewGuid()}")
                .Options;

            var dbContext = new VortexDbContext(options, tenantMock.Object);

            var policyProviderMock = new Mock<ITenantPolicyProvider>();
            policyProviderMock
                .Setup(p => p.GetPolicy<IServiceDeskPolicy>(1))
                .Returns(new ServiceDeskDefaultPolicy());
            policyProviderMock
                .Setup(p => p.GetPolicy<IServiceDeskPolicy>(2))
                .Returns(new ServiceDeskStrictPolicy());

            var service = new ServiceDeskService(dbContext, policyProviderMock.Object);
            return (service, dbContext);
        }

        [Fact]
        public void Policies_ShouldDifferentiateRules_BetweenDefaultAndStrict()
        {
            var defaultPolicy = new ServiceDeskDefaultPolicy();
            var strictPolicy = new ServiceDeskStrictPolicy();

            defaultPolicy.TenantCode.Should().Be("STD");
            defaultPolicy.RequiresCryptographicClosingSeal("Media", false).Should().BeFalse();
            defaultPolicy.RequiresCryptographicClosingSeal("CriticaSLA", false).Should().BeFalse();
            defaultPolicy.RequiresCryptographicClosingSeal("CriticaSLA", true).Should().BeTrue();

            strictPolicy.TenantCode.Should().Be("SPEC");
            strictPolicy.RequiresCryptographicClosingSeal("Media", false).Should().BeFalse();
            strictPolicy.RequiresCryptographicClosingSeal("CriticaSLA", false).Should().BeTrue();
            strictPolicy.RequiresCryptographicClosingSeal("Alta", false).Should().BeTrue();

            defaultPolicy.CalculateSlaHours("CriticaSLA", "General", false).Should().Be(8);
            defaultPolicy.CalculateSlaHours("CriticaSLA", "Trafico", true).Should().Be(4);
            defaultPolicy.CalculateSlaHours("Alta", "General", false).Should().Be(24);
            defaultPolicy.CalculateSlaHours("Media", "General", false).Should().Be(72);

            strictPolicy.CalculateSlaHours("CriticaSLA", "Trafico", true).Should().Be(2);
            strictPolicy.CalculateSlaHours("CriticaSLA", "General", false).Should().Be(4);
            strictPolicy.CalculateSlaHours("Alta", "Trafico", false).Should().Be(8);
            strictPolicy.CalculateSlaHours("Alta", "General", false).Should().Be(12);
            strictPolicy.CalculateSlaHours("Media", "General", false).Should().Be(24);
        }

        [Fact]
        public async Task CreateTicket_ShouldAssignFolioAndCalculateSla_AndCreateInitialTask()
        {
            var (service, _) = CreateService(1);

            var request = new CreateTicketRequest
            {
                CompanyId = 1,
                Title = "Error al timbrar factura CFDI 4.0",
                Description = "El PAC regresa error de esquema en el complemento Carta Porte al procesar remolque secundario.",
                TicketType = "Incidente",
                Priority = "CriticaSLA",
                RequesterUserName = "operador_facturacion",
                RequesterEmail = "facturacion@vortex.com",
                RequesterDepartment = "Facturación",
                RequesterWorkstationOrDevice = "PC-FACT-04",
                SystemModuleCategory = "Facturacion",
                IsCriticalSystemHalt = false,
                EstimatedLaborHours = 3.5m
            };

            var ticket = await service.CreateTicketAsync(request);

            ticket.Should().NotBeNull();
            ticket.TicketFolio.Should().StartWith("TCK-");
            ticket.Status.Should().Be("Nuevo");
            ticket.SlaCommittedHours.Should().Be(8);
            ticket.SlaDueAtUtc.Should().BeAfter(ticket.ReportedAtUtc);

            var tasks = await service.GetWorkBoardTasksAsync(1, ticket.Id);
            tasks.Should().HaveCount(1);
            tasks[0].KanbanColumn.Should().Be("Backlog");
            tasks[0].Title.Should().Contain(request.Title);
        }

        [Fact]
        public async Task AssignTicket_ShouldUpdateAssignedEngineerAndStatus()
        {
            var (service, _) = CreateService(1);

            var created = await service.CreateTicketAsync(new CreateTicketRequest
            {
                CompanyId = 1,
                Title = "Falla de conectividad en báscula de patio",
                Description = "La terminal COM1 no recibe lectura de peso de tractocamión.",
                TicketType = "SoporteHardware",
                Priority = "Alta",
                RequesterUserName = "guardia_patio",
                RequesterDepartment = "Seguridad Patrimonial"
            });

            var assigned = await service.AssignTicketAsync(created.Id, new AssignTicketRequest
            {
                AssignedEngineerUserName = "ing_redes_sistemas",
                AssignedByUserName = "lead_ti_supervisor",
                EstimatedLaborHours = 2.0m
            });

            assigned.Status.Should().Be("Asignado");
            assigned.AssignedEngineerUserName.Should().Be("ing_redes_sistemas");
            assigned.EstimatedLaborHours.Should().Be(2.0m);
        }

        [Fact]
        public async Task ResolveTicket_ShouldRecordNotesAndLaborHours()
        {
            var (service, _) = CreateService(1);

            var created = await service.CreateTicketAsync(new CreateTicketRequest
            {
                CompanyId = 1,
                Title = "Error en cálculo de ISR aguinaldo",
                Description = "Diferencia de centavos en la tabla de retención Art 96 LFT.",
                TicketType = "BugReport",
                Priority = "Media",
                RequesterUserName = "rh_especialista",
                RequesterDepartment = "Recursos Humanos"
            });

            var resolved = await service.ResolveTicketAsync(created.Id, new ResolveTicketRequest
            {
                ResolvedByUserName = "sr_dev_nomina",
                ResolutionNotes = "Se ajustó el redondeo a 2 decimales en el cálculo de base gravable según Anexo 20.",
                RootCauseAnalysis = "Trunca en lugar de redondear en la función de amortización previa.",
                ActualLaborHours = 1.75m
            });

            resolved.Status.Should().Be("Resuelto");
            resolved.ResolutionNotes.Should().Contain("redondeo a 2 decimales");
            resolved.ActualLaborHours.Should().Be(1.75m);
        }

        [Fact]
        public async Task CloseTicket_WithDefaultPolicy_ShouldSucceedWithoutHmac()
        {
            var (service, _) = CreateService(1);

            var created = await service.CreateTicketAsync(new CreateTicketRequest
            {
                CompanyId = 1,
                Title = "Configuración de escáner de códigos de barra",
                Description = "Reasignación de terminal en almacén central de refacciones.",
                TicketType = "PeticionServicio",
                Priority = "Baja",
                RequesterUserName = "almacenista_jefe",
                RequesterDepartment = "Almacén"
            });

            await service.ResolveTicketAsync(created.Id, new ResolveTicketRequest
            {
                ResolvedByUserName = "ing_soporte",
                ResolutionNotes = "Se configuró el baudrate a 9600 y se imprimieron códigos de prueba.",
                ActualLaborHours = 0.5m
            });

            var closed = await service.CloseTicketAsync(created.Id, new CloseTicketRequest
            {
                ClosedByUserName = "almacenista_jefe",
                UserRatingScore = 5,
                UserFeedbackComments = "Excelente atención rápida."
            });

            closed.Status.Should().Be("Cerrado");
            closed.ClosedByUserName.Should().Be("almacenista_jefe");
            closed.UserRatingScore.Should().Be(5);
            closed.DigitalClosingSealSha256.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task CloseTicket_WithStrictPolicy_ShouldEnforceHmacTokenForCriticalTickets()
        {
            var (service, _) = CreateService(2);

            var created = await service.CreateTicketAsync(new CreateTicketRequest
            {
                CompanyId = 2,
                Title = "Caída de API de despacho fronterizo Laredo",
                Description = "Se detuvo el cruce en puente internacional por timeout de token Seguridad.",
                TicketType = "Incidente",
                Priority = "CriticaSLA",
                IsCriticalSystemHalt = true,
                RequesterUserName = "coordinador_cruce",
                RequesterDepartment = "Tráfico Internacional"
            });

            await service.ResolveTicketAsync(created.Id, new ResolveTicketRequest
            {
                ResolvedByUserName = "sr_infra_security",
                ResolutionNotes = "Reinicio de socket VPN seguro y regeneración de llaves mutuas TLS 1.3.",
                RootCauseAnalysis = "Certificado de cliente expiró a las 00:00 UTC.",
                ActualLaborHours = 1.0m
            });

            var act = () => service.CloseTicketAsync(created.Id, new CloseTicketRequest
            {
                ClosedByUserName = "coordinador_cruce",
                ClosingTokenHmac = null
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*token de conformidad del usuario o auditor*");

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes("VTX-AUDIT-SECRET-2026"));
            var tokenBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{created.TicketFolio}:{created.CompanyId}:Control Interno-APPROVED"));
            var validHmac = Convert.ToHexString(tokenBytes);

            var closed = await service.CloseTicketAsync(created.Id, new CloseTicketRequest
            {
                ClosedByUserName = "coordinador_cruce",
                ClosingTokenHmac = validHmac,
                UserRatingScore = 5,
                UserFeedbackComments = "Restablecido oportunamente dentro de ventana de cruce."
            });

            closed.Status.Should().Be("Cerrado");
            closed.DigitalClosingSealSha256.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task WorkBoardTasks_ShouldMoveThroughKanbanColumns()
        {
            var (service, _) = CreateService(1);

            var createdTicket = await service.CreateTicketAsync(new CreateTicketRequest
            {
                CompanyId = 1,
                Title = "Actualización de certificados SAT",
                Description = "Renovación anual de CSD para timbrado fiscal CFDI.",
                TicketType = "PeticionServicio",
                Priority = "Alta",
                RequesterUserName = "admin_fiscal",
                RequesterDepartment = "Finanzas"
            });

            var task = await service.CreateTaskAsync(new CreateTaskRequest
            {
                TicketId = createdTicket.Id,
                Title = "Instalar .key y .cer en bóveda HSM",
                Description = "Validar vigencia con openssl x509",
                KanbanColumn = "ToDo",
                Priority = "Alta",
                AssignedToUserName = "lead_devops",
                EstimatedHours = 2.0m
            });

            task.KanbanColumn.Should().Be("ToDo");

            var inProgress = await service.UpdateTaskKanbanColumnAsync(task.Id, new UpdateTaskKanbanRequest
            {
                NewKanbanColumn = "InProgress",
                ActualHoursSpent = 0.5m
            });
            inProgress.KanbanColumn.Should().Be("InProgress");
            inProgress.ActualHours.Should().Be(0.5m);

            var done = await service.UpdateTaskKanbanColumnAsync(task.Id, new UpdateTaskKanbanRequest
            {
                NewKanbanColumn = "Done",
                ActualHoursSpent = 1.0m
            });
            done.KanbanColumn.Should().Be("Done");
            done.IsCompleted.Should().BeTrue();
            done.ActualHours.Should().Be(1.0m);
        }

        [Fact]
        public async Task KnowledgeBase_ShouldCreateArticleAndSupportVoting()
        {
            var (service, _) = CreateService(1);

            var article = await service.CreateKnowledgeArticleAsync(new CreateKnowledgeArticleRequest
            {
                CompanyId = 1,
                Title = "Cómo configurar impresoras térmicas Zebra para etiquetas de patio",
                SystemModuleCategory = "Almacen",
                ContentMarkdown = "# Pasos para calibrar Zebra ZT410\n1. Presionar botón de pausa\n2. Calibrar sensores de gap\n3. Imprimir etiqueta de prueba.",
                SearchKeywords = "zebra, etiquetas, termica, calibracion, patio"
            });

            article.Should().NotBeNull();
            article.ArticleCode.Should().StartWith("KB-");
            article.HelpfulVotesCount.Should().Be(0);

            var voted = await service.VoteArticleHelpfulAsync(article.Id);
            voted.Should().BeTrue();

            var articles = await service.GetKnowledgeArticlesAsync(1, "Almacen");
            articles.Should().HaveCount(1);
            articles[0].HelpfulVotesCount.Should().Be(1);
        }

        [Fact]
        public async Task GetDashboardKpis_ShouldCalculateMetricsAccurately()
        {
            var (service, _) = CreateService(1);

            await service.CreateTicketAsync(new CreateTicketRequest
            {
                CompanyId = 1,
                Title = "Ticket 1 - Nuevo",
                Description = "Incidente de prueba 1",
                TicketType = "Incidente",
                Priority = "Media",
                RequesterUserName = "user1",
                RequesterDepartment = "Operaciones"
            });

            var kpis = await service.GetDashboardKpisAsync(1);
            kpis.TotalActiveTickets.Should().Be(1);
            kpis.NewTicketsCount.Should().Be(1);
            kpis.SlaCompliancePercentage.Should().Be(100.0m);
        }

        [Fact]
        public async Task Catalogs_ShouldReturnModuleClassificationsAndPreventiveTasks()
        {
            var (service, dbContext) = CreateService(1);

            dbContext.ServiceDeskModuleClassifications.Add(new ServiceDeskModuleClassification
            {
                CompanyId = 1,
                ModuleCode = "MOD-TRAF",
                ModuleName = "Tráfico y Despacho Operativo",
                Description = "Módulo de órdenes de servicio y seguimiento satelital",
                DefaultAssignedLeadEngineer = "lead_trafico",
                DefaultSlaHoursCritical = 2,
                DefaultSlaHoursStandard = 12,
                IsActive = true
            });

            dbContext.ServiceDeskPreventiveTasks.Add(new ServiceDeskPreventiveTask
            {
                CompanyId = 1,
                TaskCode = "PM-TI-01",
                TaskName = "Optimización y reconstrucción de índices en SQL Server",
                ClassificationCategory = "BaseDatos",
                Description = "Mantenimiento semanal de fragmentación de índices > 30%",
                FrequencyDays = 7,
                NextScheduledDateUtc = DateTime.UtcNow.AddDays(7),
                ResponsibleEngineer = "dba_sistemas",
                Status = "Programada"
            });

            await dbContext.SaveChangesAsync();

            var modules = await service.GetModuleClassificationsAsync(1);
            modules.Should().HaveCount(1);
            modules[0].ModuleCode.Should().Be("MOD-TRAF");

            var tasks = await service.GetPreventiveTasksAsync(1);
            tasks.Should().HaveCount(1);
            tasks[0].TaskCode.Should().Be("PM-TI-01");
        }
    }
}
