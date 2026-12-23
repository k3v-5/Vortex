import React from 'react';
import { Building2, DollarSign, CreditCard, Truck, Calendar, Plus } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexDataTable,
} from '../../components/vortex';
import { EmployeeDetails } from '../../types/modular-engine';
import { getIncidentColumns } from './employeesAndPayrollColumns';

interface EmployeeDossierModalProps {
  isOpen: boolean;
  onClose: () => void;
  employee: EmployeeDetails | null;
  tokens: any;
  onOpenIncidentModal: (id: number, name: string) => void;
}

export const EmployeeDossierModal: React.FC<EmployeeDossierModalProps> = ({
  isOpen,
  onClose,
  employee,
  tokens,
  onOpenIncidentModal,
}) => {
  if (!isOpen || !employee) return null;

  const incidentColumns = getIncidentColumns(tokens);

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Employee Dossier: ${employee.fullName}`}
      subtitle={`Employee #${employee.employeeNumber} · ${employee.jobTitle}`}
      maxWidthClass="max-w-4xl"
      footer={
        <div className="flex justify-end">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            Close Dossier
          </VortexButton>
        </div>
      }
    >
      <div className="p-6 space-y-6 text-xs">
        <div>
          <h4
            className="font-mono font-bold uppercase tracking-wider mb-3 flex items-center gap-2"
            style={{ color: tokens.textSecondary }}
          >
            <Building2 className="w-4 h-4" style={{ color: tokens.accentPrimary }} />{' '}
            Identity & Contact
          </h4>
          <div
            className="grid grid-cols-2 md:grid-cols-4 gap-4 p-4 rounded-[6px] border"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                CURP
              </span>
              <span className="font-mono font-medium">{employee.curp}</span>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Phone
              </span>
              <span>{employee.phone}</span>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Email
              </span>
              <span>{employee.email}</span>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Address
              </span>
              <span>
                {employee.addressStreet}, {employee.addressCity}{' '}
                {employee.addressPostalCode}
              </span>
            </div>
          </div>
        </div>

        {employee.employment && (
          <div>
            <h4
              className="font-mono font-bold uppercase tracking-wider mb-3 flex items-center gap-2"
              style={{ color: tokens.textSecondary }}
            >
              <DollarSign
                className="w-4 h-4"
                style={{ color: tokens.semanticOkText }}
              />{' '}
              Employment & Compensation
            </h4>
            <div
              className="grid grid-cols-2 md:grid-cols-4 gap-4 p-4 rounded-[6px] border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  Position / Dept
                </span>
                <span className="font-medium">{employee.employment.position}</span>
                <span className="block text-[10px]" style={{ color: tokens.textMuted }}>
                  {employee.employment.department}
                </span>
              </div>
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  Daily / Weekly Salary
                </span>
                <span className="font-mono">
                  ${employee.employment.dailySalary} / ${employee.employment.weeklySalary}
                </span>
              </div>
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  Rate Per Kilometer
                </span>
                <span
                  className="font-mono font-bold"
                  style={{ color: tokens.accentPrimary }}
                >
                  ${employee.employment.payPerKilometerRate} / KM
                </span>
              </div>
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  Bank & CLABE
                </span>
                <span>{employee.employment.bankName}</span>
                <span
                  className="font-mono block text-[10px]"
                  style={{ color: tokens.textMuted }}
                >
                  {employee.employment.clabe}
                </span>
              </div>
            </div>
          </div>
        )}

        {employee.socialSecurity && (
          <div>
            <h4
              className="font-mono font-bold uppercase tracking-wider mb-3 flex items-center gap-2"
              style={{ color: tokens.textSecondary }}
            >
              <CreditCard
                className="w-4 h-4"
                style={{ color: tokens.semanticCryoText }}
              />{' '}
              Tax & Social Security
            </h4>
            <div
              className="grid grid-cols-2 md:grid-cols-4 gap-4 p-4 rounded-[6px] border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  NSS (Social Security)
                </span>
                <span className="font-mono">{employee.socialSecurity.nss}</span>
              </div>
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  Reported IMSS Salary / SDI
                </span>
                <span className="font-mono">
                  ${employee.socialSecurity.imssSalary} / ${employee.socialSecurity.sdi}
                </span>
              </div>
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  Infonavit Credit
                </span>
                <span>
                  {employee.socialSecurity.infonavitCreditNumber || 'None active'}
                </span>
              </div>
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  SAT Regime & Postal Code
                </span>
                <span className="font-mono">
                  {employee.socialSecurity.taxRegime} (C.P.{' '}
                  {employee.socialSecurity.fiscalPostalCode})
                </span>
              </div>
            </div>
          </div>
        )}

        {employee.driverProfile && (
          <div>
            <h4
              className="font-mono font-bold uppercase tracking-wider mb-3 flex items-center gap-2"
              style={{ color: tokens.textSecondary }}
            >
              <Truck className="w-4 h-4" style={{ color: tokens.accentPrimary }} />{' '}
              Driver Profile & SICT Federal License
            </h4>
            <div
              className="grid grid-cols-2 md:grid-cols-4 gap-4 p-4 rounded-[6px] border"
              style={{
                backgroundColor: tokens.semanticCryoBg,
                borderColor: tokens.semanticCryoBorder,
              }}
            >
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  License #
                </span>
                <span className="font-mono font-bold">
                  {employee.driverProfile.licenseNumber}
                </span>
                <span
                  className="text-[10px] block"
                  style={{ color: tokens.semanticCryoText }}
                >
                  {employee.driverProfile.licenseType}
                </span>
              </div>
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  License Validity
                </span>
                <span className="font-mono">
                  {employee.driverProfile.licenseExpiryDate
                    ? new Date(
                        employee.driverProfile.licenseExpiryDate
                      ).toLocaleDateString()
                    : 'N/A'}
                </span>
                <span
                  className="block text-[10px] font-bold"
                  style={{ color: tokens.semanticWarnText }}
                >
                  {employee.driverProfile.daysUntilExpiry} days remaining
                </span>
              </div>
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  SICT Medical Certificate
                </span>
                <span className="font-mono">
                  {employee.driverProfile.medicalCertificateExpiry
                    ? new Date(
                        employee.driverProfile.medicalCertificateExpiry
                      ).toLocaleDateString()
                    : 'N/A'}
                </span>
              </div>
              <div>
                <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                  Full (Double) Certified
                </span>
                <span
                  className="inline-block px-2 py-0.5 rounded text-[10px] font-bold mt-1"
                  style={{
                    backgroundColor: employee.driverProfile.doubleArticulatedCertified
                      ? tokens.semanticOkBg
                      : tokens.bgSurface,
                    color: employee.driverProfile.doubleArticulatedCertified
                      ? tokens.semanticOkText
                      : tokens.textMuted,
                    border: `1px solid ${
                      employee.driverProfile.doubleArticulatedCertified
                        ? tokens.semanticOkBorder
                        : tokens.borderDefault
                    }`,
                  }}
                >
                  {employee.driverProfile.doubleArticulatedCertified
                    ? 'FULL AUTHORIZED'
                    : 'NOT CERTIFIED'}
                </span>
              </div>
            </div>
          </div>
        )}

        <div>
          <div className="flex items-center justify-between mb-3">
            <h4
              className="font-mono font-bold uppercase tracking-wider flex items-center gap-2"
              style={{ color: tokens.textSecondary }}
            >
              <Calendar className="w-4 h-4" style={{ color: tokens.semanticWarnText }} />{' '}
              Operational Incidents ({employee.incidents.length})
            </h4>
            <VortexButton
              variant="ghost"
              size="sm"
              icon={Plus}
              onClick={() => onOpenIncidentModal(employee.id, employee.fullName)}
            >
              Log Incident
            </VortexButton>
          </div>

          {employee.incidents.length === 0 ? (
            <p
              className="text-xs italic p-4 rounded-[6px] border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.textMuted,
              }}
            >
              No operational incidents or absences on record.
            </p>
          ) : (
            <div
              className="rounded-[6px] border overflow-hidden"
              style={{ borderColor: tokens.borderDefault }}
            >
              <VortexDataTable
                columns={incidentColumns}
                data={employee.incidents}
                rowKey="id"
              />
            </div>
          )}
        </div>
      </div>
    </VortexModal>
  );
};
