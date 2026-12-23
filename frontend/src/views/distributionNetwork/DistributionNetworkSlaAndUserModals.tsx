import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  ConfigureSlaAgreementPayload,
  RegisterPortalUserPayload,
} from '../../types/modular-engine';

interface DistributionNetworkSlaAndUserModalsProps {
  showSlaModal: boolean;
  onCloseSlaModal: () => void;
  slaForm: ConfigureSlaAgreementPayload;
  setSlaForm: React.Dispatch<React.SetStateAction<ConfigureSlaAgreementPayload>>;
  onSaveSla: (e: React.FormEvent) => void;

  showUserModal: boolean;
  onCloseUserModal: () => void;
  userForm: RegisterPortalUserPayload;
  setUserForm: React.Dispatch<React.SetStateAction<RegisterPortalUserPayload>>;
  onSaveUser: (e: React.FormEvent) => void;
}

export const DistributionNetworkSlaAndUserModals: React.FC<
  DistributionNetworkSlaAndUserModalsProps
> = ({
  showSlaModal,
  onCloseSlaModal,
  slaForm,
  setSlaForm,
  onSaveSla,
  showUserModal,
  onCloseUserModal,
  userForm,
  setUserForm,
  onSaveUser,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showSlaModal}
        onClose={onCloseSlaModal}
        title={t('Configurar Acuerdo de Nivel de Servicio (SLA)')}
        maxWidthClass="max-w-lg"
      >
        <form onSubmit={onSaveSla} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Folio de Acuerdo"
              value={slaForm.agreementFolio}
              onChange={(val) => setSlaForm({ ...slaForm, agreementFolio: val })}
              required
            />
            <VortexInput
              label="Ventana Máx. Descarga (Min)"
              type="number"
              value={slaForm.maxUnloadingWindowMinutes}
              onChange={(val) =>
                setSlaForm({ ...slaForm, maxUnloadingWindowMinutes: Number(val) })
              }
              required
            />
          </div>

          <VortexInput
            label="Nombre del Nivel de Servicio"
            value={slaForm.serviceLevelName}
            onChange={(val) => setSlaForm({ ...slaForm, serviceLevelName: val })}
            required
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={onCloseSlaModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Registrar Acuerdo SLA
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showUserModal}
        onClose={onCloseUserModal}
        title={t('Crear Acceso al Portal de Distribuidores')}
        maxWidthClass="max-w-lg"
      >
        <form onSubmit={handleSaveUserForm} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Nombre de Usuario"
              value={userForm.username}
              onChange={(val) => setUserForm({ ...userForm, username: val })}
              required
            />
            <VortexSelect
              label="Rol Operativo"
              value={userForm.role}
              onChange={(val) => setUserForm({ ...userForm, role: val })}
              options={[
                { value: 'RECEPCIONISTA', label: 'Recepcionista de CEDIS' },
                { value: 'SUPERVISOR', label: 'Supervisor de Patio / Andén' },
                { value: 'GERENTE', label: 'Gerente de Logística' },
                { value: 'AUDITOR', label: 'Auditor de Calidad POD' },
              ]}
            />
          </div>

          <VortexInput
            label={t('Nombre Completo')}
            value={userForm.fullName}
            onChange={(val) => setUserForm({ ...userForm, fullName: val })}
            required
          />

          <VortexInput
            label={t('Correo Electrónico')}
            type="email"
            value={userForm.email}
            onChange={(val) => setUserForm({ ...userForm, email: val })}
            required
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={onCloseUserModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Generar Acceso
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );

  function handleSaveUserForm(e: React.FormEvent) {
    onSaveUser(e);
  }
};
