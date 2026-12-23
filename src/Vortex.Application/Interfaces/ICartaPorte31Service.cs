using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface ICartaPorte31Service
{
    Task<Result<CartaPorteSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);
    Task<Result<List<CartaPorte31ComprobanteDto>>> GetComprobantesAsync(int companyId, string? filter = null, string? status = null, CancellationToken ct = default);
    Task<Result<CartaPorte31ComprobanteDto>> GetComprobanteByIdAsync(int id, CancellationToken ct = default);
    Task<Result<CartaPorte31ComprobanteDto>> CreateComprobanteAsync(CreateCartaPorteComprobanteDto dto, CancellationToken ct = default);
    Task<Result<CartaPorte31ComprobanteDto>> UpdateStatusAsync(UpdateCartaPorteStatusDto dto, CancellationToken ct = default);
    Task<Result<CartaPorteLocationDetailDto>> CreateLocationAsync(AddCartaPorteLocationDto dto, CancellationToken ct = default);
    Task<Result<bool>> DeleteLocationAsync(int locationId, CancellationToken ct = default);
    Task<Result<List<CartaPorteLocationDetailDto>>> GetLocationsByComprobanteIdAsync(int comprobanteId, CancellationToken ct = default);
    Task<Result<CartaPorteHighwayStretchDto>> CreateStretchAsync(AddCartaPorteStretchDto dto, CancellationToken ct = default);
    Task<Result<bool>> DeleteStretchAsync(int stretchId, CancellationToken ct = default);
    Task<Result<List<CartaPorteHighwayStretchDto>>> GetStretchesByComprobanteIdAsync(int comprobanteId, CancellationToken ct = default);
    Task<Result<List<CartaPorteHighwayStretchDto>>> ReorderStretchesAsync(ReorderCartaPorteStretchesDto dto, CancellationToken ct = default);
    Task<Result<CartaPorteGoodItemDto>> CreateGoodItemAsync(AddCartaPorteGoodItemDto dto, CancellationToken ct = default);
    Task<Result<bool>> DeleteGoodItemAsync(int goodItemId, CancellationToken ct = default);
    Task<Result<List<CartaPorteGoodItemDto>>> GetGoodsByComprobanteIdAsync(int comprobanteId, CancellationToken ct = default);
    Task<Result<CartaPorte31ComprobanteDto>> ValidateForStampingAsync(int id, CancellationToken ct = default);
    Task<Result<CartaPorte31ComprobanteDto>> StampWithPacAsync(StampCartaPorte31Dto dto, CancellationToken ct = default);
    Task<Result<CartaPorte31ComprobanteDto>> CancelCartaPorteAsync(CancelCartaPorte31Dto dto, CancellationToken ct = default);
    Task<Result<List<CartaPorteCancellationLogDto>>> GetCancellationLogsAsync(int companyId, CancellationToken ct = default);

    Task<Result<CargoProductLegacyDto>> SaveCargoProductLegacyAsync(SaveCargoProductLegacyRequest request, CancellationToken ct = default);
    Task<Result<CargoProductLegacyDto>> GetCargoProductByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CargoProductLegacyDto>>> ListCargoProductsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<string>> DeleteCargoProductLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<CargoProductTariffFractionDto>> AddCargoProductTariffFractionLegacyAsync(AddCargoProductTariffFractionRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCargoProductTariffFractionLegacyAsync(int companyId, int tariffId, string user, CancellationToken ct = default);
    Task<Result<CargoProductPedimentoDto>> AddCargoProductPedimentoLegacyAsync(AddCargoProductPedimentoRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCargoProductPedimentoLegacyAsync(int companyId, int pedimentoId, string user, CancellationToken ct = default);

    // Wave 2 (L1150-L1154 CartaPorte Stamping Suite)
    Task<Result<CartaPorteStampingReportWave02Dto>> QueryCartaPorteStampingReportWave02Async(int companyId, string? variant = "STANDARD", string? customerSearch = null, string? folio = null, string? bitacora = null, string? status = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, bool? onlyPending = null, CancellationToken ct = default);
    Task<Result<StampCartaPorteOrdersWave02Response>> StampCartaPorteOrdersWave02Async(int companyId, StampCartaPorteOrdersWave02Request request, CancellationToken ct = default);
    Task<Result<string>> CancelOrDeleteCartaPorteWave02Async(int companyId, int comprobanteId, string? performedBy = null, CancellationToken ct = default);
    Task<Result<BulkDownloadCartaPorteWave02Response>> BuildBulkDownloadCartaPorteWave02Async(int companyId, BulkDownloadCartaPorteWave02Request request, CancellationToken ct = default);
    Task<Result<CartaPorteStampingItemWave02Dto>> UpdateCartaPorteCarrierInfoWave02Async(int companyId, int comprobanteId, UpdateCartaPorteCarrierInfoWave02Request request, CancellationToken ct = default);

    // Wave 4 (L1216 brwTimbradoCartaPorte.aspx)
    Task<Result<CartaPorteClassicBitacoraResponseDto>> GetClassicCartaPorteBitacoraWave04Async(int companyId, string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<ClassicCartaPorteActionResultWave04Dto>> StampClassicCartaPorteWave04Async(int companyId, StampClassicCartaPorteWave04Request request, string user = "system", CancellationToken ct = default);
}
