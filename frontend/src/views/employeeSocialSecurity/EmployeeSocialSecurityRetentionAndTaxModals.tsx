import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  CreateInfonavitLoanRetentionRequest,
  CreateFonacotRetentionCreditRequest,
  GenerateSocialSecurityTaxReportRequest,
} from './employeeSocialSecurityTypes';

interface RetentionAndTaxModalsProps {
  showInfonavitModal: boolean;
  setShowInfonavitModal: (show: boolean) => void;
  infonavitForm: CreateInfonavitLoanRetentionRequest;
  setInfonavitForm: React.Dispatch<React.SetStateAction<CreateInfonavitLoanRetentionRequest>>;
  handleRegisterInfonavit: (e: React.FormEvent) => Promise<void>;

  showFonacotModal: boolean;
  setShowFonacotModal: (show: boolean) => void;
  fonacotForm: CreateFonacotRetentionCreditRequest;
  setFonacotForm: React.Dispatch<React.SetStateAction<CreateFonacotRetentionCreditRequest>>;
  handleRegisterFonacot: (e: React.FormEvent) => Promise<void>;

  showTaxReportModal: boolean;
  setShowTaxReportModal: (show: boolean) => void;
  taxReportForm: GenerateSocialSecurityTaxReportRequest;
  setTaxReportForm: React.Dispatch<React.SetStateAction<GenerateSocialSecurityTaxReportRequest>>;
  handleGenerateTaxReport: (e: React.FormEvent) => Promise<void>;

  loading: boolean;
}

export const EmployeeSocialSecurityRetentionAndTaxModals: React.FC<RetentionAndTaxModalsProps> = ({
  showInfonavitModal,
  setShowInfonavitModal,
  infonavitForm,
  setInfonavitForm,
  handleRegisterInfonavit,
  showFonacotModal,
  setShowFonacotModal,
  fonacotForm,
  setFonacotForm,
  handleRegisterFonacot,
  showTaxReportModal,
  setShowTaxReportModal,
  taxReportForm,
  setTaxReportForm,
  handleGenerateTaxReport,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showInfonavitModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowInfonavitModal(false)}
          title={<>Registrar Retención de Crédito INFONAVIT</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRegisterInfonavit} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="No. Crédito (10 Dígitos)"
                required
                maxLength={10}
                value={infonavitForm.loanCreditNumber}
                onChange={(val) => setInfonavitForm({ ...infonavitForm, loanCreditNumber: val })}
              />
              <VortexInput
                label="Folio Aviso Retención"
                required
                value={infonavitForm.noticeRetentionFolio}
                onChange={(val) => setInfonavitForm({ ...infonavitForm, noticeRetentionFolio: val })}
              />
            </div>

            <VortexSelect
              label="Modalidad de Descuento"
              value={infonavitForm.discountType}
              onChange={(val) => setInfonavitForm({ ...infonavitForm, discountType: parseInt(val) || 1 })}
              options={[
                { value: 1, label: 'Porcentaje de Salario' },
                { value: 2, label: 'Cuota Fija en Pesos' },
                { value: 3, label: 'Factor de Descuento VSM / UMA' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Factor / Monto Descuento"
                type="number"
                step="0.0001"
                required
                value={infonavitForm.discountValue}
                onChange={(val) => setInfonavitForm({ ...infonavitForm, discountValue: parseFloat(val) || 0 })}
              />
              <VortexInput
                label="Seguro de Daños ($)"
                type="number"
                step="0.01"
                value={infonavitForm.monthlyHousingInsuranceDeduction}
                onChange={(val) =>
                  setInfonavitForm({ ...infonavitForm, monthlyHousingInsuranceDeduction: parseFloat(val) || 0 })
                }
              />
            </div>

            <div className="flex justify-end gap-3 border-t pt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowInfonavitModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Registrar INFONAVIT
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showFonacotModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowFonacotModal(false)}
          title={<>Registrar Crédito FONACOT</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRegisterFonacot} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="No. Crédito FONACOT"
                required
                value={fonacotForm.creditNumber}
                onChange={(val) => setFonacotForm({ ...fonacotForm, creditNumber: val })}
              />
              <VortexInput
                label="RFC Colaborador"
                required
                value={fonacotForm.rfc}
                onChange={(val) => setFonacotForm({ ...fonacotForm, rfc: val.toUpperCase() })}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Plazo (Meses)"
                type="number"
                min="1"
                required
                value={fonacotForm.totalInstallmentsCount}
                onChange={(val) =>
                  setFonacotForm({ ...fonacotForm, totalInstallmentsCount: parseInt(val) || 12 })
                }
              />
              <VortexInput
                label="Cuota Actual"
                type="number"
                min="1"
                required
                value={fonacotForm.currentInstallmentNumber}
                onChange={(val) =>
                  setFonacotForm({ ...fonacotForm, currentInstallmentNumber: parseInt(val) || 1 })
                }
              />
              <VortexInput
                label="Retención Mensual"
                type="number"
                step="0.01"
                required
                value={fonacotForm.monthlyRetentionAmount}
                onChange={(val) =>
                  setFonacotForm({ ...fonacotForm, monthlyRetentionAmount: parseFloat(val) || 0 })
                }
              />
            </div>

            <VortexInput
              label="Monto Total del Crédito ($)"
              type="number"
              step="0.01"
              required
              value={fonacotForm.totalCreditAmount}
              onChange={(val) =>
                setFonacotForm({ ...fonacotForm, totalCreditAmount: parseFloat(val) || 0 })
              }
            />

            <div className="flex justify-end gap-3 border-t pt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowFonacotModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Registrar FONACOT
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTaxReportModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowTaxReportModal(false)}
          title={<>Generar Cédula Mensual EMA / EBA & SIPARE</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleGenerateTaxReport} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Ejercicio Fiscal')}
                type="number"
                required
                value={taxReportForm.fiscalYear}
                onChange={(val) =>
                  setTaxReportForm({ ...taxReportForm, fiscalYear: parseInt(val) || 2026 })
                }
              />
              <VortexInput
                label="Mes Fiscal (1-12)"
                type="number"
                min="1"
                max="12"
                required
                value={taxReportForm.fiscalMonth}
                onChange={(val) =>
                  setTaxReportForm({ ...taxReportForm, fiscalMonth: parseInt(val) || 1 })
                }
              />
            </div>

            <VortexInput
              label="Registro Patronal"
              required
              value={taxReportForm.employerRegistrationNumber}
              onChange={(val) =>
                setTaxReportForm({ ...taxReportForm, employerRegistrationNumber: val })
              }
            />

            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded-lg text-xs space-y-1 border border-[var(--vtx-semanticCryoBorder)]">
              <div className="font-bold">Cálculo Automatizado Multi-Tenant:</div>
              <div>&bull; Se calcularán cuotas patronales/obreras de IMSS según factor SBC vigente.</div>
              <div>&bull; Se incorporarán amortizaciones INFONAVIT y FONACOT del periodo.</div>
              <div>&bull; Se emitirá folio oficial y línea de captura SIPARE para pago bancario.</div>
            </div>

            <div className="flex justify-end gap-3 border-t pt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowTaxReportModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Generar Liquidación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
