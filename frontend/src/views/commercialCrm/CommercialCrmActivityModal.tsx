import React from 'react';
import {
  VortexModal,
  VortexValidatedInput,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { ScheduleCrmActivityRequest } from '../../types/modular-engine';

interface ActivityModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: ScheduleCrmActivityRequest;
  setForm: React.Dispatch<React.SetStateAction<ScheduleCrmActivityRequest>>;
  isSubmitting: boolean;
  onSubmit: () => void;
}

export const ActivityModal: React.FC<ActivityModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  isSubmitting,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Agendar Actividad Comercial')}>
      <div className="space-y-3">
        <VortexValidatedInput
          label="Asunto"
          value={form.subject}
          onChange={(v) => setForm((prev) => ({ ...prev, subject: v }))}
          placeholder={t('Reunión de Cierre de Convenio')}
        />
        <VortexValidatedInput
          label="Descripción y Objetivos"
          value={form.description}
          onChange={(v) => setForm((prev) => ({ ...prev, description: v }))}
          placeholder={t('Presentar corridas financieras y tiempos de tránsito.')}
        />
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
            Agendar
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
