import { Navigation, TrendingDown } from 'lucide-react';
import {
  VortexModal,
  VortexSpinner,
  VortexDataTable,
} from '../../components/vortex';
import {
  CapitalizableAssetDetailDto,
  AssetDepreciationPeriodDto,
} from '../../types/modular-engine';
import { createDepreciationHistoryColumns } from './fixedAssetsTrackingColumns';

interface FixedAssetsTrackingDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  assetDetail: CapitalizableAssetDetailDto | null;
  loadingDetail: boolean;
}

export function FixedAssetsTrackingDetailModal({
  isOpen,
  onClose,
  assetDetail,
  loadingDetail,
}: FixedAssetsTrackingDetailModalProps) {
  const depreciationColumns = createDepreciationHistoryColumns();

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={
        assetDetail
          ? `Expediente: ${assetDetail.asset.economicNumber} (${assetDetail.asset.brand} ${assetDetail.asset.model})`
          : 'Cargando expediente...'
      }
      maxWidthClass="max-w-4xl"
    >
      {loadingDetail || !assetDetail ? (
        <div className="py-12 flex justify-center">
          <VortexSpinner size="lg" />
        </div>
      ) : (
        <div className="space-y-6">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4 bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">
                Número de Serie / VIN:
              </span>
              <span className="text-sm font-mono text-[var(--vtx-semanticCryoText)]">
                {assetDetail.asset.serialVinNumber}
              </span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">
                Placas de Circulación:
              </span>
              <span className="text-sm font-mono text-[var(--vtx-textPrimary)]">
                {assetDetail.asset.licensePlates || 'N/A'}
              </span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">
                Categoría de Activo:
              </span>
              <span className="text-sm font-medium text-[var(--vtx-textPrimary)]">
                {assetDetail.asset.categoryName}
              </span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">
                Costo de Adquisición:
              </span>
              <span className="text-sm font-bold text-[var(--vtx-semanticOkText)] font-mono">
                ${assetDetail.asset.acquisitionCost.toLocaleString('es-MX')}{' '}
                {assetDetail.asset.currency}
              </span>
            </div>
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
              <Navigation className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              Última Posición Telemática Reportada
            </h4>
            {assetDetail.lastPosition ? (
              <div className="grid grid-cols-1 md:grid-cols-3 gap-3 text-xs">
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Vía / Ubicación:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">
                    {assetDetail.lastPosition.lastStreetOrHighway},{' '}
                    {assetDetail.lastPosition.municipalityOrZone}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Velocidad / Rumbo:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-mono">
                    {assetDetail.lastPosition.speedKmh} km/h (Rumbo{' '}
                    {assetDetail.lastPosition.headingDegrees}°)
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Coordenadas GPS:</span>
                  <span className="text-[var(--vtx-semanticCryoText)] font-mono">
                    {assetDetail.lastPosition.latitude},{' '}
                    {assetDetail.lastPosition.longitude}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Odómetro Acumulado:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-mono font-medium">
                    {assetDetail.lastPosition.cumulativeOdometerKm.toLocaleString()}{' '}
                    Km
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Proveedor GPS:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">
                    {assetDetail.lastPosition.telematicsProvider}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Fecha y Hora GPS:</span>
                  <span className="text-[var(--vtx-textPrimary)] font-mono">
                    {new Date(
                      assetDetail.lastPosition.positionTimestampUtc
                    ).toLocaleString()}
                  </span>
                </div>
              </div>
            ) : (
              <p className="text-xs text-[var(--vtx-semanticWarnText)]">
                Sin reportes telemáticos registrados para este activo.
              </p>
            )}
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
              <TrendingDown className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              Historial de Depreciación Contable (
              {assetDetail.depreciationPeriods.length} periodos)
            </h4>
            <VortexDataTable<AssetDepreciationPeriodDto>
              data={assetDetail.depreciationPeriods}
              rowKey="id"
              emptyText="No se han corrido periodos de depreciación aún."
              columns={depreciationColumns}
            />
          </div>
        </div>
      )}
    </VortexModal>
  );
}
