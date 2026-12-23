import React from 'react';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
  VortexSpinner,
 useVortexI18n, } from '../../components/vortex';
import {
  SUPPORT_TYPE_OPTIONS,
  CATEGORY_OPTIONS,
  CURRENCY_OPTIONS,
  type CreateEconomicSupportRequest,
  type CreateOrUpdateSupplierAgreementRequest,
} from './savingsAndLoansTypes';

interface SavingsAndLoansSupportAgreementModalsProps {
  actionLoading: boolean;
  // Support modal
  isSupportModalOpen: boolean;
  setIsSupportModalOpen: (open: boolean) => void;
  supportForm: CreateEconomicSupportRequest;
  setSupportForm: React.Dispatch<React.SetStateAction<CreateEconomicSupportRequest>>;
  onSaveSupport: (e: React.FormEvent) => void;
  // Agreement modal
  isAgreementModalOpen: boolean;
  setIsAgreementModalOpen: (open: boolean) => void;
  agreementForm: CreateOrUpdateSupplierAgreementRequest;
  setAgreementForm: React.Dispatch<React.SetStateAction<CreateOrUpdateSupplierAgreementRequest>>;
  onSaveAgreement: (e: React.FormEvent) => void;
}

export const SavingsAndLoansSupportAgreementModals: React.FC<SavingsAndLoansSupportAgreementModalsProps> = ({
  actionLoading,
  isSupportModalOpen,
  setIsSupportModalOpen,
  supportForm,
  setSupportForm,
  onSaveSupport,
  isAgreementModalOpen,
  setIsAgreementModalOpen,
  agreementForm,
  setAgreementForm,
  onSaveAgreement,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {/* Modal Apoyo Económico */}
      <VortexModal
        isOpen={isSupportModalOpen}
        onClose={() => setIsSupportModalOpen(false)}
        title="Otorgamiento de Apoyo Económico / Fondo Sindical"
      >
        <form onSubmit={onSaveSupport} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Código de Apoyo
              </label>
              <VortexInput
                required
                value={supportForm.supportCode}
                onChange={val => setSupportForm(prev => ({ ...prev, supportCode: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Tipo de Apoyo
              </label>
              <VortexSelect
                value={supportForm.supportType}
                options={SUPPORT_TYPE_OPTIONS}
                onChange={val => setSupportForm(prev => ({ ...prev, supportType: String(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Nombre del Trabajador / Operador
              </label>
              <VortexInput
                required
                value={supportForm.workerFullName}
                onChange={val => setSupportForm(prev => ({ ...prev, workerFullName: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('ID Trabajador')}
              </label>
              <VortexInput
                type="number"
                required
                value={supportForm.workerId}
                onChange={val => setSupportForm(prev => ({ ...prev, workerId: Number(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Monto Aprobado ($)
              </label>
              <VortexInput
                type="number"
                required
                value={supportForm.totalAmountApproved}
                onChange={val => setSupportForm(prev => ({ ...prev, totalAmountApproved: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Recuperación Mensual ($)
              </label>
              <VortexInput
                type="number"
                required
                value={supportForm.monthlyRecoveryAmount}
                onChange={val => setSupportForm(prev => ({ ...prev, monthlyRecoveryAmount: Number(val) }))}
              />
            </div>
          </div>

          <div className="pt-1">
            <VortexCheckbox
              label="Apoyo a Fondo Perdido (No Reembolsable)"
              checked={supportForm.isNonRefundable}
              onChange={checked => setSupportForm(prev => ({ ...prev, isNonRefundable: checked }))}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Aprobado Por (Directivo / Líder Sindical)
            </label>
            <VortexInput
              required
              value={supportForm.approvedBy}
              onChange={val => setSupportForm(prev => ({ ...prev, approvedBy: String(val) }))}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Justificación de la Contingencia
            </label>
            <VortexTextarea
              rows={2}
              value={supportForm.justification || ''}
              onChange={val => setSupportForm(prev => ({ ...prev, justification: String(val) }))}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setIsSupportModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" disabled={actionLoading}>
              {actionLoading ? <VortexSpinner size="sm" /> : 'Autorizar Apoyo Económico'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal Convenio Proveedor */}
      <VortexModal
        isOpen={isAgreementModalOpen}
        onClose={() => setIsAgreementModalOpen(false)}
        title={t('Convenio Comercial con Proveedor')}
      >
        <form onSubmit={onSaveAgreement} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Código de Convenio
              </label>
              <VortexInput
                required
                value={agreementForm.agreementCode}
                onChange={val => setAgreementForm(prev => ({ ...prev, agreementCode: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Categoría Operativa
              </label>
              <VortexSelect
                value={agreementForm.category}
                options={CATEGORY_OPTIONS}
                onChange={val => setAgreementForm(prev => ({ ...prev, category: String(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Razón Social del Proveedor')}
              </label>
              <VortexInput
                required
                value={agreementForm.supplierName}
                onChange={val => setAgreementForm(prev => ({ ...prev, supplierName: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('ID Proveedor')}
              </label>
              <VortexInput
                type="number"
                required
                value={agreementForm.supplierId}
                onChange={val => setAgreementForm(prev => ({ ...prev, supplierId: Number(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Fecha Inicio Vigencia
              </label>
              <VortexInput
                type="date"
                required
                value={agreementForm.startDate}
                onChange={val => setAgreementForm(prev => ({ ...prev, startDate: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Fecha Fin Vigencia
              </label>
              <VortexInput
                type="date"
                required
                value={agreementForm.endDate}
                onChange={val => setAgreementForm(prev => ({ ...prev, endDate: String(val) }))}
              />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Moneda')}
              </label>
              <VortexSelect
                value={agreementForm.currency}
                options={CURRENCY_OPTIONS}
                onChange={val => setAgreementForm(prev => ({ ...prev, currency: String(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Descuento (%)
              </label>
              <VortexInput
                type="number"
                value={agreementForm.discountPercent}
                onChange={val => setAgreementForm(prev => ({ ...prev, discountPercent: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Días de Crédito')}
              </label>
              <VortexInput
                type="number"
                value={agreementForm.creditDays}
                onChange={val => setAgreementForm(prev => ({ ...prev, creditDays: Number(val) }))}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Cláusulas y Notas
            </label>
            <VortexTextarea
              rows={2}
              value={agreementForm.notes || ''}
              onChange={val => setAgreementForm(prev => ({ ...prev, notes: String(val) }))}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setIsAgreementModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" disabled={actionLoading}>
              {actionLoading ? <VortexSpinner size="sm" /> : 'Guardar Convenio'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
