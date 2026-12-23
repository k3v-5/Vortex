import React from 'react';
import {
  Building,
  Droplet,
  Gauge,
  FileText,
  Search,
  Plus,
  RefreshCw,
  Check,
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexButton,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  FuelStorageTankDto,
  YardTankRefillDto,
  FuelDispenserTransactionDto,
  RouteFuelVoucherDto,
  FuelInvoiceReconciliationDto,
} from '../../types/modular-engine';
import {
  getRefillColumns,
  getDispenserColumns,
  getVoucherColumns,
} from './fuelManagementColumns';

interface FuelManagementTabsProps {
  activeTab: 'tanks' | 'refills' | 'dispensers' | 'vouchers';
  onTabChange: (tab: 'tanks' | 'refills' | 'dispensers' | 'vouchers') => void;
  searchTerm: string;
  onSearchChange: (val: string) => void;
  tanks: FuelStorageTankDto[];
  refills: YardTankRefillDto[];
  transactions: FuelDispenserTransactionDto[];
  vouchers: RouteFuelVoucherDto[];
  reconciliations: FuelInvoiceReconciliationDto[];
  onOpenTankModal: () => void;
  onOpenTelemetryModal: (tank: FuelStorageTankDto) => void;
  onOpenRefillModal: () => void;
  onOpenDispenseModal: () => void;
  onOpenVoucherModal: () => void;
  onOpenConfirmVoucherModal: (v: RouteFuelVoucherDto) => void;
  onOpenReconciliationModal: () => void;
}

export const FuelManagementTabs: React.FC<FuelManagementTabsProps> = ({
  activeTab,
  onTabChange,
  searchTerm,
  onSearchChange,
  tanks,
  refills,
  transactions,
  vouchers,
  reconciliations,
  onOpenTankModal,
  onOpenTelemetryModal,
  onOpenRefillModal,
  onOpenDispenseModal,
  onOpenVoucherModal,
  onOpenConfirmVoucherModal,
  onOpenReconciliationModal,
}) => {
  const { t: vt } = useVortexI18n();
  const refillColumns = React.useMemo(() => getRefillColumns(), []);
  const dispenserColumns = React.useMemo(() => getDispenserColumns(), []);
  const voucherColumns = React.useMemo(
    () => getVoucherColumns(onOpenConfirmVoucherModal),
    [onOpenConfirmVoucherModal]
  );

  return (
    <div className="space-y-6">
      <VortexTabs
        activeTab={activeTab}
        onChange={(id) => onTabChange(id as any)}
        tabs={[
          { id: 'tanks', label: `Tanques de Autoconsumo & Telemetría (${tanks.length})`, icon: Building },
          { id: 'refills', label: `Descargas por Pipa (${refills.length})`, icon: Droplet },
          { id: 'dispensers', label: `Dispensadores en Patio (${transactions.length})`, icon: Gauge },
          { id: 'vouchers', label: `Vales en Ruta & Conciliación (${vouchers.length})`, icon: FileText },
        ]}
      />

      {activeTab === 'tanks' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center gap-4">
            <div className="w-72">
              <VortexInput
                value={searchTerm}
                onChange={onSearchChange}
                placeholder={vt('Buscar tanque o patio...')}
                leadingIcon={Search}
              />
            </div>
            <VortexButton
              variant="primary"
              onClick={onOpenTankModal}
              icon={Plus}
            >
              Nuevo Tanque
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {tanks
              .filter(
                (t) =>
                  t.tankCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  t.tankName.toLowerCase().includes(searchTerm.toLowerCase())
              )
              .map((tank) => {
                const fillPercent = (tank.currentVolumeLiters / (tank.totalCapacityLiters || 1)) * 100;
                const isLow = tank.currentVolumeLiters <= tank.safetyMinimumLiters;
                const isWaterAlert = tank.waterHeightMm >= 3.0;

                return (
                  <div key={tank.id} className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-5 space-y-4">
                    <div className="flex justify-between items-start">
                      <div>
                        <span className="text-xs font-mono px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)] font-semibold">
                          {tank.tankCode}
                        </span>
                        <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] mt-1">{tank.tankName}</h3>
                        <p className="text-xs text-[var(--vtx-textMuted)]">{tank.yardLocationName}</p>
                      </div>
                      <span
                        className={`px-2 py-0.5 text-xs font-semibold rounded-full ${
                          tank.status === 'ACTIVO'
                            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                            : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                        }`}
                      >
                        {tank.status}
                      </span>
                    </div>

                    <div className="space-y-1">
                      <div className="flex justify-between text-xs font-medium">
                        <span className="text-[var(--vtx-textSecondary)]">Nivel de Combustible</span>
                        <span className={isLow ? 'text-[var(--vtx-semanticWarnText)] font-bold' : 'text-[var(--vtx-textPrimary)]'}>
                          {fillPercent.toFixed(1)}%
                        </span>
                      </div>
                      <div className="w-full bg-[var(--vtx-bgElevated)] rounded-full h-3 overflow-hidden">
                        <div
                          className={`h-full rounded-full transition-all duration-500 ${
                            isLow ? 'bg-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-accentPrimary)]'
                          }`}
                          style={{ width: `${Math.min(100, fillPercent)}%` }}
                        />
                      </div>
                      <div className="flex justify-between text-[11px] text-[var(--vtx-textMuted)]">
                        <span>Min: {tank.safetyMinimumLiters.toLocaleString()} L</span>
                        <span>
                          {tank.currentVolumeLiters.toLocaleString()} / {tank.totalCapacityLiters.toLocaleString()} L
                        </span>
                      </div>
                    </div>

                    <div className="grid grid-cols-2 gap-2 p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs">
                      <div>
                        <span className="text-[var(--vtx-textMuted)] block">Temperatura</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">{tank.currentTemperatureCelsius} °C</span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)] block">Agua en Fondo</span>
                        <span className={`font-semibold ${isWaterAlert ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'}`}>
                          {tank.waterHeightMm} mm
                        </span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)] block">{vt('Combustible')}</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">{tank.fuelType}</span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)] block">Sonda Telemetría</span>
                        <span className="font-semibold text-[var(--vtx-textSecondary)] truncate block">{tank.probeTelemetryModel}</span>
                      </div>
                    </div>

                    <div className="flex justify-between items-center pt-2 border-t border-[var(--vtx-borderDefault)] text-xs">
                      <span className="text-[var(--vtx-textMuted)]">
                        PROFECO: {tank.profecoCalibrationCertificateFolio || 'Certificado'}
                      </span>
                      <VortexButton
                        variant="ghost"
                        size="sm"
                        onClick={() => onOpenTelemetryModal(tank)}
                        icon={RefreshCw}
                      >
                        Simular Sonda
                      </VortexButton>
                    </div>
                  </div>
                );
              })}
          </div>
        </div>
      )}

      {activeTab === 'refills' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Bitácora de Recepciones de Combustible por Pipa</h2>
            <VortexButton
              variant="primary"
              onClick={onOpenRefillModal}
              icon={Plus}
            >
              Nueva Descarga de Pipa
            </VortexButton>
          </div>

          <VortexDataTable
            columns={refillColumns}
            data={refills}
            emptyMessage="No hay recepciones de pipa registradas."
          />
        </div>
      )}

      {activeTab === 'dispensers' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Despachos en Dispensadores de Patio (IoT Telemetría)</h2>
            <VortexButton
              variant="primary"
              onClick={onOpenDispenseModal}
              icon={Plus}
            >
              Nuevo Despacho a Unidad
            </VortexButton>
          </div>

          <VortexDataTable
            columns={dispenserColumns}
            data={transactions}
            emptyMessage="No hay despachos de patio registrados."
          />
        </div>
      )}

      {activeTab === 'vouchers' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Vales Electrónicos de Combustible en Ruta</h2>
            <div className="flex gap-3">
              <VortexButton
                variant="secondary"
                onClick={onOpenReconciliationModal}
                icon={Check}
              >
                Ejecutar Conciliación CxP
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onOpenVoucherModal}
                icon={Plus}
              >
                Emitir Vale en Ruta
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={voucherColumns}
            data={vouchers}
            emptyMessage="No hay vales en ruta registrados."
          />

          <div className="space-y-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Expedientes de Conciliación Mensual con Proveedores</h3>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {reconciliations.map((rec) => (
                <div key={rec.id} className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-2">
                  <div className="flex justify-between items-center">
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">{rec.reconciliationFolio}</span>
                    <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
                      {rec.reconciliationStatus}
                    </span>
                  </div>
                  <p className="text-xs text-[var(--vtx-textSecondary)]">{vt('Proveedor:')} <strong>{rec.vendorName}</strong></p>
                  <div className="grid grid-cols-3 gap-2 text-xs bg-[var(--vtx-bgElevated)] p-2 rounded">
                    <div>
                      <span className="text-[var(--vtx-textMuted)] block">Vales Amparados</span>
                      <span className="font-semibold">{rec.totalVouchersCount} vales</span>
                    </div>
                    <div>
                      <span className="text-[var(--vtx-textMuted)] block">Litros Conciliados</span>
                      <span className="font-semibold">{rec.totalVoucherLiters.toLocaleString()} L</span>
                    </div>
                    <div>
                      <span className="text-[var(--vtx-textMuted)] block">{vt('Importe Total')}</span>
                      <span className="font-semibold">${rec.totalVoucherAmount.toLocaleString()}</span>
                    </div>
                  </div>
                  <p className="text-xs text-[var(--vtx-textMuted)] italic">{rec.resolutionNotes}</p>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
