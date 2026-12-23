import React from 'react';
import {
  Banknote,
  CheckCircle,
  FileCheck,
  Fuel,
  Plus,
} from 'lucide-react';
import {
  VortexButton,
  VortexDataTable,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import {
  DriverTripSettlementDto,
} from '../../types/modular-engine';
import {
  settlementColumns,
  routeLegColumns,
  perceptionColumns,
  deductionColumns,
} from './driverSettlementColumns';
import { DriverSettlementTabId } from './useDriverSettlementState';

interface DriverSettlementTabsProps {
  activeTab: DriverSettlementTabId;
  settlements: DriverTripSettlementDto[];
  selectedSettlement: DriverTripSettlementDto | null;
  onSelectSettlement: (id: number) => Promise<void>;
  onAuthorize: () => Promise<void>;
  onStampCfdi: () => Promise<void>;
  onOpenAddLegModal: () => void;
  onOpenAddPerceptionModal: () => void;
  onOpenAddDeductionModal: () => void;
  onOpenFuelModal: () => void;
  onOpenDisburseModal: () => void;
}

export const DriverSettlementTabs: React.FC<DriverSettlementTabsProps> = ({
  activeTab,
  settlements,
  selectedSettlement,
  onSelectSettlement,
  onAuthorize,
  onStampCfdi,
  onOpenAddLegModal,
  onOpenAddPerceptionModal,
  onOpenAddDeductionModal,
  onOpenFuelModal,
  onOpenDisburseModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm min-h-[450px]">
      {activeTab === 'settlements' && (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-2 space-y-2">
            <div className="flex justify-between items-center text-xs text-[var(--vtx-textMuted)] font-medium px-1">
              <span>Listado de Liquidaciones ({settlements.length})</span>
              <span>Selecciona una para ver desglose</span>
            </div>

            <VortexDataTable
              columns={settlementColumns}
              data={settlements}
              emptyText="No hay liquidaciones registradas para esta empresa."
              onRowClick={(item) => onSelectSettlement(item.id)}
            />
          </div>

          {selectedSettlement ? (
            <div className="bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] p-5 space-y-5">
              <div className="flex justify-between items-start border-b border-[var(--vtx-borderDefault)] pb-3">
                <div>
                  <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">{selectedSettlement.settlementFolio}</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)]">{t('Operador:')} {selectedSettlement.operatorName}</p>
                </div>
                <VortexStatusBadge status={selectedSettlement.status} />
              </div>

              <div className="space-y-2 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] text-sm">
                <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                  <span>Sueldo Base Garantizado (LFT Art. 257):</span>
                  <span className="font-mono font-medium">${selectedSettlement.baseSalaryAmount.toFixed(2)}</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-semanticOkText)] font-medium">
                  <span>Total Percepciones & Bonos:</span>
                  <span className="font-mono">+${selectedSettlement.totalPerceptionsAmount.toFixed(2)}</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-semanticCritText)] font-medium">
                  <span>Total Deducciones & Viáticos:</span>
                  <span className="font-mono">-${selectedSettlement.totalDeductionsAmount.toFixed(2)}</span>
                </div>
                <div className="border-t border-[var(--vtx-borderDefault)] pt-2 flex justify-between text-base font-bold text-[var(--vtx-textPrimary)]">
                  <span>Neto a Dispersar:</span>
                  <span className="font-mono text-[var(--vtx-semanticOkText)]">
                    ${selectedSettlement.netPayableAmount.toFixed(2)} {selectedSettlement.currency}
                  </span>
                </div>
              </div>

              <div className="grid grid-cols-2 gap-3 text-xs">
                <div className="p-3 bg-[var(--vtx-semanticCryoBg)] rounded-lg border border-[var(--vtx-semanticCryoBorder)]">
                  <span className="text-[var(--vtx-textMuted)] block">Km Cargados / Vacíos:</span>
                  <span className="font-bold text-[var(--vtx-textPrimary)] font-mono">
                    {selectedSettlement.totalLoadedDistanceKm} / {selectedSettlement.totalEmptyDistanceKm} km
                  </span>
                </div>
                <div className="p-3 bg-[var(--vtx-semanticWarnBg)] rounded-lg border border-[var(--vtx-semanticWarnBorder)]">
                  <span className="text-[var(--vtx-textMuted)] block">Rendimiento Diésel:</span>
                  <span className="font-bold text-[var(--vtx-semanticWarnText)] font-mono">
                    {selectedSettlement.averageFuelEconomyKmPerLiter.toFixed(2)} km/L
                  </span>
                </div>
              </div>

              <div className="pt-2 space-y-2">
                {selectedSettlement.status === 'BORRADOR' && (
                  <VortexButton
                    variant="primary"
                    className="w-full"
                    onClick={onAuthorize}
                    icon={CheckCircle}
                  >
                    Dictaminar y Autorizar Liquidación
                  </VortexButton>
                )}

                {(selectedSettlement.status === 'AUTORIZADO' || selectedSettlement.status === 'BORRADOR') && (
                  <VortexButton
                    variant="cryo"
                    className="w-full"
                    onClick={onStampCfdi}
                    icon={FileCheck}
                  >
                    Timbrar CFDI Nómina 1.2
                  </VortexButton>
                )}

                {selectedSettlement.status === 'TIMBRADO' && (
                  <VortexButton
                    variant="success"
                    className="w-full"
                    onClick={onOpenDisburseModal}
                    icon={Banknote}
                  >
                    Dispersar Pago Bancario (SPEI)
                  </VortexButton>
                )}
              </div>
            </div>
          ) : (
            <div className="bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] p-8 text-center text-[var(--vtx-textMuted)]">
              Selecciona una liquidación para ver el detalle y ejecutar acciones.
            </div>
          )}
        </div>
      )}

      {activeTab === 'routeLegs' && selectedSettlement && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-lg">
                Tramos de Ruta - {selectedSettlement.settlementFolio} ({selectedSettlement.operatorName})
              </h3>
              <p className="text-[var(--vtx-textMuted)] text-sm">
                Desglose de tramos cargados vs vacíos con tarifas aplicadas por política de empresa
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="xs"
              icon={Plus}
              onClick={onOpenAddLegModal}
            >
              Agregar Tramo
            </VortexButton>
          </div>

          <VortexDataTable
            columns={routeLegColumns}
            data={selectedSettlement.routeLegs || []}
            emptyText="No hay tramos registrados para esta liquidación."
          />
        </div>
      )}

      {activeTab === 'perceptions' && selectedSettlement && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-lg">
                Percepciones y Bonos de Operador ({selectedSettlement.settlementFolio})
              </h3>
              <p className="text-[var(--vtx-textMuted)] text-sm">
                Comisión flete, kilometraje, sueldo garantía LFT y bonos de puntualidad/ahorro
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="xs"
              icon={Plus}
              onClick={onOpenAddPerceptionModal}
            >
              
              {t('Agregar Percepción')}
            </VortexButton>
          </div>

          <VortexDataTable
            columns={perceptionColumns}
            data={selectedSettlement.perceptions || []}
            emptyText="No hay percepciones registradas."
          />
        </div>
      )}

      {activeTab === 'deductions' && selectedSettlement && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-lg">
                Deducciones y Amortización de Anticipos ({selectedSettlement.settlementFolio})
              </h3>
              <p className="text-[var(--vtx-textMuted)] text-sm">
                Descuentos de anticipos, diésel thermo, casetas o penalizaciones
              </p>
            </div>
            <VortexButton
              variant="danger"
              size="xs"
              icon={Plus}
              onClick={onOpenAddDeductionModal}
            >
              
              {t('Agregar Deducción')}
            </VortexButton>
          </div>

          <VortexDataTable
            columns={deductionColumns}
            data={selectedSettlement.deductions || []}
            emptyText="No hay deducciones registradas."
          />
        </div>
      )}

      {activeTab === 'fuelEconomy' && selectedSettlement && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-lg">
                Auditoría y Rendimiento de Combustible ({selectedSettlement.settlementFolio})
              </h3>
              <p className="text-[var(--vtx-textMuted)] text-sm">
                Evaluación contra meta de rendimiento por política de empresa.
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="xs"
              icon={Fuel}
              onClick={onOpenFuelModal}
            >
              Evaluar Rendimiento
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)]">
              <span className="text-xs text-[var(--vtx-textMuted)] block">Litros Consumidos Reales:</span>
              <span className="text-xl font-bold text-[var(--vtx-textPrimary)] font-mono">
                {selectedSettlement.totalDieselLitersReal.toFixed(1)} Lts
              </span>
            </div>
            <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)]">
              <span className="text-xs text-[var(--vtx-textMuted)] block">Rendimiento Real Obtenido:</span>
              <span className="text-xl font-bold text-[var(--vtx-semanticWarnText)] font-mono">
                {selectedSettlement.averageFuelEconomyKmPerLiter.toFixed(2)} km/L
              </span>
            </div>
            <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)]">
              <span className="text-xs text-[var(--vtx-textMuted)] block">Bono (+) / Penalización (-):</span>
              <span className={`text-xl font-bold font-mono ${selectedSettlement.fuelBonusOrPenaltyAmount >= 0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'}`}>
                ${selectedSettlement.fuelBonusOrPenaltyAmount.toFixed(2)} MXN
              </span>
            </div>
          </div>
        </div>
      )}

      {activeTab === 'stamping' && selectedSettlement && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-lg">
                Comprobante Fiscal Digital por Internet (CFDI Nómina 1.2)
              </h3>
              <p className="text-[var(--vtx-textMuted)] text-sm">
                Certificación PAC, sellos digitales y cadena original SAT para la liquidación {selectedSettlement.settlementFolio}
              </p>
            </div>
            {!selectedSettlement.fiscalStamp && (
              <VortexButton
                variant="cryo"
                size="xs"
                icon={FileCheck}
                onClick={onStampCfdi}
              >
                Timbrar CFDI SAT
              </VortexButton>
            )}
          </div>

          {selectedSettlement.fiscalStamp ? (
            <div className="space-y-4 bg-[var(--vtx-semanticCritBg)] p-5 rounded-xl border border-[var(--vtx-semanticCritBorder)]">
              <div className="flex items-center gap-2 text-[var(--vtx-semanticCritText)] font-bold">
                <CheckCircle className="h-5 w-5 text-[var(--vtx-semanticCritText)]" />
                <span>CFDI TIMBRADO Y VIGENTE ANTE EL SAT</span>
              </div>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4 text-xs font-mono">
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Folio Fiscal (UUID):</span>
                  <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedSettlement.fiscalStamp.uuid}</span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">No. Certificado PAC:</span>
                  <span className="text-[var(--vtx-textPrimary)]">{selectedSettlement.fiscalStamp.pacCertificateNumber}</span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Fecha y Hora de Certificación:</span>
                  <span className="text-[var(--vtx-textPrimary)]">{new Date(selectedSettlement.fiscalStamp.stampedAtUtc).toLocaleString()}</span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Proveedor Autorizado de Certificación (PAC):</span>
                  <span className="text-[var(--vtx-textPrimary)]">{selectedSettlement.fiscalStamp.pacProviderName}</span>
                </div>
              </div>

              <div className="space-y-2 pt-2">
                <div>
                  <span className="text-xs text-[var(--vtx-textMuted)] block font-semibold">Cadena Original del Complemento de Certificación Digital del SAT:</span>
                  <div className="bg-[var(--vtx-bgSurface)] p-2 rounded border text-[11px] font-mono break-all text-[var(--vtx-textSecondary)]">
                    {selectedSettlement.fiscalStamp.originalChainSat}
                  </div>
                </div>
                <div>
                  <span className="text-xs text-[var(--vtx-textMuted)] block font-semibold">Sello Digital del SAT:</span>
                  <div className="bg-[var(--vtx-bgSurface)] p-2 rounded border text-[11px] font-mono break-all text-[var(--vtx-textSecondary)]">
                    {selectedSettlement.fiscalStamp.digitalSealSat}
                  </div>
                </div>
              </div>
            </div>
          ) : (
            <div className="p-8 text-center text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)]">
              Esta liquidación aún no cuenta con timbre fiscal CFDI Nómina 1.2.
            </div>
          )}
        </div>
      )}
    </div>
  );
};
