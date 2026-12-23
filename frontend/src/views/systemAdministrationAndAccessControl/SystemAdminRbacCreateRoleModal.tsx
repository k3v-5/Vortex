import React from 'react';
import { VortexButton, VortexModal, VortexValidatedInput, useVortexI18n } from '../../components/vortex';
import type { CreateSecurityRoleCommand } from '../../types/rbac';

interface SystemAdminRbacCreateRoleModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateSecurityRoleCommand;
  onChange: (form: CreateSecurityRoleCommand) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const SystemAdminRbacCreateRoleModal: React.FC<SystemAdminRbacCreateRoleModalProps> = ({
  isOpen,
  onClose,
  form,
  onChange,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title="Registrar Nuevo Rol de Seguridad">
      <form onSubmit={onSubmit} className="space-y-4">
        <VortexValidatedInput
          label="Código de Rol (ej. AUDITOR_EXTERNO)"
          value={form.code}
          onChange={(val) => onChange({ ...form, code: val.toUpperCase() })}
          placeholder="ROL_CODIGO"
          ruleType="REQUIRED"
        />
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Nombre (Español)"
            value={form.nameEs}
            onChange={(val) => onChange({ ...form, nameEs: val })}
            placeholder={t('Auditor Externo')}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Nombre (Inglés)"
            value={form.nameEn}
            onChange={(val) => onChange({ ...form, nameEn: val })}
            placeholder="External Auditor"
            ruleType="REQUIRED"
          />
        </div>
        <VortexValidatedInput
          label="Descripción del Rol"
          value={form.description || ''}
          onChange={(val) => onChange({ ...form, description: val })}
          placeholder="Propósito y alcance operativo del rol..."
        />
        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>{t('Cancelar')}</VortexButton>
          <VortexButton variant="primary" type="submit">Guardar Rol</VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
