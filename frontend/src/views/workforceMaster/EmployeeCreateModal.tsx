import type { CreateEmployeeMasterPayload } from './types';
import {
  VortexButton,
  VortexModal,
  VortexValidatedInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';

interface EmployeeCreateModalProps {
  isOpen: boolean;
  onClose: () => void;
  newEmployeeForm: CreateEmployeeMasterPayload;
  setNewEmployeeForm: (form: CreateEmployeeMasterPayload) => void;
  handleCreateEmployee: () => void;
  isSubmitting: boolean;
}

export const EmployeeCreateModal = ({
  isOpen,
  onClose,
  newEmployeeForm,
  setNewEmployeeForm,
  handleCreateEmployee,
  isSubmitting,
}: EmployeeCreateModalProps) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Expediente Maestro · Alta Canónica de Trabajador')}
      maxWidthClass="max-w-4xl"
    >
      <div className="space-y-4">
        <p className="text-xs text-[var(--vtx-textMuted)]">
          Crea la entidad raíz y sus tablas satélites: Domicilio, Expediente Laboral y Afiliación IMSS.
        </p>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
          <VortexValidatedInput
            label="Número de Nómina"
            value={newEmployeeForm.employeeNumber}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, employeeNumber: val })}
            placeholder="Ej. NOM-8840"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Nombre(s)"
            value={newEmployeeForm.firstName}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, firstName: val })}
            placeholder="Primer nombre"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Apellidos"
            value={newEmployeeForm.lastName}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, lastName: val })}
            placeholder={t('Apellido paterno')}
            ruleType="REQUIRED"
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
          <VortexValidatedInput
            label={t('RFC')}
            value={newEmployeeForm.rfc}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, rfc: val.toUpperCase() })}
            placeholder="XAXX010101000"
            ruleType="RFC"
          />
          <VortexValidatedInput
            label="CURP"
            value={newEmployeeForm.curp}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, curp: val.toUpperCase() })}
            placeholder={t('18 caracteres')}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="NSS IMSS"
            value={newEmployeeForm.socialSecurityNumber || ''}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, socialSecurityNumber: val })}
            placeholder={t('11 dígitos')}
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
          <div className="space-y-1">
            <label className="text-xs text-[var(--vtx-textSecondary)] font-medium block">Puesto Operativo</label>
            <VortexSelect
              value={newEmployeeForm.workerType}
              onChange={(val) => setNewEmployeeForm({ ...newEmployeeForm, workerType: val })}
              options={[
                { value: 'OPERATOR_LONG_HAUL', label: 'Operador Carretero Foráneo' },
                { value: 'OPERATOR_LOCAL', label: 'Operador Local / B1 Transfer' },
                { value: 'MECHANIC', label: 'Taller / Mecánico Diésel' },
                { value: 'ADMINISTRATIVE', label: 'Administrativo / Tráfico' },
                { value: 'PATIO_YARD', label: 'Maniobrista Patio' },
              ]}
              size="sm"
            />
          </div>

          <VortexValidatedInput
            label={t('Salario Diario ($)')}
            value={newEmployeeForm.dailyWage.toString()}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, dailyWage: Number(val) || 0 })}
            ruleType="DECIMAL"
          />

          <VortexValidatedInput
            label="Salario Base Cotización SBC ($)"
            value={(newEmployeeForm.baseContributionSalarySbc || 0).toString()}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, baseContributionSalarySbc: Number(val) || 0 })}
            ruleType="DECIMAL"
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
          <VortexValidatedInput
            label="Calle y Número"
            value={newEmployeeForm.street || ''}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, street: val })}
            placeholder="Av. Central No. 102"
          />
          <VortexValidatedInput
            label={t('Código Postal')}
            value={newEmployeeForm.postalCode || ''}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, postalCode: val })}
            placeholder="64000"
          />
          <VortexValidatedInput
            label="Municipio / Estado"
            value={newEmployeeForm.municipality || ''}
            onChange={(val: string) => setNewEmployeeForm({ ...newEmployeeForm, municipality: val })}
            placeholder="Monterrey, NL"
          />
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={handleCreateEmployee} loading={isSubmitting}>
            Guardar y Dar de Alta
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
