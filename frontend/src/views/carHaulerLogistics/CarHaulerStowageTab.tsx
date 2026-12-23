import React from 'react';
import { VortexButton, VortexSelect, useVortexI18n } from '../../components/vortex';
import {
  CarHaulerCarrierDto,
  CarHaulerLoadingAssignmentDto
} from '../../types/modular-engine';
import { api } from '../../api/client';

interface CarHaulerStowageTabProps {
  companyId: number;
  assignments: CarHaulerLoadingAssignmentDto[];
  selectedAssignment: CarHaulerLoadingAssignmentDto | null;
  carriers: CarHaulerCarrierDto[];
  setSelectedAssignment: (a: CarHaulerLoadingAssignmentDto) => void;
  setShowCarrierModal: (show: boolean) => void;
  onOpenStowModal: (position: number, deck: 'Upper' | 'Lower') => void;
  handleUnstowVin: (stowPositionId: number) => Promise<void>;
  showNotification: (type: 'success' | 'error', text: string) => void;
  loadData: () => Promise<void>;
}

export const CarHaulerStowageTab: React.FC<CarHaulerStowageTabProps> = ({
  companyId,
  assignments,
  selectedAssignment,
  carriers,
  setSelectedAssignment,
  setShowCarrierModal,
  onOpenStowModal,
  handleUnstowVin,
  showNotification,
  loadData
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
        <div className="flex items-center gap-4">
          <div className="w-96">
            <VortexSelect
              label="Madrina / Despacho"
              value={String(selectedAssignment?.id || '')}
              onChange={(val) => {
                const id = Number(val);
                const found = assignments.find((a) => a.id === id);
                if (found) setSelectedAssignment(found);
              }}
              options={assignments.map((a) => ({
                value: String(a.id),
                label: `${a.carrierEconomicNumber} - ${a.assignmentFolio} (${a.totalAssignedUnits} unidades) - ${a.status}`
              }))}
              size="sm"
            />
          </div>
          {selectedAssignment && (
            <div className="flex items-center gap-2 text-xs text-[var(--vtx-textMuted)]">
              <span>
                
                {t('Operador:')} <strong className="text-[var(--vtx-textPrimary)]">{selectedAssignment.primaryDriverName}</strong>
              </span>
              <span>
                | Altura:{' '}
                <strong
                  className={
                    selectedAssignment.maxMeasuredOverallHeightMeters > 4.25
                      ? 'text-[var(--vtx-semanticCritText)]'
                      : 'text-[var(--vtx-semanticOkText)]'
                  }
                >
                  {selectedAssignment.maxMeasuredOverallHeightMeters.toFixed(2)}m
                </strong>
              </span>
            </div>
          )}
        </div>

        <div className="flex items-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => setShowCarrierModal(true)}
          >
            + Alta Madrina
          </VortexButton>
          <VortexButton
            size="sm"
            onClick={() => {
              if (carriers.length > 0) {
                const carrierId = parseInt(prompt('ID de la madrina:', String(carriers[0].id)) || '', 10);
                const tractorEconomicNumber = prompt('Número económico del tracto:') || '';
                const primaryDriverId = parseInt(prompt('ID del operador:') || '', 10);
                const primaryDriverName = prompt('Nombre del operador:') || '';
                const comments = prompt('Comentarios:') || '';
                if (!carrierId || !tractorEconomicNumber || !primaryDriverId || !primaryDriverName) return;
                api.carHauler
                  .createLoadingAssignment({
                    companyId,
                    carrierId,
                    tractorEconomicNumber,
                    trailer1Plate: carriers[0].plateNumber,
                    primaryDriverId,
                    primaryDriverName,
                    comments
                  })
                  .then(() => {
                    showNotification('success', 'Nueva asignación de estiba creada.');
                    loadData();
                  });
              }
            }}
          >
            + Nuevo Embarque Madrina
          </VortexButton>
        </div>
      </div>

      {selectedAssignment && (
        <div className="bg-[var(--vtx-bgElevated)] p-6 rounded-2xl border border-[var(--vtx-borderStrong)] shadow-xl space-y-6">
          <div className="flex justify-between items-center border-b border-[var(--vtx-borderStrong)] pb-3">
            <div className="flex items-center gap-3">
              <span className="text-lg font-bold text-[var(--vtx-textPrimary)]">
                Estiba FVL: Madrina {selectedAssignment.carrierEconomicNumber}
              </span>
              <span
                className={`px-2 py-0.5 text-xs font-semibold rounded-full ${
                  selectedAssignment.status === 'EstibadoVerificado'
                    ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                    : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                }`}
              >
                {selectedAssignment.status}
              </span>
            </div>

            <div className="text-xs text-[var(--vtx-textMuted)] flex items-center gap-4">
              <span>
                Requisito Sujeción:{' '}
                <strong className="text-[var(--vtx-semanticCryoText)]">4 Correas Trinquete</strong>
              </span>
              <span>
                Límite Altura:{' '}
                <strong className="text-[var(--vtx-semanticCryoText)]">4.25 m (NOM-012)</strong>
              </span>
            </div>
          </div>

          <div>
            <div className="flex justify-between items-center mb-2">
              <h4 className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-semanticCryoText)] flex items-center gap-2">
                <span className="w-2 h-2 rounded-full bg-[var(--vtx-accentPrimary)]"></span>
                Piso Superior / Upper Deck (Capacidad: 6 autos)
              </h4>
              <span className="text-xs text-[var(--vtx-textMuted)]">Posición 1: Over-Cab (Sobre Cabina)</span>
            </div>

            <div className="grid grid-cols-2 md:grid-cols-6 gap-3">
              {[1, 2, 3, 4, 5, 6].map((posNum) => {
                const stowed = selectedAssignment.positions.find(
                  (p) => p.positionNumber === posNum && !p.isUnstowed
                );
                return (
                  <div
                    key={posNum}
                    className={`p-3.5 rounded-xl border transition-all flex flex-col justify-between min-h-[140px] ${
                      stowed
                        ? 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-semanticCryoBorder)] shadow-md shadow-indigo-950/20'
                        : 'bg-[var(--vtx-bgSurface)] border-dashed border-[var(--vtx-borderStrong)] hover:border-[var(--vtx-borderStrong)]'
                    }`}
                  >
                    <div className="flex justify-between items-start">
                      <span
                        className={`text-[11px] font-bold px-1.5 py-0.5 rounded ${
                          posNum === 1
                            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                            : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'
                        }`}
                      >
                        Pos #{posNum} {posNum === 1 && '(Over-Cab)'}
                      </span>
                      {stowed && (
                        <VortexButton
                          size="xs"
                          variant="ghost"
                          onClick={() => handleUnstowVin(stowed.id)}
                          title={t('Desestibar y entregar vehículo')}
                        >
                          ✕ Desligar
                        </VortexButton>
                      )}
                    </div>

                    {stowed ? (
                      <div className="my-2">
                        <div className="text-xs font-bold text-[var(--vtx-textPrimary)] truncate">{stowed.vin}</div>
                        <div className="text-[11px] text-[var(--vtx-semanticCryoText)] truncate">Estibado en rampa</div>
                        <div className="text-[10px] text-[var(--vtx-textMuted)] mt-1 flex items-center gap-1">
                          <span>🔗 {stowed.tieDownStrapsCount} Correas</span> |{' '}
                          <span>📐 {stowed.rampAngleDegrees}°</span>
                        </div>
                      </div>
                    ) : (
                      <div className="my-auto text-center py-2">
                        <span className="text-[11px] text-[var(--vtx-textMuted)] block mb-1">Posición Vacía</span>
                        <VortexButton
                          size="xs"
                          variant="secondary"
                          onClick={() => onOpenStowModal(posNum, 'Upper')}
                        >
                          + Estibar VIN
                        </VortexButton>
                      </div>
                    )}

                    <div className="text-[10px] text-[var(--vtx-textMuted)] pt-1 border-t border-[var(--vtx-borderStrong)] flex justify-between">
                      <span>Nivel Alto</span>
                      <span>Max 1.75m</span>
                    </div>
                  </div>
                );
              })}
            </div>
          </div>

          <div>
            <div className="flex justify-between items-center mb-2">
              <h4 className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-semanticCryoText)] flex items-center gap-2">
                <span className="w-2 h-2 rounded-full bg-[var(--vtx-accentPrimary)]"></span>
                Piso Inferior / Lower Deck (Capacidad: 4 autos - Panza Baja)
              </h4>
              <span className="text-xs text-[var(--vtx-textMuted)]">Sedanes & Compactos</span>
            </div>

            <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
              {[7, 8, 9, 10].map((posNum) => {
                const stowed = selectedAssignment.positions.find(
                  (p) => p.positionNumber === posNum && !p.isUnstowed
                );
                return (
                  <div
                    key={posNum}
                    className={`p-3.5 rounded-xl border transition-all flex flex-col justify-between min-h-[140px] ${
                      stowed
                        ? 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-semanticCryoBorder)] shadow-md shadow-sky-950/20'
                        : 'bg-[var(--vtx-bgSurface)] border-dashed border-[var(--vtx-borderStrong)] hover:border-[var(--vtx-borderStrong)]'
                    }`}
                  >
                    <div className="flex justify-between items-start">
                      <span className="text-[11px] font-bold px-1.5 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
                        Pos #{posNum} (Inferior)
                      </span>
                      {stowed && (
                        <VortexButton
                          size="xs"
                          variant="ghost"
                          onClick={() => handleUnstowVin(stowed.id)}
                          title={t('Desestibar y entregar vehículo')}
                        >
                          ✕ Desligar
                        </VortexButton>
                      )}
                    </div>

                    {stowed ? (
                      <div className="my-2">
                        <div className="text-xs font-bold text-[var(--vtx-textPrimary)] truncate">{stowed.vin}</div>
                        <div className="text-[11px] text-[var(--vtx-semanticCryoText)] truncate">Estibado en rampa</div>
                        <div className="text-[10px] text-[var(--vtx-textMuted)] mt-1 flex items-center gap-1">
                          <span>🔗 {stowed.tieDownStrapsCount} Correas</span> |{' '}
                          <span>📐 {stowed.rampAngleDegrees}°</span>
                        </div>
                      </div>
                    ) : (
                      <div className="my-auto text-center py-2">
                        <span className="text-[11px] text-[var(--vtx-textMuted)] block mb-1">Posición Vacía</span>
                        <VortexButton
                          size="xs"
                          variant="secondary"
                          onClick={() => onOpenStowModal(posNum, 'Lower')}
                        >
                          + Estibar VIN
                        </VortexButton>
                      </div>
                    )}

                    <div className="text-[10px] text-[var(--vtx-textMuted)] pt-1 border-t border-[var(--vtx-borderStrong)] flex justify-between">
                      <span>Panza Baja</span>
                      <span>Max 1.48m</span>
                    </div>
                  </div>
                );
              })}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
