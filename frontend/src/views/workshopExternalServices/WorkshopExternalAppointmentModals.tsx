import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  ShopBayAppointmentCalendarDto,
  CreateShopBayAppointmentDto,
  ConfirmShopBayAppointmentDto,
  ReceiveUnitAtShopBayDto,
} from '../../types/modular-engine';
import { Calendar, CheckCircle2, Wrench } from 'lucide-react';

interface AppointmentModalsProps {
  showCreateApptModal: boolean;
  setShowCreateApptModal: (val: boolean) => void;
  createApptForm: CreateShopBayAppointmentDto;
  setCreateApptForm: (val: CreateShopBayAppointmentDto) => void;
  handleCreateAppt: (e: React.FormEvent) => void;

  showConfirmApptModal: boolean;
  setShowConfirmApptModal: (val: boolean) => void;
  selectedApptForAction: ShopBayAppointmentCalendarDto | null;
  confirmApptForm: ConfirmShopBayAppointmentDto;
  setConfirmApptForm: (val: ConfirmShopBayAppointmentDto) => void;
  handleConfirmAppt: (e: React.FormEvent) => void;

  showReceiveUnitModal: boolean;
  setShowReceiveUnitModal: (val: boolean) => void;
  receiveUnitForm: ReceiveUnitAtShopBayDto;
  setReceiveUnitForm: (val: ReceiveUnitAtShopBayDto) => void;
  handleReceiveUnit: (e: React.FormEvent) => void;
}

export const WorkshopExternalAppointmentModals: React.FC<AppointmentModalsProps> = ({
  showCreateApptModal,
  setShowCreateApptModal,
  createApptForm,
  setCreateApptForm,
  handleCreateAppt,
  showConfirmApptModal,
  setShowConfirmApptModal,
  selectedApptForAction,
  confirmApptForm,
  setConfirmApptForm,
  handleConfirmAppt,
  showReceiveUnitModal,
  setShowReceiveUnitModal,
  receiveUnitForm,
  setReceiveUnitForm,
  handleReceiveUnit,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateApptModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateApptModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Calendar className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Programar Cita en Bahía de Taller
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateAppt} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Taller y Bahía Receptora</label>
              <VortexInput
                required
                value={createApptForm.workshopName}
                onChange={(val) => setCreateApptForm({ ...createApptForm, workshopName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Económico')}</label>
                <VortexInput
                  required
                  value={createApptForm.tractorEconomicNumber}
                  onChange={(val) => setCreateApptForm({ ...createApptForm, tractorEconomicNumber: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Placas')}</label>
                <VortexInput
                  required
                  value={createApptForm.tractorPlate}
                  onChange={(val) => setCreateApptForm({ ...createApptForm, tractorPlate: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Duración Est. (Horas)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(createApptForm.estimatedDurationHours)}
                  onChange={(val) => setCreateApptForm({ ...createApptForm, estimatedDurationHours: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Motivo Cita</label>
                <VortexInput
                  required
                  value={createApptForm.reasonCategory}
                  onChange={(val) => setCreateApptForm({ ...createApptForm, reasonCategory: val })}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Fecha Programada (UTC)</label>
              <VortexInput
                type="datetime-local"
                required
                value={createApptForm.scheduledDateUtc.slice(0, 16)}
                onChange={(val) => setCreateApptForm({ ...createApptForm, scheduledDateUtc: new Date(val).toISOString() })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateApptModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Agendar Cita
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showConfirmApptModal && selectedApptForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowConfirmApptModal(false)}
          title={
            <span className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Confirmar Asignación de Bahía ({selectedApptForAction.appointmentFolio})
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleConfirmAppt} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Confirmado por (Jefe de Taller)</label>
              <VortexInput
                required
                value={confirmApptForm.confirmedByUsername}
                onChange={(val) => setConfirmApptForm({ ...confirmApptForm, confirmedByUsername: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Notas de Confirmación / Bahía Asignada</label>
              <VortexTextarea
                required
                rows={3}
                value={confirmApptForm.confirmationNotes}
                onChange={(val) => setConfirmApptForm({ ...confirmApptForm, confirmationNotes: val })}
              />
            </div>
            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowConfirmApptModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Confirmar Bahía
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReceiveUnitModal && selectedApptForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReceiveUnitModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Wrench className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Recepción de Unidad en Bahía
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleReceiveUnit} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Mecánico Líder Receptor</label>
              <VortexInput
                required
                value={receiveUnitForm.receivedByMechanicUsername}
                onChange={(val) => setReceiveUnitForm({ ...receiveUnitForm, receivedByMechanicUsername: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">ID Orden de Trabajo de Taller Vinculada</label>
              <VortexInput
                type="number"
                required
                value={String(receiveUnitForm.associatedWorkOrderId || 1001)}
                onChange={(val) => setReceiveUnitForm({ ...receiveUnitForm, associatedWorkOrderId: Number(val) })}
              />
            </div>
            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowReceiveUnitModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
              >
                Registrar Recepción y Arrancar Tareas
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
