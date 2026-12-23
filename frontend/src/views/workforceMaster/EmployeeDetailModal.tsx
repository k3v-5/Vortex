import {
  Building2,
  Briefcase,
  ShieldCheck,
  IdCard,
  CreditCard,
  Calendar,
  Plus,
} from 'lucide-react';
import type { EmployeeMasterDto, EmployeeKardexMovementDto } from './types';
import {
  VortexButton,
  VortexModal,
  VortexStatusBadge,
} from '../../components/vortex';

interface EmployeeDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedEmployee: EmployeeMasterDto | null;
  kardexMovements: EmployeeKardexMovementDto[];
  onOpenLicenseModal: () => void;
  onOpenBankModal: () => void;
}

export const EmployeeDetailModal = ({
  isOpen,
  onClose,
  selectedEmployee,
  kardexMovements,
  onOpenLicenseModal,
  onOpenBankModal,
}: EmployeeDetailModalProps) => {
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Expediente 360° · ${selectedEmployee?.fullName || ''} (${selectedEmployee?.employeeNumber || ''})`}
      maxWidthClass="max-w-4xl"
    >
      {selectedEmployee && (
        <div className="space-y-4 max-h-[75vh] overflow-y-auto pr-1">
          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)] flex items-center justify-between">
            <div>
              <span className="font-mono text-[var(--vtx-semanticCryoText)] font-bold text-sm">{selectedEmployee.employeeNumber}</span>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">{selectedEmployee.fullName}</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">{selectedEmployee.positionTitle} · {selectedEmployee.departmentName}</p>
            </div>
            <VortexStatusBadge status={selectedEmployee.employmentStatus} />
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)]">
            <h4 className="text-xs font-semibold uppercase text-[var(--vtx-textSecondary)] mb-2 flex items-center gap-1.5">
              <Building2 className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" /> Domicilio y Contacto de Emergencia
            </h4>
            <div className="grid grid-cols-2 md:grid-cols-3 gap-2 text-xs">
              <div><span className="text-[var(--vtx-textMuted)]">Dirección:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.address?.street} #{selectedEmployee.address?.externalNumber}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Colonia:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.address?.neighborhood}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Municipio:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.address?.municipality}, {selectedEmployee.address?.state}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">CP:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.address?.postalCode}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Móvil:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.address?.mobilePhone}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Emergencia:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.address?.emergencyContactName} ({selectedEmployee.address?.emergencyContactPhone})</span></div>
            </div>
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)]">
            <h4 className="text-xs font-semibold uppercase text-[var(--vtx-textSecondary)] mb-2 flex items-center gap-1.5">
              <Briefcase className="w-4 h-4 text-[var(--vtx-semanticOkText)]" /> Contrato y Salarios LFT
            </h4>
            <div className="grid grid-cols-2 md:grid-cols-4 gap-2 text-xs">
              <div><span className="text-[var(--vtx-textMuted)]">Contrato:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.employmentRecord?.contractType}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Salario Diario:</span> <span className="text-[var(--vtx-semanticOkText)] font-mono font-semibold">${selectedEmployee.employmentRecord?.dailyWage?.toFixed(2)}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">SDI Integrado:</span> <span className="text-[var(--vtx-semanticOkText)] font-mono font-semibold">${selectedEmployee.employmentRecord?.integratedDailyWage?.toFixed(2)}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Frecuencia:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.employmentRecord?.paymentFrequency}</span></div>
            </div>
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)]">
            <h4 className="text-xs font-semibold uppercase text-[var(--vtx-textSecondary)] mb-2 flex items-center gap-1.5">
              <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticCritText)]" /> Seguridad Social IMSS / SAT Nómina 1.2
            </h4>
            <div className="grid grid-cols-2 md:grid-cols-3 gap-2 text-xs">
              <div><span className="text-[var(--vtx-textMuted)]">NSS:</span> <span className="text-[var(--vtx-textPrimary)] font-mono">{selectedEmployee.socialSecurity?.socialSecurityNumber}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">SBC:</span> <span className="text-[var(--vtx-textPrimary)] font-mono">${selectedEmployee.socialSecurity?.baseContributionSalarySbc?.toFixed(2)}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Reg. Patronal:</span> <span className="text-[var(--vtx-textPrimary)] font-mono">{selectedEmployee.socialSecurity?.employerRegistrationNumber}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Clínica UMF:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.socialSecurity?.imssClinicNumber}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Crédito Infonavit:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.socialSecurity?.hasInfonavitCredit ? 'SÍ (Retención activa)' : 'NO'}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Régimen SAT:</span> <span className="text-[var(--vtx-textPrimary)]">{selectedEmployee.socialSecurity?.satTaxRegimeCode} (Sueldos)</span></div>
            </div>
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div className="flex items-center justify-between mb-2">
              <h4 className="text-xs font-semibold uppercase text-[var(--vtx-textSecondary)] flex items-center gap-1.5">
                <IdCard className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" /> Licencias Federales SICT & Examen Médico
              </h4>
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={onOpenLicenseModal}
              >
                <Plus className="w-3.5 h-3.5 mr-1" /> Agregar Licencia
              </VortexButton>
            </div>

            {selectedEmployee.driverLicenses && selectedEmployee.driverLicenses.length > 0 ? (
              <div className="space-y-2">
                {selectedEmployee.driverLicenses.map((lic) => (
                  <div key={lic.id} className="bg-[var(--vtx-bgSurface)] p-2.5 rounded-lg border border-[var(--vtx-borderStrong)] text-xs flex items-center justify-between">
                    <div>
                      <span className="font-mono text-[var(--vtx-semanticCryoText)] font-semibold">{lic.licenseNumber}</span> ({lic.licenseType})
                      <div className="text-[var(--vtx-textMuted)]">
                        Vigencia: {lic.expirationDate?.split('T')[0]} · Médico: {lic.medicalCertificateExpirationDate?.split('T')[0] || 'N/A'}
                      </div>
                    </div>
                    <div className="flex items-center gap-2">
                      {lic.endorsementHazMat && <VortexStatusBadge status="WARN" labelOverride="HAZMAT" />}
                      <VortexStatusBadge status={lic.isExpired ? 'CRIT' : 'OK'} labelOverride={lic.isExpired ? 'VENCIDA' : 'VIGENTE'} />
                    </div>
                  </div>
                ))}
              </div>
            ) : (
              <div className="text-xs text-[var(--vtx-textMuted)]">Sin licencias registradas para este colaborador.</div>
            )}
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div className="flex items-center justify-between mb-2">
              <h4 className="text-xs font-semibold uppercase text-[var(--vtx-textSecondary)] flex items-center gap-1.5">
                <CreditCard className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" /> Cuentas Bancarias de Dispersión
              </h4>
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={onOpenBankModal}
              >
                <Plus className="w-3.5 h-3.5 mr-1" /> Agregar Cuenta
              </VortexButton>
            </div>

            {selectedEmployee.bankAccounts && selectedEmployee.bankAccounts.length > 0 ? (
              <div className="space-y-2">
                {selectedEmployee.bankAccounts.map((b) => (
                  <div key={b.id} className="bg-[var(--vtx-bgSurface)] p-2.5 rounded-lg border border-[var(--vtx-borderStrong)] text-xs flex items-center justify-between">
                    <div>
                      <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.bankName}</span> · CLABE: <span className="font-mono text-[var(--vtx-semanticCryoText)]">{b.clabeNumber}</span>
                      <div className="text-[var(--vtx-textMuted)]">Cuenta: {b.accountNumber} {b.debitCardNumber ? `· Tarjeta: ${b.debitCardNumber}` : ''}</div>
                    </div>
                    {b.isPrimaryPayrollAccount && <VortexStatusBadge status="OK" labelOverride="NÓMINA PRINCIPAL" />}
                  </div>
                ))}
              </div>
            ) : (
              <div className="text-xs text-[var(--vtx-textMuted)]">Sin cuentas bancarias registradas.</div>
            )}
          </div>

          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)]">
            <h4 className="text-xs font-semibold uppercase text-[var(--vtx-textSecondary)] mb-2 flex items-center gap-1.5">
              <Calendar className="w-4 h-4 text-[var(--vtx-semanticCritText)]" /> Kardex Laboral e Historial de Movimientos
            </h4>
            <div className="space-y-1.5 text-xs">
              {kardexMovements.length === 0 ? (
                <div className="text-[var(--vtx-textMuted)]">No se encontraron movimientos de Kardex.</div>
              ) : (
                kardexMovements.map((km) => (
                  <div key={km.id} className="bg-[var(--vtx-bgSurface)] p-2 rounded border border-[var(--vtx-borderDefault)] flex items-center justify-between">
                    <div>
                      <span className="font-medium text-[var(--vtx-textPrimary)]">{km.movementType}</span> ({km.movementDate.split('T')[0]})
                      <div className="text-[var(--vtx-textMuted)]">{km.reason} · Por: {km.authorizedBy}</div>
                    </div>
                    <div className="text-right font-mono text-[var(--vtx-textSecondary)]">
                      {km.previousValue} → <span className="text-[var(--vtx-semanticCryoText)] font-bold">{km.newValue}</span>
                    </div>
                  </div>
                ))
              )}
            </div>
          </div>
        </div>
      )}
    </VortexModal>
  );
};
