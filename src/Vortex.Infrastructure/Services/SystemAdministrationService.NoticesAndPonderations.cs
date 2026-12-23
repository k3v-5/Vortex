using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SystemAdministrationService
{
    public async Task<Result<IReadOnlyList<ScreenPonderationWeightDto>>> GetScreenPonderationsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.ScreenPonderationWeights
            .Where(w => w.CompanyId == companyId)
            .OrderByDescending(w => w.PonderationPoints)
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
        {
            var seedList = new List<ScreenPonderationWeightDto>
            {
                new(1, companyId, 1, "abcOrdenAsignacion.aspx", "Despacho de Viaje", "Tráfico y Monitoreo", "Operación ERP", 25, "CRITICO", "TRAFICO", "Ing. J. Ramírez"),
                new(2, companyId, 2, "abcFacturaCFDI40.aspx", "Emisión de Carta Porte CFDI", "Facturación de Fletes", "Finanzas ERP", 30, "CRITICO", "FACTURACION", "Lic. M. Sifuentes"),
                new(3, companyId, 3, "pricingCotizador.aspx", "Cotizador de Fletes Dinámico", "Convenios y Tarifas", "Comercial ERP", 20, "ALTO", "PRICING", "Lic. R. Gómez"),
                new(4, companyId, 4, "abcValesCombustible.aspx", "Dispersión de Combustible Diésel", "Control de Diésel", "Operación ERP", 15, "ALTO", "DIESEL", "Ing. A. Morales"),
                new(5, companyId, 5, "brwLogPaginasVisitadas.aspx", "Auditoría de Navegación", "Seguridad y Auditoría", "Configuración ERP", 10, "MEDIO", "SISTEMAS", "Ing. E. Vargas")
            };
            return Result<IReadOnlyList<ScreenPonderationWeightDto>>.Success(seedList);
        }

        var result = items.Select(w => new ScreenPonderationWeightDto(
            w.Id,
            w.CompanyId,
            w.SystemModuleId,
            w.ScreenReference,
            w.MenuOptionName,
            w.MenuParentName,
            w.MenuGrandparentName,
            w.PonderationPoints,
            w.OperationalRiskLevel,
            w.FunctionalArea,
            w.ResponsiblePerson
        )).ToList();

        return Result<IReadOnlyList<ScreenPonderationWeightDto>>.Success(result);
    }

    public async Task<Result<ScreenPonderationWeightDto>> CreateScreenPonderationAsync(CreateScreenPonderationCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new ScreenPonderationWeight
        {
            CompanyId = command.CompanyId,
            SystemModuleId = command.SystemModuleId,
            ScreenReference = command.ScreenReference,
            MenuOptionName = command.MenuOptionName,
            MenuParentName = command.MenuParentName,
            MenuGrandparentName = command.MenuGrandparentName,
            PonderationPoints = command.PonderationPoints,
            OperationalRiskLevel = command.OperationalRiskLevel,
            FunctionalArea = command.FunctionalArea,
            ResponsiblePerson = command.ResponsiblePerson,
            LastRevisionDateUtc = DateTime.UtcNow
        };

        _dbContext.ScreenPonderationWeights.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ScreenPonderationWeightDto>.Success(new ScreenPonderationWeightDto(
            entity.Id,
            entity.CompanyId,
            entity.SystemModuleId,
            entity.ScreenReference,
            entity.MenuOptionName,
            entity.MenuParentName,
            entity.MenuGrandparentName,
            entity.PonderationPoints,
            entity.OperationalRiskLevel,
            entity.FunctionalArea,
            entity.ResponsiblePerson
        ));
    }

    public async Task<Result<IReadOnlyList<SystemBroadcastNoticeDto>>> GetActiveNoticesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var notices = await _dbContext.SystemBroadcastNotices
            .Where(n => n.CompanyId == companyId && n.IsActive)
            .OrderByDescending(n => n.ValidFromUtc)
            .ToListAsync(cancellationToken);

        if (notices.Count == 0)
        {
            var seedList = new List<SystemBroadcastNoticeDto>
            {
                new(1, companyId, "AVIS-2026-001", "Ventana de Mantenimiento Satelital Programada", "El próximo domingo de 02:00 a 04:00 hrs se realizará mantenimiento a gateways GPS.", "MAINTENANCE", DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(4), true, "TODOS", true, 42),
                new(2, companyId, "AVIS-2026-002", "Nueva Disposición Fiscal SAT Carta Porte 3.1", "Se recuerda ingresar correctamente la clave ProdServ CP de 8 dígitos en todo booking.", "INFO", DateTime.UtcNow.AddDays(-2), DateTime.UtcNow.AddDays(15), false, "ADMINISTRATIVOS", true, 89),
                new(3, companyId, "AVIS-2026-003", "Alerta Meteorológica Carretera México - Laredo", "Fuertes vientos en el tramo Matehuala - Saltillo; extremar precauciones en dobles remolques.", "WARNING", DateTime.UtcNow.AddHours(-6), DateTime.UtcNow.AddDays(2), true, "OPERADORES", true, 65)
            };
            return Result<IReadOnlyList<SystemBroadcastNoticeDto>>.Success(seedList);
        }

        var result = notices.Select(n => new SystemBroadcastNoticeDto(
            n.Id,
            n.CompanyId,
            n.NoticeCode,
            n.Title,
            n.MessageBody,
            n.Severity,
            n.ValidFromUtc,
            n.ValidToUtc,
            n.RequiresAcknowledgment,
            n.TargetAudience,
            n.IsActive,
            n.AcknowledgmentsCount
        )).ToList();

        return Result<IReadOnlyList<SystemBroadcastNoticeDto>>.Success(result);
    }

    public async Task<Result<SystemBroadcastNoticeDto>> CreateNoticeAsync(CreateBroadcastNoticeCommand command, CancellationToken cancellationToken = default)
    {
        var count = await _dbContext.SystemBroadcastNotices.CountAsync(cancellationToken);
        var noticeCode = $"AVIS-{DateTime.UtcNow.Year}-{(count + 1):D3}";

        var entity = new SystemBroadcastNotice
        {
            CompanyId = command.CompanyId,
            NoticeCode = noticeCode,
            Title = command.Title,
            MessageBody = command.MessageBody,
            Severity = command.Severity,
            ValidFromUtc = DateTime.UtcNow,
            ValidToUtc = DateTime.UtcNow.AddDays(command.ValidityDays),
            RequiresAcknowledgment = command.RequiresAcknowledgment,
            TargetAudience = command.TargetAudience,
            IsActive = true,
            AcknowledgmentsCount = 0
        };

        _dbContext.SystemBroadcastNotices.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SystemBroadcastNoticeDto>.Success(new SystemBroadcastNoticeDto(
            entity.Id,
            entity.CompanyId,
            entity.NoticeCode,
            entity.Title,
            entity.MessageBody,
            entity.Severity,
            entity.ValidFromUtc,
            entity.ValidToUtc,
            entity.RequiresAcknowledgment,
            entity.TargetAudience,
            entity.IsActive,
            entity.AcknowledgmentsCount
        ));
    }

    public async Task<Result<bool>> AcknowledgeNoticeAsync(int companyId, int noticeId, string username, CancellationToken cancellationToken = default)
    {
        var notice = await _dbContext.SystemBroadcastNotices
            .FirstOrDefaultAsync(n => n.Id == noticeId && n.CompanyId == companyId, cancellationToken);

        if (notice == null)
            return Result<bool>.Failure("Aviso de sistema no encontrado.");

        notice.AcknowledgmentsCount++;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<TechnicalDocumentationDto>>> GetTechnicalDocumentationAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var docs = await _dbContext.TechnicalModuleDocumentations
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.ModuleCode)
            .ToListAsync(cancellationToken);

        if (docs.Count == 0)
        {
            var seedList = new List<TechnicalDocumentationDto>
            {
                new(1, companyId, 1, "MOD-TRAF-01", "Manual de Arquitectura y Despacho Operativo", "Especificación técnica del flujo de asignación de tractocamiones y semirremolques", "Implementa patrón Strategy multi-tenant con arquitectura desacoplada de asignación de flota.", "usp_Fleet_AssignmentOrder_List, usp_Fleet_AssignmentOrder_Save", "2.4.0", "Ing. R. Valdez", DateTime.UtcNow.AddDays(-10)),
                new(2, companyId, 2, "MOD-FACT-02", "Protocolo de Timbrado CFDI 4.0 con Complemento Carta Porte", "Integración con PAC fiscal y sellado criptográfico SAT de transporte de carga", "Generación de cadena original Integridad y matriz de retención fiscal LIVA 1-A 4%.", "usp_Billing_InvoiceCFDI_Generate, usp_Billing_WaybillComplement_Insert", "3.1.2", "Lic. M. Sifuentes", DateTime.UtcNow.AddDays(-5)),
                new(3, companyId, 3, "MOD-PRIC-04", "Motor de Cotización y Matriz Tarifaria Dinámica", "Modelo algorítmico de costeo de fletes con recargo de combustible y casetas", "Simulación operativa con margen objetivo y validación de doble firma ejecutiva.", "usp_Commercial_Pricing_Quote, usp_Commercial_Pricing_RatePerKm_List", "1.8.0", "Ing. O. Murillo", DateTime.UtcNow.AddDays(-2))
            };
            return Result<IReadOnlyList<TechnicalDocumentationDto>>.Success(seedList);
        }

        var result = docs.Select(d => new TechnicalDocumentationDto(
            d.Id,
            d.CompanyId,
            d.SystemModuleId,
            d.ModuleCode,
            d.DocumentTitle,
            d.DocumentSummary,
            d.TechnicalArchitectureNotes,
            d.PrimaryStoredProceduresList,
            d.VersionNumber,
            d.AuthorEngineer,
            d.LastUpdatedDateUtc
        )).ToList();

        return Result<IReadOnlyList<TechnicalDocumentationDto>>.Success(result);
    }

    public async Task<Result<TechnicalDocumentationDto>> CreateTechnicalDocumentationAsync(CreateTechnicalDocumentationCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new TechnicalModuleDocumentation
        {
            CompanyId = command.CompanyId,
            SystemModuleId = command.SystemModuleId,
            ModuleCode = command.ModuleCode,
            DocumentTitle = command.DocumentTitle,
            DocumentSummary = command.DocumentSummary,
            TechnicalArchitectureNotes = command.TechnicalArchitectureNotes,
            PrimaryStoredProceduresList = command.PrimaryStoredProceduresList,
            VersionNumber = command.VersionNumber,
            AuthorEngineer = command.AuthorEngineer,
            LastUpdatedDateUtc = DateTime.UtcNow
        };

        _dbContext.TechnicalModuleDocumentations.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TechnicalDocumentationDto>.Success(new TechnicalDocumentationDto(
            entity.Id,
            entity.CompanyId,
            entity.SystemModuleId,
            entity.ModuleCode,
            entity.DocumentTitle,
            entity.DocumentSummary,
            entity.TechnicalArchitectureNotes,
            entity.PrimaryStoredProceduresList,
            entity.VersionNumber,
            entity.AuthorEngineer,
            entity.LastUpdatedDateUtc
        ));
    }
}
