import React from 'react';
import { Navigation, MapPin } from 'lucide-react';
import { VortexDataTable, VortexDataTableColumn } from '../../components/vortex';
import {
  FixedAssetTypeDto,
  FixedAssetDisposalInvoiceDto,
  FixedAssetAcquisitionInvoiceDto,
  FixedAssetDepreciationLedgerDto,
  MobileAssetTelemetryPositionDto,
  AssetIdleUnitMonitoringDto,
} from '../../types/modular-engine';
import { FixedAssetAndDepreciationTab } from './useFixedAssetAndDepreciationState';

interface FixedAssetAndDepreciationTabsProps {
  activeTab: FixedAssetAndDepreciationTab;
  searchTerm: string;
  disposalInvoices: FixedAssetDisposalInvoiceDto[];
  disposalsColumns: VortexDataTableColumn<FixedAssetDisposalInvoiceDto>[];
  depreciationLedgers: FixedAssetDepreciationLedgerDto[];
  depreciationColumns: VortexDataTableColumn<FixedAssetDepreciationLedgerDto>[];
  telemetryPositions: MobileAssetTelemetryPositionDto[];
  idleUnits: AssetIdleUnitMonitoringDto[];
  idleUnitsColumns: VortexDataTableColumn<AssetIdleUnitMonitoringDto>[];
  assetTypes: FixedAssetTypeDto[];
  acquisitionInvoices: FixedAssetAcquisitionInvoiceDto[];
}

export const FixedAssetAndDepreciationTabs: React.FC<
  FixedAssetAndDepreciationTabsProps
> = ({
  activeTab,
  searchTerm,
  disposalInvoices,
  disposalsColumns,
  depreciationLedgers,
  depreciationColumns,
  telemetryPositions,
  idleUnits,
  idleUnitsColumns,
  assetTypes,
  acquisitionInvoices,
}) => {
  const term = searchTerm.toLowerCase();

  return (
    <div className="space-y-6">
      {activeTab === 'disposals' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl overflow-hidden shadow-sm">
          <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex items-center justify-between">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Facturas de Enajenación de Activos
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                Emisión de facturas fiscales CFDI 4.0 de venta de tractos, cajas y maquinaria con cálculo de utilidad o pérdida contable.
              </p>
            </div>
            <span className="text-xs text-[var(--vtx-textMuted)]">
              {disposalInvoices.length} registros
            </span>
          </div>

          <VortexDataTable
            columns={disposalsColumns}
            data={disposalInvoices.filter(
              (i) =>
                i.invoiceFolio.toLowerCase().includes(term) ||
                i.assetIdentifier.toLowerCase().includes(term) ||
                i.buyerName.toLowerCase().includes(term) ||
                i.buyerRfc.toLowerCase().includes(term)
            )}
            emptyMessage="No se encontraron facturas de enajenación de activos."
          />
        </div>
      )}

      {activeTab === 'depreciation' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl overflow-hidden shadow-sm">
          <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex items-center justify-between">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Pólizas de Depreciación Contable Mensual
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                Cálculo sistemático y amortización según LISR Art. 34 (25% anual vehicular / 10% montacargas) con generación de póliza de diario.
              </p>
            </div>
            <span className="text-xs text-[var(--vtx-textMuted)]">
              {depreciationLedgers.length} registros
            </span>
          </div>

          <VortexDataTable
            columns={depreciationColumns}
            data={depreciationLedgers.filter(
              (d) =>
                d.assetIdentifier.toLowerCase().includes(term) ||
                d.accountingPolicyFolio.toLowerCase().includes(term) ||
                d.assetDescription.toLowerCase().includes(term)
            )}
            emptyMessage="No se encontraron pólizas de depreciación contable."
          />
        </div>
      )}

      {activeTab === 'telemetry' && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm space-y-4">
            <div className="flex items-center justify-between border-b border-[var(--vtx-borderDefault)] pb-3">
              <div className="flex items-center gap-2.5">
                <Navigation className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
                <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                  Monitoreo de Posición Satelital
                </h3>
              </div>
              <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium flex items-center gap-1.5">
                <span className="w-2 h-2 rounded-full bg-[var(--vtx-semanticOkText)] animate-ping"></span>
                En Vivo
              </span>
            </div>

            <div className="space-y-3">
              {telemetryPositions
                .filter(
                  (p) =>
                    p.economicNumber.toLowerCase().includes(term) ||
                    p.locationDescription.toLowerCase().includes(term)
                )
                .map((asset) => (
                  <div
                    key={asset.id}
                    className="p-4 bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] rounded-xl hover:border-[var(--vtx-borderStrong)] transition"
                  >
                    <div className="flex items-center justify-between">
                      <div className="flex items-center gap-2">
                        <span className="font-bold text-[var(--vtx-textPrimary)] text-base">
                          {asset.economicNumber}
                        </span>
                        <span className="text-xs font-medium px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
                          {asset.assetType}
                        </span>
                        <span
                          className={`text-[11px] font-semibold px-2 py-0.5 rounded-full ${
                            asset.operationalStatus === 'EN_TRANSITO'
                              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                              : asset.operationalStatus === 'EN_PATIO'
                              ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
                              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                          }`}
                        >
                          {asset.operationalStatus}
                        </span>
                      </div>
                    </div>

                    <div className="text-xs text-[var(--vtx-textMuted)] mt-2 flex items-center gap-1.5">
                      <MapPin className="w-3.5 h-3.5 text-[var(--vtx-semanticCritText)] shrink-0" />
                      <span className="truncate">
                        {asset.locationDescription}
                      </span>
                    </div>

                    <div className="grid grid-cols-4 gap-2 mt-3 pt-3 border-t border-[var(--vtx-borderDefault)] text-xs">
                      <div>
                        <span className="text-[var(--vtx-textMuted)] block">Velocidad</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">
                          {asset.speedKmH.toFixed(0)} km/h
                        </span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)] block">Ignición</span>
                        <span
                          className={`font-semibold ${
                            asset.ignitionStatus
                              ? 'text-[var(--vtx-semanticOkText)]'
                              : 'text-[var(--vtx-textMuted)]'
                          }`}
                        >
                          {asset.ignitionStatus ? 'Encendido' : 'Apagado'}
                        </span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)] block">Batería</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">
                          {asset.batteryVoltage.toFixed(1)} V
                        </span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)] block">Diésel</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">
                          {asset.fuelLevelPercent.toFixed(0)}%
                        </span>
                      </div>
                    </div>
                  </div>
                ))}
            </div>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm flex flex-col justify-between">
            <div>
              <div className="flex items-center justify-between border-b border-[var(--vtx-borderDefault)] pb-3">
                <div className="flex items-center gap-2.5">
                  <MapPin className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
                  <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                    Geocercas & Cuadrantes de Activos
                  </h3>
                </div>
                <span className="text-xs bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-2 py-0.5 rounded font-mono">
                  GPS Gateway
                </span>
              </div>

              <div className="mt-4 p-6 bg-[var(--vtx-bgCanvas)] border border-dashed border-[var(--vtx-borderDefault)] rounded-xl text-center space-y-3">
                <Navigation className="w-12 h-12 text-[var(--vtx-semanticCryoText)] mx-auto animate-pulse" />
                <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)]">
                  Malla Satelital de Activos Operativos
                </h4>
                <p className="text-xs text-[var(--vtx-textMuted)] max-w-sm mx-auto">
                  Conexión directa vía socket con concentrador GPS/ECM J1939. Registro automático de paradas no autorizadas y excesos de velocidad.
                </p>
                <div className="flex items-center justify-center gap-4 text-xs text-[var(--vtx-textMuted)] pt-2">
                  <span className="flex items-center gap-1.5">
                    <span className="w-2.5 h-2.5 rounded-full bg-[var(--vtx-semanticOkText)]"></span>{' '}
                    En Geocerca
                  </span>
                  <span className="flex items-center gap-1.5">
                    <span className="w-2.5 h-2.5 rounded-full bg-[var(--vtx-semanticWarnText)]"></span>{' '}
                    Fuera de Ruta
                  </span>
                  <span className="flex items-center gap-1.5">
                    <span className="w-2.5 h-2.5 rounded-full bg-[var(--vtx-semanticCritText)]"></span>{' '}
                    Botón Pánico
                  </span>
                </div>
              </div>
            </div>

            <div className="mt-6 p-4 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl text-xs text-[var(--vtx-semanticCryoText)]">
              <span className="font-semibold block mb-1">
                Cálculo de Rutas en Tiempo Real:
              </span>
              Tiempos estimados de llegada (ETA), consumo de combustible por odómetro satelital y detección automática de desenganche de remolques.
            </div>
          </div>
        </div>
      )}

      {activeTab === 'idleUnits' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl overflow-hidden shadow-sm">
          <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex items-center justify-between">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Monitor de Unidades Detenidas Sin Viajes Activos
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                Control estricto de horas improductivas en patio y autorización formal de despacho.
              </p>
            </div>
            <span className="text-xs text-[var(--vtx-textMuted)]">
              {idleUnits.length} registros
            </span>
          </div>

          <VortexDataTable
            columns={idleUnitsColumns}
            data={idleUnits.filter((u) =>
              u.economicNumber.toLowerCase().includes(term)
            )}
            emptyMessage="No se encontraron unidades detenidas en patio."
          />
        </div>
      )}

      {activeTab === 'catalogs' && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
            <div className="flex items-center justify-between border-b border-[var(--vtx-borderDefault)] pb-3">
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Tipos de Activos Fijos (LISR Art. 34)
              </h3>
              <span className="text-xs text-[var(--vtx-textMuted)]">
                {assetTypes.length} tipos
              </span>
            </div>

            <div className="divide-y divide-[var(--vtx-borderDefault)] mt-3">
              {assetTypes.map((t) => (
                <div
                  key={t.id}
                  className="py-3 flex items-center justify-between text-sm"
                >
                  <div>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">
                      {t.assetTypeCode}
                    </span>
                    <div className="text-xs text-[var(--vtx-textMuted)]">{t.name}</div>
                  </div>
                  <div className="text-right">
                    <span className="text-[var(--vtx-semanticCryoText)] font-bold">
                      {t.annualDepreciationPercentage}% anual
                    </span>
                    <div className="text-xs text-[var(--vtx-textMuted)]">
                      {t.usefulLifeMonths} meses vida útil
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
            <div className="flex items-center justify-between border-b border-[var(--vtx-borderDefault)] pb-3">
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Facturas de Compra de Proveedores
              </h3>
              <span className="text-xs text-[var(--vtx-textMuted)]">
                {acquisitionInvoices.length} facturas
              </span>
            </div>

            <div className="divide-y divide-[var(--vtx-borderDefault)] mt-3">
              {acquisitionInvoices.map((acq) => (
                <div
                  key={acq.id}
                  className="py-3 flex items-center justify-between text-sm"
                >
                  <div>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">
                      {acq.providerInvoiceFolio}
                    </span>
                    <div className="text-xs text-[var(--vtx-textMuted)]">
                      {acq.providerName}
                    </div>
                    <div className="text-[11px] text-[var(--vtx-textMuted)]">
                      Activo: {acq.assignedAssetIdentifier || 'Sin asignar'}
                    </div>
                  </div>
                  <div className="text-right">
                    <span className="text-[var(--vtx-semanticOkText)] font-bold">
                      $
                      {acq.totalAmount.toLocaleString('es-MX', {
                        minimumFractionDigits: 2,
                      })}{' '}
                      {acq.currency}
                    </span>
                    <div className="text-xs text-[var(--vtx-textMuted)]">{acq.status}</div>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
