using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TravelExpenseService
{
    public async Task<IReadOnlyList<TravelExpenseConceptPolicyDto>> GetConceptPoliciesAsync(CancellationToken cancellationToken = default)
    {
        var companyId = ResolveCompanyId();
        var policies = await _dbContext.TravelExpenseConceptPolicies
            .Where(p => p.CompanyId == companyId && p.IsActive)
            .OrderBy(p => p.ConceptCode)
            .ToListAsync(cancellationToken);

        if (policies.Count == 0)
        {
            return new List<TravelExpenseConceptPolicyDto>
            {
                new(1, ResolveCompanyId(), "COMB-01", "Diésel y Combustible de Ruta", TravelExpenseCategory.Combustible, 5000m, true, "601-01-001", true),
                new(2, ResolveCompanyId(), "PEAJ-01", "Casetas y Telepeaje IAVE / PASE", TravelExpenseCategory.CasetasPeaje, 4000m, true, "601-01-002", true),
                new(3, ResolveCompanyId(), "ALIM-01", "Alimentos de Operador en Ruta", TravelExpenseCategory.AlimentosHospedaje, 800m, true, "601-01-003", true),
                new(4, ResolveCompanyId(), "HOSP-01", "Hospedaje de Hotel de Tránsito", TravelExpenseCategory.AlimentosHospedaje, 1200m, true, "601-01-004", true),
                new(5, ResolveCompanyId(), "MANI-01", "Maniobras de Carga y Descarga en Andén", TravelExpenseCategory.ManiobrasCarga, 1500m, false, "601-01-005", true),
                new(6, ResolveCompanyId(), "PENS-01", "Pensión de Seguridad y Patio de Pernocta", TravelExpenseCategory.PensionesPatio, 600m, true, "601-01-006", true),
                new(7, ResolveCompanyId(), "REP-01", "Reparación Menor Carretera / Vulcanizadora", TravelExpenseCategory.ReparacionesMenoresCarretera, 2500m, false, "601-01-007", true),
                new(8, ResolveCompanyId(), "OTR-01", "Gastos Extraordinarios y Pasajes", TravelExpenseCategory.Otros, 1000m, false, "601-01-008", true)
            };
        }

        return policies.Select(p => new TravelExpenseConceptPolicyDto(
            p.Id,
            p.CompanyId,
            p.ConceptCode,
            p.ConceptName,
            p.Category,
            p.DailyCapAmount,
            p.RequiresFiscalInvoice,
            p.AccountingAccountCode,
            p.IsActive
        )).ToList();
    }

    private static TravelExpenseAdvanceDto MapAdvanceToDto(TravelExpenseAdvance advance)
    {
        var disbursements = advance.Disbursements.Select(d => new TravelExpenseDisbursementDto(
            d.Id,
            d.CompanyId,
            d.TravelExpenseAdvanceId,
            d.DisbursementFolio,
            d.PaymentMethod,
            d.BankKey,
            d.BankAccountNumber,
            d.DisbursedAmount,
            d.DisbursementDateUtc,
            d.TransactionReference,
            d.DisbursedBy,
            d.Notes
        )).ToList();

        var vouchers = advance.ExpenseVouchers.Select(MapVoucherToDto).ToList();

        return new TravelExpenseAdvanceDto(
            advance.Id,
            advance.CompanyId,
            advance.Folio,
            advance.EmployeeId,
            advance.EmployeeNumber,
            advance.EmployeeFullName,
            advance.VehicleUnitCode,
            advance.TrailerNumber,
            advance.TripAssignmentFolio,
            advance.OriginCity,
            advance.DestinationCity,
            advance.EstimatedTripDays,
            advance.RequestedAmount,
            advance.AuthorizedAmount,
            advance.DisbursedAmount,
            advance.TotalVoucherExpenses,
            advance.TotalDeductibleAmount,
            advance.TotalNonDeductibleAmount,
            advance.BalanceDifference,
            advance.Status,
            advance.DepartureDateUtc,
            advance.EstimatedReturnDateUtc,
            advance.ActualReturnDateUtc,
            advance.Purpose,
            advance.RequiresDualAuthorization,
            advance.FirstAuthorizer,
            advance.SecondAuthorizer,
            advance.AuthorizationTimestampUtc,
            advance.DigitalSignatureSha256,
            advance.Notes,
            advance.CreatedAtUtc,
            disbursements,
            vouchers
        );
    }

    private static TravelExpenseExpenseVoucherDto MapVoucherToDto(TravelExpenseExpenseVoucher voucher)
    {
        var taxes = voucher.Taxes.Select(t => new VoucherTaxDetailDto(
            t.TaxType,
            t.TaxRate,
            t.BaseAmount,
            t.TaxAmount
        )).ToList();

        return new TravelExpenseExpenseVoucherDto(
            voucher.Id,
            voucher.CompanyId,
            voucher.TravelExpenseAdvanceId,
            voucher.ExpenseConceptCode,
            voucher.ExpenseConceptName,
            voucher.Category,
            voucher.DocumentType,
            voucher.DocumentFolio,
            voucher.VendorRfc,
            voucher.VendorName,
            voucher.ExpenseDateUtc,
            voucher.SubtotalAmount,
            voucher.TaxAmount,
            voucher.TotalAmount,
            voucher.IsDeductible,
            voucher.NonDeductibleReason,
            voucher.FiscalUuid,
            voucher.XmlVerificationStatus,
            voucher.OperationalVerificationStatus,
            voucher.OperationalVerifiedBy,
            voucher.OperationalVerifiedAtUtc,
            voucher.AccountingVerificationStatus,
            voucher.AccountingVerifiedBy,
            voucher.AccountingVerifiedAtUtc,
            voucher.Notes,
            taxes
        );
    }

    private static string ComputeSha256(string raw)
    {
                var bytes = Encoding.UTF8.GetBytes(raw);
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(bytes);
    }
}
