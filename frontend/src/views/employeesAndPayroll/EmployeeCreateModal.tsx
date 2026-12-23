import React, { useState } from 'react';
import { Users, DollarSign, Truck } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { EmployeeCreateFormData } from './employeesAndPayrollTypes';

interface EmployeeCreateModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (formData: EmployeeCreateFormData) => Promise<void>;
  tokens: any;
}

export const EmployeeCreateModal: React.FC<EmployeeCreateModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  tokens,
}) => {
  const { t } = useVortexI18n();
  const [formData, setFormData] = useState<EmployeeCreateFormData>({
    employeeNumber: '',
    firstName: '',
    lastName: '',
    secondLastName: '',
    rfc: '',
    curp: '',
    jobTitle: '',
    email: '',
    phone: '',
    department: '',
    dailySalary: 0,
    weeklySalary: 0,
    payPerKm: 0,
    nss: '',
    imssSalary: 0,
    fiscalPostalCode: '',
    isDriver: false,
    licenseNumber: '',
    licenseType: 'FEDERAL B',
    licenseExpiry: '',
    medicalExpiry: '',
    doubleArticulated: false,
    experienceYears: 0,
  });

  if (!isOpen) return null;

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit(formData);
  };

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Nuevo Colaborador"
      subtitle={t('Alta empresarial de personal y perfil de certificación SICT')}
      maxWidthClass="max-w-3xl"
    >
      <form onSubmit={handleSubmit} className="p-6 space-y-6 text-xs">
        <div className="space-y-3">
          <h4
            className="font-mono font-bold uppercase tracking-wider flex items-center gap-2"
            style={{ color: tokens.textSecondary }}
          >
            <Users className="w-4 h-4" style={{ color: tokens.accentPrimary }} /> 1.
            Identidad y Contacto
          </h4>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
            <VortexInput
              label="No. Empleado:"
              value={formData.employeeNumber}
              onChange={(val) => setFormData({ ...formData, employeeNumber: val })}
              required
            />
            <VortexInput
              label="Nombre(s):"
              value={formData.firstName}
              onChange={(val) => setFormData({ ...formData, firstName: val })}
              placeholder="Ej. Juan"
              required
            />
            <VortexInput
              label="Apellido Paterno:"
              value={formData.lastName}
              onChange={(val) => setFormData({ ...formData, lastName: val })}
              placeholder="Ej. Pérez"
              required
            />
            <VortexInput
              label="Apellido Materno:"
              value={formData.secondLastName}
              onChange={(val) => setFormData({ ...formData, secondLastName: val })}
            />
            <VortexInput
              label={t('RFC:')}
              value={formData.rfc}
              onChange={(val) => setFormData({ ...formData, rfc: val.toUpperCase() })}
              required
            />
            <VortexInput
              label="CURP (18 caracteres):"
              value={formData.curp}
              onChange={(val) => setFormData({ ...formData, curp: val.toUpperCase() })}
              required
            />
            <VortexInput
              label="Teléfono:"
              value={formData.phone}
              onChange={(val) => setFormData({ ...formData, phone: val })}
              required
            />
            <VortexInput
              type="email"
              label="Correo Electrónico:"
              value={formData.email}
              onChange={(val) => setFormData({ ...formData, email: val })}
              placeholder="operador@vortex.internal"
            />
          </div>
        </div>

        <div className="space-y-3">
          <h4
            className="font-mono font-bold uppercase tracking-wider flex items-center gap-2"
            style={{ color: tokens.textSecondary }}
          >
            <DollarSign className="w-4 h-4" style={{ color: tokens.semanticOkText }} /> 2.
            Puesto y Compensación
          </h4>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
            <VortexInput
              label="Puesto / Cargo:"
              value={formData.jobTitle}
              onChange={(val) => setFormData({ ...formData, jobTitle: val })}
              required
            />
            <VortexInput
              label="Departamento:"
              value={formData.department}
              onChange={(val) => setFormData({ ...formData, department: val })}
            />
            <VortexInput
              type="number"
              label="Tarifa por KM ($):"
              value={formData.payPerKm}
              onChange={(val) => setFormData({ ...formData, payPerKm: Number(val) })}
            />
            <VortexInput
              type="number"
              label="Salario Diario ($):"
              value={formData.dailySalary}
              onChange={(val) => setFormData({ ...formData, dailySalary: Number(val) })}
            />
            <VortexInput
              type="number"
              label="Salario Semanal ($):"
              value={formData.weeklySalary}
              onChange={(val) => setFormData({ ...formData, weeklySalary: Number(val) })}
            />
            <VortexInput
              label="Número de Seguro Social (NSS):"
              value={formData.nss}
              onChange={(val) => setFormData({ ...formData, nss: val })}
            />
            <VortexInput
              type="number"
              label="Salario IMSS Reportado ($):"
              value={formData.imssSalary}
              onChange={(val) => setFormData({ ...formData, imssSalary: Number(val) })}
            />
            <VortexInput
              label="Código Postal Fiscal:"
              value={formData.fiscalPostalCode}
              onChange={(val) => setFormData({ ...formData, fiscalPostalCode: val })}
            />
          </div>
        </div>

        <div
          className="p-4 rounded-[6px] border space-y-3"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="flex items-center justify-between">
            <h4
              className="font-mono font-bold uppercase tracking-wider flex items-center gap-2"
              style={{ color: tokens.textSecondary }}
            >
              <Truck className="w-4 h-4" style={{ color: tokens.accentPrimary }} /> 3.
              Perfil de Operador y Licencia Federal SICT
            </h4>
            <VortexCheckbox
              label="Es Operador de Flete / Conductor"
              checked={formData.isDriver}
              onChange={(chk) => setFormData({ ...formData, isDriver: chk })}
            />
          </div>

          {formData.isDriver && (
            <div
              className="grid grid-cols-1 sm:grid-cols-3 gap-3 pt-2 border-t"
              style={{ borderColor: tokens.borderDefault }}
            >
              <VortexInput
                label="No. Licencia Federal SICT:"
                value={formData.licenseNumber}
                onChange={(val) =>
                  setFormData({ ...formData, licenseNumber: val.toUpperCase() })
                }
                required={formData.isDriver}
              />
              <VortexSelect
                label="Categoría de Licencia:"
                value={formData.licenseType}
                onChange={(val) => setFormData({ ...formData, licenseType: val })}
                options={[
                  { value: 'FEDERAL B', label: 'Categoría Federal B (Carga General)' },
                  { value: 'FEDERAL E', label: 'Categoría Federal E (Doblemente Articulado)' },
                  { value: 'FEDERAL C', label: 'Categoría Federal C (2 o 3 Ejes)' },
                ]}
              />
              <VortexInput
                type="date"
                label="Vencimiento de Licencia:"
                value={formData.licenseExpiry}
                onChange={(val) => setFormData({ ...formData, licenseExpiry: val })}
                required={formData.isDriver}
              />
              <VortexInput
                type="date"
                label="Vencimiento Examen Médico:"
                value={formData.medicalExpiry}
                onChange={(val) => setFormData({ ...formData, medicalExpiry: val })}
              />
              <VortexInput
                type="number"
                label="Años de Experiencia:"
                value={formData.experienceYears}
                onChange={(val) =>
                  setFormData({ ...formData, experienceYears: Number(val) })
                }
              />
              <div className="flex items-center pt-5">
                <VortexCheckbox
                  label="Certificado Doblemente Articulado (Full)"
                  checked={formData.doubleArticulated}
                  onChange={(chk) =>
                    setFormData({ ...formData, doubleArticulated: chk })
                  }
                />
              </div>
            </div>
          )}
        </div>

        <div
          className="flex items-center justify-end gap-3 pt-4 border-t"
          style={{ borderColor: tokens.borderDefault }}
        >
          <VortexButton variant="secondary" size="md" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="md">
            Guardar Colaborador
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
