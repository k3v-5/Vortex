import React from 'react';
import {
  Fuel,
  Droplet,
  Sliders,
  Truck,
  ArrowRightLeft,
  FileCheck,
  Plus,
} from 'lucide-react';
import {
  VortexButton,
  VortexTabs,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  BulkFuelStorageTankDto,
  BulkFuelReceptionDto,
  FuelDispensaryPumpDto,
  YardFuelDispensationDto,
  BulkFuelTransferDto,
  VeederRootAnnex30ReconciliationDto,
} from '../../types/modular-engine';
import {
  getReceptionsColumns,
  getDispensationsColumns,
  getTransfersColumns,
  getReconciliationsColumns,
} from './bulkFuelStorageColumns';
import { BulkFuelTab } from './useBulkFuelStorageState';

interface BulkFuelStorageTabsProps {
  activeTab: BulkFuelTab;
  setActiveTab: (tab: BulkFuelTab) => void;
  tanks: BulkFuelStorageTankDto[];
  receptions: BulkFuelReceptionDto[];
  pumps: FuelDispensaryPumpDto[];
  dispensations: YardFuelDispensationDto[];
  transfers: BulkFuelTransferDto[];
  reconciliations: VeederRootAnnex30ReconciliationDto[];
  onOpenCreateTank: () => void;
  onOpenSyncProbe: (tank: BulkFuelStorageTankDto) => void;
  onOpenCreateReception: () => void;
  onOpenCreatePump: () => void;
  onOpenCalibratePump: (pump: FuelDispensaryPumpDto) => void;
  onOpenCreateDispensation: () => void;
  onOpenCreateTransfer: () => void;
  onConfirmTransfer: (transfer: BulkFuelTransferDto) => void;
  onOpenExecuteReconciliation: () => void;
}

export const BulkFuelStorageTabs: React.FC<BulkFuelStorageTabsProps> = ({
  activeTab,
  setActiveTab,
  tanks,
  receptions,
  pumps,
  dispensations,
  transfers,
  reconciliations,
  onOpenCreateTank,
  onOpenSyncProbe,
  onOpenCreateReception,
  onOpenCreatePump,
  onOpenCalibratePump,
  onOpenCreateDispensation,
  onOpenCreateTransfer,
  onConfirmTransfer,
  onOpenExecuteReconciliation,
}) => {
  const { t } = useVortexI18n();
  const receptionsColumns = getReceptionsColumns();
  const dispensationsColumns = getDispensationsColumns();
  const transfersColumns = getTransfersColumns(onConfirmTransfer);
  const reconciliationsColumns = getReconciliationsColumns();

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={[
          { id: 'tanks', label: `Tanques & Telemetría Sondas (${tanks.length})`, icon: Fuel },
          { id: 'receptions', label: `Descarga Pipas Proveedor (${receptions.length})`, icon: Droplet },
          { id: 'pumps', label: `Dispensarios NOM-005 (${pumps.length})`, icon: Sliders },
          { id: 'dispensations', label: `Despachos Autoconsumo (${dispensations.length})`, icon: Truck },
          { id: 'transfers', label: `Traspasos entre Patios (${transfers.length})`, icon: ArrowRightLeft },
          { id: 'annex30', label: `Conciliación SAT Anexo 30 (${reconciliations.length})`, icon: FileCheck },
        ]}
        activeTab={activeTab}
        onChangeTab={(tabId) => setActiveTab(tabId as BulkFuelTab)}
      />

      {activeTab === 'tanks' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[color:var(--vtx-bgElevated)] p-3 rounded-lg border border-[color:var(--vtx-borderDefault)]">
            <div className="text-xs text-[color:var(--vtx-textMuted)]">
              Control de tanques en patio con monitoreo continuo de sondas magnetostrictivas Veeder-Root TLS-450 / TLS-350.
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenCreateTank}
            >
              Nuevo Tanque
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {tanks.map((tank) => {
              const occupancy = tank.nominalCapacityLiters > 0
                ? Math.round((tank.currentVolumeLiters / tank.nominalCapacityLiters) * 100)
                : 0;
              const isLow = tank.currentVolumeLiters <= tank.criticalLowLevelThresholdLiters;
              const hasWater = tank.currentWaterLevelMm > 3.0 || tank.status === 'ContaminatedWaterLocked';

              return (
                <div key={tank.id} className="bg-[color:var(--vtx-bgElevated)] rounded-xl border border-[color:var(--vtx-borderDefault)] p-5 shadow-lg space-y-4">
                  <div className="flex justify-between items-start">
                    <div>
                      <div className="flex items-center gap-2">
                        <span className="text-lg font-bold text-[var(--vtx-textPrimary)]">{tank.tankCode}</span>
                        <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[color:var(--vtx-bgElevated)] text-[color:var(--vtx-textPrimary)]">
                          {tank.fuelType}
                        </span>
                      </div>
                      <div className="text-xs text-[color:var(--vtx-textMuted)] mt-0.5">{tank.yardLocation}</div>
                    </div>
                    <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${
                      tank.status === 'Operational' ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border border-[color:var(--vtx-semanticOkBorder)]' :
                      tank.status === 'ContaminatedWaterLocked' ? 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] border border-[color:var(--vtx-semanticCritBorder)] animate-pulse' :
                      'bg-[color:var(--vtx-bgElevated)] text-[color:var(--vtx-textPrimary)]'
                    }`}>
                      {tank.status}
                    </span>
                  </div>

                  <div>
                    <div className="flex justify-between text-xs mb-1">
                      <span className="text-[color:var(--vtx-textMuted)]">Volumen Actual:</span>
                      <span className="font-bold text-[var(--vtx-textPrimary)]">{tank.currentVolumeLiters.toLocaleString()} L ({occupancy}%)</span>
                    </div>
                    <div className="w-full bg-[color:var(--vtx-bgElevated)] rounded-full h-3 overflow-hidden border border-[color:var(--vtx-borderDefault)]">
                      <div
                        className={`h-full rounded-full transition-all duration-500 ${
                          isLow ? 'bg-[color:var(--vtx-semanticCritBg)]' : occupancy > 85 ? 'bg-[color:var(--vtx-semanticWarnBg)]' : 'bg-[color:var(--vtx-semanticOkBg)]'
                        }`}
                        style={{ width: `${Math.min(100, occupancy)}%` }}
                      />
                    </div>
                    <div className="flex justify-between text-[10px] text-[color:var(--vtx-textMuted)] mt-1">
                      <span>Mín: {tank.criticalLowLevelThresholdLiters.toLocaleString()} L</span>
                      <span>Cap: {tank.nominalCapacityLiters.toLocaleString()} L</span>
                    </div>
                  </div>

                  <div className="grid grid-cols-3 gap-2 bg-[color:var(--vtx-bgElevated)] p-2.5 rounded-lg border border-[color:var(--vtx-borderDefault)] text-center">
                    <div>
                      <div className="text-[10px] text-[color:var(--vtx-textMuted)]">Temp 15°C VCF</div>
                      <div className="text-xs font-bold text-[color:var(--vtx-semanticCryoText)]">{tank.currentTemperatureCelsius}°C</div>
                    </div>
                    <div>
                      <div className="text-[10px] text-[color:var(--vtx-textMuted)]">Nivel Agua</div>
                      <div className={`text-xs font-bold ${hasWater ? 'text-[color:var(--vtx-semanticCritText)] font-extrabold animate-pulse' : 'text-[color:var(--vtx-textPrimary)]'}`}>
                        {tank.currentWaterLevelMm} mm
                      </div>
                    </div>
                    <div>
                      <div className="text-[10px] text-[color:var(--vtx-textMuted)]">Comp. 15°C</div>
                      <div className="text-xs font-bold text-[color:var(--vtx-semanticWarnText)]">
                        {tank.currentVolumeCompensated15CLiters > 0 ? `${(tank.currentVolumeCompensated15CLiters / 1000).toFixed(1)}k L` : '-'}
                      </div>
                    </div>
                  </div>

                  <div className="flex justify-between items-center text-xs pt-1 border-t border-[color:var(--vtx-borderDefault)]">
                    <div className="text-[11px] text-[color:var(--vtx-textMuted)] truncate max-w-[180px]">
                      📡 {tank.telemetryProbeModel || 'Sonda Convencional'}
                    </div>
                    <VortexButton
                      variant="secondary"
                      size="xs"
                      onClick={() => onOpenSyncProbe(tank)}
                    >
                      Sincronizar Sonda
                    </VortexButton>
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      )}

      {activeTab === 'receptions' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[color:var(--vtx-bgElevated)] p-3 rounded-lg border border-[color:var(--vtx-borderDefault)]">
            <div className="text-xs text-[color:var(--vtx-textMuted)]">
              Protocolo de descarga de pipa de proveedor con pesaje en báscula, sonda Veeder-Root antes/después y prueba de agua Kolor Kut.
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenCreateReception}
            >
              Nueva Descarga Pipa
            </VortexButton>
          </div>

          <VortexDataTable
            columns={receptionsColumns}
            data={receptions}
            emptyMessage="No hay recepciones de pipas registradas."
          />
        </div>
      )}

      {activeTab === 'pumps' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[color:var(--vtx-bgElevated)] p-3 rounded-lg border border-[color:var(--vtx-borderDefault)]">
            <div className="text-xs text-[color:var(--vtx-textMuted)]">
              Dispensarios, bombas sumergibles y calibración volumétrica NOM-005-SCFI-2017 con matraz graduado de 20 litros y precinto de plomo.
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenCreatePump}
            >
              Nuevo Dispensario
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {pumps.map((pump) => (
              <div key={pump.id} className="bg-[color:var(--vtx-bgElevated)] rounded-xl border border-[color:var(--vtx-borderDefault)] p-5 shadow space-y-3">
                <div className="flex justify-between items-start">
                  <div>
                    <div className="text-base font-bold text-[var(--vtx-textPrimary)]">{pump.dispensaryCode}</div>
                    <div className="text-xs text-[color:var(--vtx-textMuted)]">{pump.dispensaryName}</div>
                  </div>
                  <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${
                    pump.isNom005Certified
                      ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border border-[color:var(--vtx-semanticOkBorder)]'
                      : 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] border border-[color:var(--vtx-semanticCritBorder)]'
                  }`}>
                    {pump.isNom005Certified ? 'NOM-005 VIGENTE' : 'CALIBRACIÓN VENCIDA'}
                  </span>
                </div>

                <div className="text-xs text-[color:var(--vtx-textPrimary)] font-mono bg-[color:var(--vtx-bgElevated)] p-2 rounded border border-[color:var(--vtx-borderDefault)]">
                  <div>Tanque Asociado: <span className="font-bold text-[color:var(--vtx-semanticWarnText)]">{pump.tankCode}</span></div>
                  <div>Modelo: <span className="text-[color:var(--vtx-textPrimary)]">{pump.brandModel}</span></div>
                  <div>Caudal: <span className="text-[color:var(--vtx-semanticCryoText)]">{pump.flowRateLitersPerMinute} L/min</span></div>
                </div>

                <div className="grid grid-cols-2 gap-2 bg-[color:var(--vtx-bgElevated)] p-2.5 rounded-lg border border-[color:var(--vtx-borderDefault)] text-center font-mono">
                  <div>
                    <div className="text-[10px] text-[color:var(--vtx-textMuted)]">{t('Totalizador Mecánico')}</div>
                    <div className="text-xs font-bold text-[color:var(--vtx-textPrimary)] mt-0.5">
                      {pump.currentMechanicalTotalizerLiters.toLocaleString()} L
                    </div>
                  </div>
                  <div>
                    <div className="text-[10px] text-[color:var(--vtx-textMuted)]">{t('Totalizador Electrónico')}</div>
                    <div className="text-xs font-bold text-[color:var(--vtx-semanticOkText)] mt-0.5">
                      {pump.currentElectronicTotalizerLiters.toLocaleString()} L
                    </div>
                  </div>
                </div>

                <div className="text-[11px] text-[color:var(--vtx-textMuted)] space-y-1">
                  <div>{t('Error Volumétrico:')} <span className="text-[color:var(--vtx-textPrimary)] font-semibold">{pump.volumetricErrorPercentage}%</span> (Matraz 20L)</div>
                  <div>Precinto Plomo: <span className="text-[color:var(--vtx-textPrimary)] font-mono">{pump.calibrationLeadSealFolio || 'Sin precinto'}</span></div>
                  <div>Dictamen UVA: <span className="text-[color:var(--vtx-textPrimary)]">{pump.calibrationCertificateFolio || 'N/A'}</span></div>
                </div>

                <div className="pt-2 border-t border-[color:var(--vtx-borderDefault)] flex justify-end">
                  <VortexButton
                    variant="success"
                    size="xs"
                    icon={Sliders}
                    onClick={() => onOpenCalibratePump(pump)}
                  >
                    Registrar Calibración NOM-005
                  </VortexButton>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'dispensations' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[color:var(--vtx-bgElevated)] p-3 rounded-lg border border-[color:var(--vtx-borderDefault)]">
            <div className="text-xs text-[color:var(--vtx-textMuted)]">
              Despachos individuales de combustible a tractocamiones con lectura electrónica de totalizadores, odómetro y firma digital.
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenCreateDispensation}
            >
              Nuevo Despacho Autoconsumo
            </VortexButton>
          </div>

          <VortexDataTable
            columns={dispensationsColumns}
            data={dispensations}
            emptyMessage="No hay despachos de autoconsumo registrados."
          />
        </div>
      )}

      {activeTab === 'transfers' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[color:var(--vtx-bgElevated)] p-3 rounded-lg border border-[color:var(--vtx-borderDefault)]">
            <div className="text-xs text-[color:var(--vtx-textMuted)]">
              Traspasos de combustible diésel a granel entre patios de la empresa con apartado de volumen y cálculo de merma en tránsito.
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenCreateTransfer}
            >
              Solicitar Traspaso
            </VortexButton>
          </div>

          <VortexDataTable
            columns={transfersColumns}
            data={transfers}
            emptyMessage="No hay traspasos entre patios registrados."
          />
        </div>
      )}

      {activeTab === 'annex30' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[color:var(--vtx-bgElevated)] p-3 rounded-lg border border-[color:var(--vtx-borderDefault)]">
            <div className="text-xs text-[color:var(--vtx-textMuted)]">
              Conciliación diaria fiscal de controles volumétricos para SAT Anexo 30 / 31 con balance de materia y hash criptográfico JSON.
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={FileCheck}
              onClick={onOpenExecuteReconciliation}
            >
              Ejecutar Conciliación SAT Diaria
            </VortexButton>
          </div>

          <VortexDataTable
            columns={reconciliationsColumns}
            data={reconciliations}
            emptyMessage="No hay conciliaciones SAT Anexo 30 registradas."
          />
        </div>
      )}
    </div>
  );
};
