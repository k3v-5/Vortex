import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import type {
  TerminateEmployeePayload,
  RegisterDriverLicensePayload,
  RegisterEmployeeBankAccountPayload,
} from './types';
import {
  VortexButton,
  VortexModal,
  VortexValidatedInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';

interface TerminateEmployeeModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: TerminateEmployeePayload;
  setForm: (form: TerminateEmployeePayload) => void;
  onSubmit: () => void;
  isSubmitting: boolean;
}

export const TerminateEmployeeModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  isSubmitting,
}: TerminateEmployeeModalProps) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && form.authorizedBy !== sessionAuthorizer) {
      setForm({ ...form, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, form.authorizedBy]);

  return (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title={t('Baja Formal de Trabajador · Finiquito / Liquidación LFT')}
    maxWidthClass="max-w-xl"
  >
    <div className="space-y-4">
      <p className="text-xs text-[var(--vtx-textMuted)]">
        Registra el término de la relación laboral, actualiza el expediente a TERMINATED y asienta el movimiento en el Kardex.
      </p>

      <VortexValidatedInput
        label="Fecha de Baja"
        value={form.terminationDate}
        onChange={(val: string) => setForm({ ...form, terminationDate: val })}
        ruleType="REQUIRED"
      />

      <VortexValidatedInput
        label="Motivo de Baja (LFT)"
        value={form.reason}
        onChange={(val: string) => setForm({ ...form, reason: val })}
        placeholder={t('Ej. Renuncia voluntaria / Mutuo acuerdo Art. 53 LFT')}
        ruleType="REQUIRED"
      />

      <VortexValidatedInput
        label={t('Autorizado Por')}
        readOnly
        disabled
        value={sessionAuthorizer}
        onChange={() => {}}
        ruleType="REQUIRED"
      />

      <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
        <VortexButton variant="ghost" onClick={onClose}>
          
          {t('Cancelar')}
        </VortexButton>
        <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
          Confirmar Baja
        </VortexButton>
      </div>
    </div>
  </VortexModal>
  );
};

interface DriverLicenseModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: RegisterDriverLicensePayload;
  setForm: (form: RegisterDriverLicensePayload) => void;
  onSubmit: () => void;
  isSubmitting: boolean;
}

export const DriverLicenseModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  isSubmitting,
}: DriverLicenseModalProps) => (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title="Registrar Licencia Federal SICT"
    maxWidthClass="max-w-xl"
  >
    <div className="space-y-3">
      <VortexValidatedInput
        label="Número de Licencia"
        value={form.licenseNumber}
        onChange={(val: string) => setForm({ ...form, licenseNumber: val })}
        ruleType="REQUIRED"
      />
      <div className="grid grid-cols-2 gap-3">
        <div className="space-y-1">
          <label className="text-xs text-[var(--vtx-textSecondary)] font-medium block">Tipo de Licencia</label>
          <VortexSelect
            value={form.licenseType}
            onChange={(val) => setForm({ ...form, licenseType: val })}
            options={[
              { value: 'FEDERAL_B', label: 'Tipo B (Carga General Tracto sencillo)' },
              { value: 'FEDERAL_C', label: 'Tipo C (Tractocamión 2 o 3 ejes)' },
              { value: 'FEDERAL_E_HAZMAT', label: 'Tipo E (Doble Articulado Full / HazMat)' },
            ]}
            size="sm"
          />
        </div>
        <VortexValidatedInput
          label="Vigencia Licencia"
          value={form.expirationDate}
          onChange={(val: string) => setForm({ ...form, expirationDate: val })}
          ruleType="REQUIRED"
        />
      </div>
      <div className="grid grid-cols-2 gap-3">
        <VortexValidatedInput
          label="Folio Certificado Médico"
          value={form.medicalCertificateNumber || ''}
          onChange={(val: string) => setForm({ ...form, medicalCertificateNumber: val })}
        />
        <VortexValidatedInput
          label="Vigencia Examen Médico"
          value={form.medicalCertificateExpirationDate || ''}
          onChange={(val: string) => setForm({ ...form, medicalCertificateExpirationDate: val })}
        />
      </div>

      <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
        <VortexButton variant="ghost" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
          Guardar Licencia
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);

interface BankAccountModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: RegisterEmployeeBankAccountPayload;
  setForm: (form: RegisterEmployeeBankAccountPayload) => void;
  onSubmit: () => void;
  isSubmitting: boolean;
}

export const BankAccountModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  isSubmitting,
}: BankAccountModalProps) => (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title="Registrar Cuenta Bancaria de Nómina"
    maxWidthClass="max-w-xl"
  >
    <div className="space-y-3">
      <VortexValidatedInput
        label="Banco Emisor"
        value={form.bankName}
        onChange={(val: string) => setForm({ ...form, bankName: val })}
        ruleType="REQUIRED"
      />
      <VortexValidatedInput
        label="CLABE Interbancaria (18 dígitos)"
        value={form.clabeNumber}
        onChange={(val: string) => setForm({ ...form, clabeNumber: val })}
        ruleType="REQUIRED"
      />
      <VortexValidatedInput
        label="Número de Cuenta / Tarjeta Débito"
        value={form.accountNumber}
        onChange={(val: string) => setForm({ ...form, accountNumber: val, debitCardNumber: val })}
        ruleType="REQUIRED"
      />

      <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
        <VortexButton variant="ghost" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
          Guardar Cuenta
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);
