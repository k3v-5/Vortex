using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.AccountsPayable.DTOs;

namespace Vortex.Application.Features.AccountsPayable.Services;

public interface IAccountsPayableService
{

    Task<Result<List<VendorInvoiceDto>>> GetVendorInvoicesAsync(int companyId, string? status, CancellationToken ct = default);
    Task<Result<VendorInvoiceDto>> GetVendorInvoiceByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<VendorInvoiceDto>> CreateVendorInvoiceAsync(int companyId, CreateVendorInvoiceRequest request, CancellationToken ct = default);
    Task<Result<VendorInvoiceDto>> UpdateVendorInvoiceStatusAsync(int companyId, int id, UpdateVendorInvoiceStatusRequest request, CancellationToken ct = default);

    Task<Result<List<VendorContraReciboDto>>> GetContraRecibosAsync(int companyId, string? status, CancellationToken ct = default);
    Task<Result<VendorContraReciboDto>> GetContraReciboByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<VendorContraReciboDto>> CreateContraReciboAsync(int companyId, CreateVendorContraReciboRequest request, CancellationToken ct = default);
    Task<Result<VendorContraReciboDto>> AuthorizeContraReciboAsync(int companyId, int id, AuthorizeContraReciboRequest request, CancellationToken ct = default);

    Task<Result<List<VendorPaymentScheduleDto>>> GetPaymentSchedulesAsync(int companyId, CancellationToken ct = default);
    Task<Result<VendorPaymentScheduleDto>> CreatePaymentScheduleAsync(int companyId, CreateVendorPaymentScheduleRequest request, CancellationToken ct = default);

    Task<Result<AccountsPayableDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    // Sub-lot D-01.186: L1001-L1003 brwProgramacionPagos / brwProgramacionPagos1 / brwprogramacionpagoscxp
    Task<Result<Vortex.Application.Dtos.PaymentScheduleQueryResultLegacyDto>> QueryPaymentSchedulingLegacyAsync(int companyId, string? purchaseOrderFolio = null, int? vendorId = null, string? series = null, string? folio = null, string? uuid = null, bool onlyPending = true, string? vigency = null, string? user = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PaymentScheduleQueryResultLegacyDto>> QueryVendorAgingDetailLegacyAsync(int companyId, int vendorId, string? agingBucket = null, bool withContraRecibo = false, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExecutePaymentScheduleBatchResultLegacyDto>> ExecutePaymentScheduleBatchLegacyAsync(Vortex.Application.Dtos.ExecutePaymentScheduleBatchLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.187: L1008 brwPronosticosDePagos.aspx
    Task<Result<Vortex.Application.Dtos.VendorPaymentForecastResultLegacyDto>> QueryVendorPaymentForecastLegacyAsync(int companyId, string? vendorSearch = null, bool? onlyWithContraRecibo = null, bool includeSupplier = true, bool includeCreditor = true, bool includeDetail = false, CancellationToken ct = default);
}
