import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import {
  ConfigureOperatingSchedulePayload,
  AssignClientPayload,
} from '../../types/modular-engine';

interface DistributionNetworkScheduleAndClientModalsProps {
  showScheduleModal: boolean;
  onCloseScheduleModal: () => void;
  scheduleForm: ConfigureOperatingSchedulePayload;
  setScheduleForm: React.Dispatch<React.SetStateAction<ConfigureOperatingSchedulePayload>>;
  onSaveSchedule: (e: React.FormEvent) => void;

  showClientModal: boolean;
  onCloseClientModal: () => void;
  clientForm: AssignClientPayload;
  setClientForm: React.Dispatch<React.SetStateAction<AssignClientPayload>>;
  onSaveClient: (e: React.FormEvent) => void;
}

export const DistributionNetworkScheduleAndClientModals: React.FC<
  DistributionNetworkScheduleAndClientModalsProps
> = ({
  showScheduleModal,
  onCloseScheduleModal,
  scheduleForm,
  setScheduleForm,
  onSaveSchedule,
  showClientModal,
  onCloseClientModal,
  clientForm,
  setClientForm,
  onSaveClient,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showScheduleModal}
        onClose={onCloseScheduleModal}
        title={t('Horarios de Recepción & Contactos Responsables')}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={onSaveSchedule} className="space-y-4">
          <VortexInput
            label="Ventana de Horario"
            value={scheduleForm.receptionHours}
            onChange={(val) => setScheduleForm({ ...scheduleForm, receptionHours: val })}
            required
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Contacto Principal"
              value={scheduleForm.contactPerson}
              onChange={(val) => setScheduleForm({ ...scheduleForm, contactPerson: val })}
              required
            />
            <VortexInput
              label="Teléfono Directo"
              value={scheduleForm.phoneNumber}
              onChange={(val) => setScheduleForm({ ...scheduleForm, phoneNumber: val })}
            />
          </div>

          <VortexInput
            label="Correo de Alertas & Notificaciones"
            type="email"
            value={scheduleForm.managerEmail}
            onChange={(val) => setScheduleForm({ ...scheduleForm, managerEmail: val })}
            required
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={onCloseScheduleModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Guardar Horarios
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showClientModal}
        onClose={onCloseClientModal}
        title="Vincular Cuenta de Cliente al Centro de Distribución"
        maxWidthClass="max-w-lg"
      >
        <form onSubmit={onSaveClient} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código de Cliente"
              value={clientForm.clientCode}
              onChange={(val) => setClientForm({ ...clientForm, clientCode: val })}
              required
            />
            <VortexInput
              label="Código de Convenio"
              value={clientForm.agreementCode}
              onChange={(val) => setClientForm({ ...clientForm, agreementCode: val })}
            />
          </div>

          <VortexInput
            label="Nombre o Razón del Cliente"
            value={clientForm.clientName}
            onChange={(val) => setClientForm({ ...clientForm, clientName: val })}
            required
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={onCloseClientModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Vincular Cliente
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
