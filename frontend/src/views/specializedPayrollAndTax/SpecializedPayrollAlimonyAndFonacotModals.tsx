import React from 'react';
import { Scale, CreditCard, FileSpreadsheet } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n
} from '../../components/vortex';
import { useSpecializedPayrollForms } from './useSpecializedPayrollForms';

interface SpecializedPayrollAlimonyAndFonacotModalsProps {
  forms: ReturnType<typeof useSpecializedPayrollForms>;
  onRegisterAlimony: (e: React.FormEvent) => Promise<void>;
  onRegisterFonacotCredit: (e: React.FormEvent) => Promise<void>;
  onImportFonacotLayout: (e: React.FormEvent) => Promise<void>;
}

export const SpecializedPayrollAlimonyAndFonacotModals: React.FC<SpecializedPayrollAlimonyAndFonacotModalsProps> = ({
  forms,
  onRegisterAlimony,
  onRegisterFonacotCredit,
  onImportFonacotLayout
}) => {
  const { t } = useVortexI18n();
  const {
    showAlimonyModal,
    setShowAlimonyModal,
    showFonacotCreditModal,
    setShowFonacotCreditModal,
    showFonacotImportModal,
    setShowFonacotImportModal,
    alimonyForm,
    setAlimonyForm,
    fonacotCreditForm,
    setFonacotCreditForm,
    fonacotImportForm,
    setFonacotImportForm
  } = forms;

  return (
    <>
      {showAlimonyModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAlimonyModal(false)}
          title={
            <>
              <Scale className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
              <span>Registrar Mandato Judicial de Pensión Alimenticia</span>
            </>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onRegisterAlimony} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="ID Trabajador Deudor"
                type="number"
                value={String(alimonyForm.employeeId)}
                onChange={(val) => setAlimonyForm({ ...alimonyForm, employeeId: parseInt(val) || 0 })}
                required
              />
              <VortexInput
                label="No. Oficio Judicial"
                value={alimonyForm.courtOrderNumber}
                onChange={(val) => setAlimonyForm({ ...alimonyForm, courtOrderNumber: val })}
                required
              />
            </div>

            <VortexInput
              label="Juzgado de lo Familiar Emisor"
              value={alimonyForm.familyCourtName}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, familyCourtName: val })}
              required
            />

            <VortexInput
              label="Nombre Completo Beneficiaria"
              value={alimonyForm.beneficiaryName}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, beneficiaryName: val })}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tipo de Descuento"
                value={alimonyForm.discountType}
                onChange={(val) => setAlimonyForm({ ...alimonyForm, discountType: String(val) })}
                options={[
                  { value: 'PORCENTAJE', label: 'Porcentaje (%)' },
                  { value: 'MONTO_FIJO', label: 'Monto Fijo ($)' },
                ]}
              />
              <VortexInput
                label={alimonyForm.discountType === 'PORCENTAJE' ? 'Porcentaje (%)' : 'Monto Fijo ($)'}
                type="number"
                step="0.01"
                value={String(alimonyForm.discountType === 'PORCENTAJE' ? alimonyForm.discountPercentage : alimonyForm.fixedDiscountAmount)}
                onChange={(val) => {
                  const parsed = parseFloat(val) || 0;
                  if (alimonyForm.discountType === 'PORCENTAJE') {
                    setAlimonyForm({ ...alimonyForm, discountPercentage: parsed });
                  } else {
                    setAlimonyForm({ ...alimonyForm, fixedDiscountAmount: parsed });
                  }
                }}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Banco Beneficiaria"
                value={alimonyForm.beneficiaryBankName}
                onChange={(val) => setAlimonyForm({ ...alimonyForm, beneficiaryBankName: val })}
                required
              />
              <VortexInput
                label={t('CLABE Interbancaria (18 dígitos)')}
                value={alimonyForm.beneficiaryClabe}
                onChange={(val) => setAlimonyForm({ ...alimonyForm, beneficiaryClabe: val })}
                required
              />
            </div>

            <VortexInput
              label="Token Criptográfico de Autorización (opcional según política)"
              type="password"
              placeholder="Token de Autorización"
              value={alimonyForm.approvalToken ?? ''}
              onChange={(val) => setAlimonyForm({ ...alimonyForm, approvalToken: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAlimonyModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                icon={Scale}
              >
                Registrar Orden
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showFonacotCreditModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowFonacotCreditModal(false)}
          title={
            <>
              <CreditCard className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Registrar Crédito FONACOT</span>
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onRegisterFonacotCredit} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('ID Trabajador')}
                type="number"
                value={String(fonacotCreditForm.employeeId)}
                onChange={(val) => setFonacotCreditForm({ ...fonacotCreditForm, employeeId: parseInt(val) || 0 })}
                required
              />
              <VortexInput
                label="No. Crédito FONACOT"
                value={fonacotCreditForm.creditNumber}
                onChange={(val) => setFonacotCreditForm({ ...fonacotCreditForm, creditNumber: val })}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Monto Total Crédito ($)"
                type="number"
                step="0.01"
                value={String(fonacotCreditForm.totalCreditAmount)}
                onChange={(val) => setFonacotCreditForm({ ...fonacotCreditForm, totalCreditAmount: parseFloat(val) || 0 })}
                required
              />
              <VortexInput
                label="Retención Mensual ($)"
                type="number"
                step="0.01"
                value={String(fonacotCreditForm.monthlyRetentionAmount)}
                onChange={(val) => setFonacotCreditForm({ ...fonacotCreditForm, monthlyRetentionAmount: parseFloat(val) || 0 })}
                required
              />
            </div>

            <VortexInput
              label="Plazo en Meses"
              type="number"
              value={String(fonacotCreditForm.totalTermsMonths)}
              onChange={(val) => setFonacotCreditForm({ ...fonacotCreditForm, totalTermsMonths: parseInt(val) || 0 })}
              required
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowFonacotCreditModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Crédito
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showFonacotImportModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowFonacotImportModal(false)}
          title={
            <>
              <FileSpreadsheet className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Importar Cédula Mensual FONACOT</span>
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onImportFonacotLayout} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Año')}
                type="number"
                value={String(fonacotImportForm.year)}
                onChange={(val) => setFonacotImportForm({ ...fonacotImportForm, year: parseInt(val) || 0 })}
                required
              />
              <VortexInput
                label="Mes"
                type="number"
                value={String(fonacotImportForm.month)}
                onChange={(val) => setFonacotImportForm({ ...fonacotImportForm, month: parseInt(val) || 0 })}
                required
              />
            </div>

            <VortexInput
              label="Nombre de Archivo"
              value={fonacotImportForm.fileName}
              onChange={(val) => setFonacotImportForm({ ...fonacotImportForm, fileName: val })}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Total Facturado FONACOT ($)"
                type="number"
                step="0.01"
                value={String(fonacotImportForm.totalBilledByFonacot)}
                onChange={(val) => setFonacotImportForm({ ...fonacotImportForm, totalBilledByFonacot: parseFloat(val) || 0 })}
                required
              />
              <VortexInput
                label="Total Créditos"
                type="number"
                value={String(fonacotImportForm.totalCreditsCount)}
                onChange={(val) => setFonacotImportForm({ ...fonacotImportForm, totalCreditsCount: parseInt(val) || 0 })}
                required
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowFonacotImportModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                icon={FileSpreadsheet}
              >
                Procesar Confronta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
