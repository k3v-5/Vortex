using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart18Async(CancellationToken cancellationToken)
    {

        var recon1 = new FiscalReconciliation
        {
            Id = 1,
            CompanyId = 1,
            Folio = "CONC-SAT-2026-10-REC",
            FiscalYear = 2026,
            FiscalMonth = 10,
            Direction = "RECIBIDOS",
            ExecutionDateUtc = DateTime.UtcNow.AddHours(-1),
            Status = "CON_OBSERVACIONES",
            TotalSatRecords = 4,
            TotalErpRecords = 3,
            MatchedRecordsCount = 1,
            DiscrepanciesCount = 3,
            CriticalRiskCount = 2,
            TotalAmountSat = 106860.00m,
            TotalAmountErp = 98740.00m,
            NetDiscrepancyAmount = 8120.00m,
            OverallRiskLevel = "CRITICO",
            PolicyEvaluationRemarks = "Evaluado conforme a política tenant (Tolerancia centavos: $0.10 MXN, Bloqueo EFOS presuntos: False). Detección de CFDI cancelado en SAT y emisor en lista 69-B.",
            ExecutedBy = "AUDITOR_FISCAL"
        };

        recon1.Items.Add(new FiscalReconciliationItem
        {
            Id = 1,
            FiscalReconciliationId = 1,
            Uuid = "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
            IssuerRfc = "CPE010515XX1",
            IssuerName = "COMBUTEC SA DE CV",
            ReceiverRfc = "VTX901201XX1",
            ReceiverName = "TRANSPORTES DEL NORTE SA DE CV",
            VoucherType = "I",
            SatAmount = 45240.00m,
            ErpAmount = 45240.00m,
            SatStatus = "VIGENTE",
            ErpStatus = "VIGENTE",
            DiscrepancyType = "CONCILIADO_OK",
            RiskLevel = "BAJO",
            RemediationRecommendation = "Comprobante plenamente conciliado y respaldado fiscalmente."
        });

        recon1.Items.Add(new FiscalReconciliationItem
        {
            Id = 2,
            FiscalReconciliationId = 1,
            Uuid = "B2C3D4E5-F6A7-8901-BCDE-F12345678901",
            IssuerRfc = "REF120405YY2",
            IssuerName = "REFACCIONES DIESEL MONTERREY SA DE CV",
            ReceiverRfc = "VTX901201XX1",
            ReceiverName = "TRANSPORTES DEL NORTE SA DE CV",
            VoucherType = "I",
            SatAmount = 18500.00m,
            ErpAmount = 18500.00m,
            SatStatus = "CANCELADO",
            ErpStatus = "VIGENTE",
            SatCancellationDateUtc = new DateTime(2026, 10, 8, 9, 0, 0, DateTimeKind.Utc),
            DiscrepancyType = "CANCELADO_SAT_ACTIVO_ERP",
            RiskLevel = "CRITICO",
            RemediationRecommendation = "CFDI CANCELADO EN EL SAT pero activo en el ERP. Riesgo de comprobante no deducible. Solicitar refacturación inmediata o cancelar en ERP."
        });

        recon1.Items.Add(new FiscalReconciliationItem
        {
            Id = 3,
            FiscalReconciliationId = 1,
            Uuid = "C3D4E5F6-A7B8-9012-CDEF-123456789012",
            IssuerRfc = "MCO1508209F2",
            IssuerName = "MATERIALES Y CONSTRUCCIONES EFOS SA",
            ReceiverRfc = "VTX901201XX1",
            ReceiverName = "TRANSPORTES DEL NORTE SA DE CV",
            VoucherType = "I",
            SatAmount = 35000.00m,
            ErpAmount = 35000.00m,
            SatStatus = "VIGENTE",
            ErpStatus = "VIGENTE",
            DiscrepancyType = "EMISOR_LISTA_NEGRA_69B",
            RiskLevel = "CRITICO",
            BlacklistSituation = "DEFINITIVO",
            RemediationRecommendation = "PROVEEDOR EFOS DEFINITIVO publicado en DOF (2025-06-15). Revertir deducibilidad de inmediato y dar vista a Contraloría."
        });

        recon1.Items.Add(new FiscalReconciliationItem
        {
            Id = 4,
            FiscalReconciliationId = 1,
            Uuid = "D4E5F6A7-B8C9-0123-DEFA-234567890123",
            IssuerRfc = "LUB980211ZZ3",
            IssuerName = "LUBRICANTES SINTETICOS DE LA HUASTECA",
            ReceiverRfc = "VTX901201XX1",
            ReceiverName = "TRANSPORTES DEL NORTE SA DE CV",
            VoucherType = "I",
            SatAmount = 8120.00m,
            ErpAmount = 0.00m,
            SatStatus = "VIGENTE",
            ErpStatus = "NO_REGISTRADO",
            DiscrepancyType = "FALTANTE_EN_ERP",
            RiskLevel = "MEDIO",
            RemediationRecommendation = "Comprobante timbrado en el SAT no localizado en el ERP. Descargar XML y registrar póliza contable / CxP correspondiente."
        });

        _context.FiscalReconciliations.Add(recon1);


        var riskLog1 = new FiscalRiskAuditLog
        {
            Id = 1,
            CompanyId = 1,
            TaxId = "MCO1508209F2",
            BusinessName = "MATERIALES Y CONSTRUCCIONES EFOS SA",
            RiskScore = "CRITICO",
            IsBlockedForOperations = true,
            BlockingReason = "Proveedor bloqueado por publicación definitiva en Art. 69-B DOF (2025-06-15). Operaciones prohibidas.",
            TotalSatCancelledInvoicesActiveInErp = 0,
            FiscalExposureAmount = 35000.00m,
            BlacklistStatus = "ART_69B_EFOS_DEFINITIVO",
            AuditDateUtc = DateTime.UtcNow,
            AuditorNotes = "Auditoría preventiva automática disparada por cruce de listas negras DOF.",
            CreatedBy = "SISTEMA_AUDITORIA"
        };

        _context.FiscalRiskAuditLogs.Add(riskLog1);


        var nowUtc = DateTime.UtcNow;
    }
}
