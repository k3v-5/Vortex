import React from 'react';
import {
  VortexModal,
  VortexValidatedInput,
  VortexInput,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  CreateCrmCompanyAccountRequest,
  RegisterCrmContactRequest,
  RegisterCrmExecutiveRequest,
} from '../../types/modular-engine';

interface AccountModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateCrmCompanyAccountRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateCrmCompanyAccountRequest>>;
  isSubmitting: boolean;
  onSubmit: () => void;
}

export const AccountModal: React.FC<AccountModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  isSubmitting,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Nueva Cuenta Comercial / Cliente"
    >
      <div className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label="Código de Cuenta"
            value={form.accountCode}
            onChange={(v) => setForm((prev) => ({ ...prev, accountCode: v }))}
            placeholder="CLI-001"
          />
          <VortexValidatedInput
            label="RFC Contribuyente"
            value={form.taxIdRfc}
            onChange={(v) => setForm((prev) => ({ ...prev, taxIdRfc: v }))}
            placeholder="XAXX010101000"
            ruleType="RFC"
          />
        </div>
        <VortexValidatedInput
          label="Razón Social (Legal)"
          value={form.legalName}
          onChange={(v) => setForm((prev) => ({ ...prev, legalName: v }))}
          placeholder="Distribuidora Logística S.A. de C.V."
        />
        <VortexValidatedInput
          label={t('Nombre Comercial')}
          value={form.tradeName}
          onChange={(v) => setForm((prev) => ({ ...prev, tradeName: v }))}
          placeholder="DisLog"
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label="Teléfono Principal"
            value={form.mainPhoneNumber}
            onChange={(v) => setForm((prev) => ({ ...prev, mainPhoneNumber: v }))}
            placeholder="55-1234-5678"
          />
          <VortexValidatedInput
            label={t('Correo Electrónico')}
            value={form.mainEmail}
            onChange={(v) => setForm((prev) => ({ ...prev, mainEmail: v }))}
            placeholder="contacto@empresa.com"
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Términos de Crédito (Días)
            </label>
            <VortexInput
              type="number"
              value={String(form.creditTermsDays)}
              onChange={(val) => setForm((prev) => ({ ...prev, creditTermsDays: Number(val) || 0 }))}
              placeholder="30"
              size="sm"
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Límite de Crédito (MXN)
            </label>
            <VortexInput
              type="number"
              value={String(form.creditLimitAmount)}
              onChange={(val) => setForm((prev) => ({ ...prev, creditLimitAmount: Number(val) || 0 }))}
              placeholder="500000"
              size="sm"
            />
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
            
            {t('Guardar Cuenta')}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};

interface ContactModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: RegisterCrmContactRequest;
  setForm: React.Dispatch<React.SetStateAction<RegisterCrmContactRequest>>;
  isSubmitting: boolean;
  onSubmit: () => void;
}

export const ContactModal: React.FC<ContactModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  isSubmitting,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title="Registrar Contacto de Cuenta">
      <div className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label={t('Nombre')}
            value={form.firstName}
            onChange={(v) => setForm((prev) => ({ ...prev, firstName: v }))}
            placeholder="Juan"
          />
          <VortexValidatedInput
            label="Apellidos"
            value={form.lastName}
            onChange={(v) => setForm((prev) => ({ ...prev, lastName: v }))}
            placeholder="Pérez García"
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label="Puesto / Cargo"
            value={form.jobTitle}
            onChange={(v) => setForm((prev) => ({ ...prev, jobTitle: v }))}
            placeholder={t('Gerente de Compras')}
          />
          <VortexValidatedInput
            label={t('Departamento')}
            value={form.department}
            onChange={(v) => setForm((prev) => ({ ...prev, department: v }))}
            placeholder={t('Cadena de Suministro')}
          />
        </div>
        <VortexValidatedInput
          label={t('Correo Electrónico')}
          value={form.emailAddress}
          onChange={(v) => setForm((prev) => ({ ...prev, emailAddress: v }))}
          placeholder="juan.perez@empresa.com"
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label="Teléfono Directo"
            value={form.phoneNumber}
            onChange={(v) => setForm((prev) => ({ ...prev, phoneNumber: v }))}
            placeholder="55-1122-3344"
          />
          <VortexValidatedInput
            label="Teléfono Móvil"
            value={form.mobileNumber}
            onChange={(v) => setForm((prev) => ({ ...prev, mobileNumber: v }))}
            placeholder="55-9988-7766"
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
            Guardar Contacto
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};

interface ExecutiveModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: RegisterCrmExecutiveRequest;
  setForm: React.Dispatch<React.SetStateAction<RegisterCrmExecutiveRequest>>;
  isSubmitting: boolean;
  onSubmit: () => void;
}

export const ExecutiveModal: React.FC<ExecutiveModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  isSubmitting,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title="Registrar Ejecutivo Comercial">
      <div className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label="Número de Empleado"
            value={form.employeeNumber}
            onChange={(v) => setForm((prev) => ({ ...prev, employeeNumber: v }))}
            placeholder="EJC-101"
          />
          <VortexValidatedInput
            label={t('Nombre Completo')}
            value={form.fullName}
            onChange={(v) => setForm((prev) => ({ ...prev, fullName: v }))}
            placeholder="Lic. Roberto Sánchez"
          />
        </div>
        <VortexValidatedInput
          label="Correo Corporativo"
          value={form.corporateEmail}
          onChange={(v) => setForm((prev) => ({ ...prev, corporateEmail: v }))}
          placeholder="roberto.sanchez@vortexlogistics.com"
        />
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Cuota Mensual (MXN)
            </label>
            <VortexInput
              type="number"
              value={String(form.monthlySalesQuota)}
              onChange={(val) => setForm((prev) => ({ ...prev, monthlySalesQuota: Number(val) || 0 }))}
              placeholder="1500000"
              size="sm"
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              % Comisión
            </label>
            <VortexInput
              type="number"
              value={String(form.commissionPercentage)}
              onChange={(val) => setForm((prev) => ({ ...prev, commissionPercentage: Number(val) || 0 }))}
              placeholder="2.5"
              size="sm"
            />
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
            Guardar Ejecutivo
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
