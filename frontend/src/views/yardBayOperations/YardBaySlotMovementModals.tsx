import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type { useYardBayState } from './useYardBayState';
import type { useYardBayOperations } from './useYardBayOperations';

interface YardBaySlotMovementModalsProps {
  state: ReturnType<typeof useYardBayState>;
  operations: ReturnType<typeof useYardBayOperations>;
}

export const YardBaySlotMovementModals: React.FC<YardBaySlotMovementModalsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const {
    showAssignModal, setShowAssignModal,
    assigningSlot,
    assignForm, setAssignForm,
    showCreateSlotModal, setShowCreateSlotModal,
    slotForm, setSlotForm, slotTypeOptions,
    showCreateMovementModal, setShowCreateMovementModal,
    movementForm, setMovementForm, movementReasonOptions,
    startMovementId, setStartMovementId,
    startForm, setStartForm,
    completeMovementId, setCompleteMovementId,
    completeForm, setCompleteForm,
  } = state;

  const {
    handleConfirmAssign,
    handleCreateSlot,
    handleCreateMovement,
    handleStartMovement,
    handleCompleteMovement,
  } = operations;

  return (
    <>
      {showAssignModal && assigningSlot && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAssignModal(false)}
          title={t('Asignar Ocupante a Bahía')}
          subtitle={`Bahía / Cajón ${assigningSlot.slotNumber} (${assigningSlot.blockZone})`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleConfirmAssign} className="space-y-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Económico Tractocamión</label>
              <VortexInput
                placeholder="Ej. T-101"
                value={assignForm.currentUnitEconomicNumber || ''}
                onChange={(val) => setAssignForm({ ...assignForm, currentUnitEconomicNumber: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Económico Remolque / Caja</label>
              <VortexInput
                placeholder="Ej. R-201"
                value={assignForm.currentTrailerEconomicNumber || ''}
                onChange={(val) => setAssignForm({ ...assignForm, currentTrailerEconomicNumber: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Contenedor / VIN / Booking</label>
              <VortexInput
                placeholder="Ej. MSCU-9988123"
                value={assignForm.currentVinOrContainer || ''}
                onChange={(val) => setAssignForm({ ...assignForm, currentVinOrContainer: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Notas / Observaciones')}</label>
              <VortexTextarea
                rows={2}
                placeholder={t('Detalles de la asignación...')}
                value={assignForm.notes || ''}
                onChange={(val) => setAssignForm({ ...assignForm, notes: val })}
              />
            </div>

            <div className="pt-3 border-t flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAssignModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                
                {t('Confirmar Asignación')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateSlotModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateSlotModal(false)}
          title="Nueva Bahía o Cajón"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateSlot} className="space-y-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Número / Código de Cajón</label>
              <VortexInput
                required
                placeholder="Ej. RAMPA-08 o CAJON-C12"
                value={slotForm.slotNumber}
                onChange={(val) => setSlotForm({ ...slotForm, slotNumber: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Zona / Bloque</label>
                <VortexInput
                  required
                  placeholder="Ej. ZONA_A"
                  value={slotForm.blockZone}
                  onChange={(val) => setSlotForm({ ...slotForm, blockZone: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Tipo de Slot</label>
                <VortexSelect
                  value={slotForm.slotType}
                  onChange={(val) => setSlotForm({ ...slotForm, slotType: val })}
                  options={slotTypeOptions.filter((o) => o.value !== '')}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Notas')}</label>
              <VortexTextarea
                rows={2}
                value={slotForm.notes || ''}
                onChange={(val) => setSlotForm({ ...slotForm, notes: val })}
              />
            </div>

            <div className="pt-3 border-t flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateSlotModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Crear Bahía
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateMovementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateMovementModal(false)}
          title={t('Despachar Orden de Maniobra')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateMovement} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Unidad / Remolque')}</label>
                <VortexInput
                  required
                  placeholder="Ej. R-201"
                  value={movementForm.unitOrTrailerIdentifier}
                  onChange={(val) => setMovementForm({ ...movementForm, unitOrTrailerIdentifier: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Contenedor / Booking</label>
                <VortexInput
                  placeholder="Ej. MSCU-123456"
                  value={movementForm.containerOrBooking || ''}
                  onChange={(val) => setMovementForm({ ...movementForm, containerOrBooking: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Cajón / Bahía Origen</label>
                <VortexInput
                  required
                  placeholder={t('Ej. CAJON-A01')}
                  value={movementForm.originSlotCode}
                  onChange={(val) => setMovementForm({ ...movementForm, originSlotCode: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Cajón / Bahía Destino</label>
                <VortexInput
                  required
                  placeholder="Ej. RAMPA-02"
                  value={movementForm.destinationSlotCode}
                  onChange={(val) => setMovementForm({ ...movementForm, destinationSlotCode: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Motivo de Maniobra</label>
                <VortexSelect
                  value={movementForm.movementReason}
                  onChange={(val) => setMovementForm({ ...movementForm, movementReason: val })}
                  options={movementReasonOptions}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Tracto Mula Económico</label>
                <VortexInput
                  placeholder="Ej. MULA-01"
                  value={movementForm.yardMuleEconomicNumber || ''}
                  onChange={(val) => setMovementForm({ ...movementForm, yardMuleEconomicNumber: val })}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Operador Maniobrista (Yard Jockey)</label>
              <VortexInput
                required
                placeholder="Nombre completo del maniobrista..."
                value={movementForm.yardOperatorFullName}
                onChange={(val) => setMovementForm({ ...movementForm, yardOperatorFullName: val })}
              />
            </div>

            <div className="pt-3 border-t flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateMovementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Programar Maniobra
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {startMovementId && (
        <VortexModal
          isOpen={true}
          onClose={() => setStartMovementId(null)}
          title={t('Iniciar Maniobra')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleStartMovement} className="space-y-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Tracto Mula</label>
              <VortexInput
                value={startForm.yardMuleEconomicNumber || ''}
                onChange={(val) => setStartForm({ ...startForm, yardMuleEconomicNumber: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Operador Maniobrista</label>
              <VortexInput
                value={startForm.yardOperatorFullName || ''}
                onChange={(val) => setStartForm({ ...startForm, yardOperatorFullName: val })}
              />
            </div>

            <div className="pt-3 border-t flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setStartMovementId(null)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Confirmar Inicio
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {completeMovementId && (
        <VortexModal
          isOpen={true}
          onClose={() => setCompleteMovementId(null)}
          title={t('Finalizar Maniobra')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCompleteMovement} className="space-y-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Duración del Ciclo (Minutos)</label>
              <VortexInput
                type="number"
                required
                value={String(completeForm.cycleDurationMinutes)}
                onChange={(val) => setCompleteForm({ ...completeForm, cycleDurationMinutes: Number(val) })}
              />
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Observaciones de Entrega</label>
              <VortexTextarea
                rows={2}
                value={completeForm.notes || ''}
                onChange={(val) => setCompleteForm({ ...completeForm, notes: val })}
              />
            </div>

            <div className="pt-3 border-t flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setCompleteMovementId(null)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
              >
                Confirmar Conclusión
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
