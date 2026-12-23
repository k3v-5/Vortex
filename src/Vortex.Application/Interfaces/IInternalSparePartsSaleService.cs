using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IInternalSparePartsSaleService
{
    Task<Result<IReadOnlyList<InternalSalePaymentMethodDto>>> ListPaymentMethodsAsync(int companyId, string? kind = null, CancellationToken ct = default);
    Task<Result<InternalSalePaymentMethodDto>> SavePaymentMethodAsync(SaveInternalSalePaymentMethodRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<InternalSparePartsSaleDto>>> SearchSalesAsync(int companyId, string? status = null, int? warehouseId = null, CancellationToken ct = default);
    Task<Result<InternalSparePartsSaleDto>> GetSaleByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<InternalSparePartsSaleDto>> SaveSaleHeaderAsync(SaveInternalSparePartsSaleRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteSaleAsync(int companyId, int id, string? actorUser = null, CancellationToken ct = default);
    Task<Result<InternalSparePartsSaleDto>> AddOrUpdateItemAsync(AddInternalSparePartsSaleItemRequest request, CancellationToken ct = default);
    Task<Result<InternalSparePartsSaleDto>> DeleteItemAsync(int companyId, int saleId, int detailId, string? actorUser = null, CancellationToken ct = default);
    Task<Result<CloseInternalSparePartsSaleResultDto>> CloseSaleAsync(CloseInternalSparePartsSaleRequest request, CancellationToken ct = default);
}
