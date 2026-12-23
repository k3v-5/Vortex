import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import {
  RouteLegSequenceDto,
  RecordRouteLegExecutionCommand,
  RouteLegDto,
} from '../../types/modular-engine';

interface RoutePlanningSequenceAndExecutionModalsProps {
  showSequenceModal: boolean;
  routeSequence: RouteLegSequenceDto[];
  sequenceColumns: VortexDataTableColumn<RouteLegSequenceDto>[];
  loading: boolean;
  onCloseSequenceModal: () => void;
  onSaveSequence: () => void;

  showExecutionModal: boolean;
  executionForm: RecordRouteLegExecutionCommand;
  legs: RouteLegDto[];
  onCloseExecutionModal: () => void;
  onChangeExecutionForm: (form: RecordRouteLegExecutionCommand) => void;
  onSubmitExecution: (e: React.FormEvent) => void;
}

export const RoutePlanningSequenceAndExecutionModals: React.FC<RoutePlanningSequenceAndExecutionModalsProps> = ({
  showSequenceModal,
  routeSequence,
  sequenceColumns,
  loading,
  onCloseSequenceModal,
  onSaveSequence,
  showExecutionModal,
  executionForm,
  legs,
  onCloseExecutionModal,
  onChangeExecutionForm,
  onSubmitExecution,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showSequenceModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseSequenceModal}
          title={<>Itinerario y Secuencia de Tramos</>}
          subtitle={<>Orden secuencial de paso para cálculo de kilometraje acumulado</>}
          maxWidthClass="max-w-3xl"
        >
          <div className="mt-4">
            <VortexDataTable
              data={routeSequence}
              columns={sequenceColumns}
              emptyMessage="Esta ruta no tiene tramos asignados aún."
            />

            <div className="pt-6 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3 mt-6">
              <VortexButton
                variant="secondary"
                onClick={onCloseSequenceModal}
              >
                
                {t('Cerrar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onSaveSequence}
                loading={loading} disabled={loading || routeSequence.length === 0}
              >
                Guardar Itinerario
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showExecutionModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseExecutionModal}
          title={<>Registrar Ejecución de Tramo</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitExecution} className="mt-4 space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">ID Asignación de Viaje</label>
                <VortexInput
                  type="number"
                  min={1}
                  value={String(executionForm.tripAssignmentId)}
                  onChange={(val) => onChangeExecutionForm({ ...executionForm, tripAssignmentId: Number(val) })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Folio de Viaje')}</label>
                <VortexInput
                  value={executionForm.tripFolio}
                  onChange={(val) => onChangeExecutionForm({ ...executionForm, tripFolio: String(val) })}
                  required
                />
              </div>
            </div>
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tramo Ejecutado</label>
              <VortexSelect
                value={String(executionForm.routeLegId)}
                options={[
                  { value: '0', label: 'Seleccionar tramo' },
                  ...legs.map((l) => ({ value: String(l.id), label: `${l.legCode} - ${l.legName}` }))
                ]}
                onChange={(val) => onChangeExecutionForm({ ...executionForm, routeLegId: Number(val) })}
                required
              />
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('ID Operador')}</label>
                <VortexInput
                  type="number"
                  min={1}
                  value={String(executionForm.driverId)}
                  onChange={(val) => onChangeExecutionForm({ ...executionForm, driverId: Number(val) })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Operador')}</label>
                <VortexInput
                  value={executionForm.driverName}
                  onChange={(val) => onChangeExecutionForm({ ...executionForm, driverName: String(val) })}
                  placeholder="Nombre del operador"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Unidad Económica')}</label>
                <VortexInput
                  value={executionForm.vehicleEconomicNumber}
                  onChange={(val) => onChangeExecutionForm({ ...executionForm, vehicleEconomicNumber: String(val) })}
                  placeholder="Número económico"
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Km Registrados Reales</label>
                <VortexInput
                  type="number"
                  value={executionForm.recordedDistanceKm}
                  onChange={(val) => onChangeExecutionForm({ ...executionForm, recordedDistanceKm: Number(val) })}
                  min={1}
                  step={0.1}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Combustible Consumido (L)</label>
                <VortexInput
                  type="number"
                  value={executionForm.fuelConsumedLiters}
                  onChange={(val) => onChangeExecutionForm({ ...executionForm, fuelConsumedLiters: Number(val) })}
                  min={0}
                  step={0.1}
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Motivo de Desvío (si aplica)</label>
              <VortexInput
                value={executionForm.deviationReason || ''}
                onChange={(val) => onChangeExecutionForm({ ...executionForm, deviationReason: String(val) })}
                placeholder={t('Ej. Cierre de autopista por obras viales')}
              />
            </div>

            <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={onCloseExecutionModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Registrar en Bitácora
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
