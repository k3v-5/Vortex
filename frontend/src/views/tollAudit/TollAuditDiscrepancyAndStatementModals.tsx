import React from 'react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexModal,
 useVortexI18n, } from '../../components/vortex';
import { TollDiscrepancyResolution } from '../../types/modular-engine';
import { TollAuditState } from './useTollAuditState';

interface TollAuditDiscrepancyAndStatementModalsProps {
  state: TollAuditState;
  onSubmitResolveDiscrepancy: (e: React.FormEvent) => Promise<void>;
  onSubmitCreateStatement: (e: React.FormEvent) => Promise<void>;
  onSubmitReconcileStatement: (e: React.FormEvent) => Promise<void>;
}

export const TollAuditDiscrepancyAndStatementModals: React.FC<TollAuditDiscrepancyAndStatementModalsProps> = ({
  state,
  onSubmitResolveDiscrepancy,
  onSubmitCreateStatement,
  onSubmitReconcileStatement,
}) => {
  const { t } = useVortexI18n();
  const {
    loading,
    showResolveDiscrepancyModal,
    setShowResolveDiscrepancyModal,
    resolvingDiscrepancy,
    resolveDiscrepancyForm,
    setResolveDiscrepancyForm,
    showStatementModal,
    setShowStatementModal,
    statementForm,
    setStatementForm,
    showReconcileStatementModal,
    setShowReconcileStatementModal,
    reconcilingStatement,
    reconcileStatementForm,
    setReconcileStatementForm,
  } = state;

  return (
    <>
      {showResolveDiscrepancyModal && resolvingDiscrepancy && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowResolveDiscrepancyModal(false)}
          title="Resolver Discrepancia"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitResolveDiscrepancy} className="mt-4 space-y-4">
            <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg text-xs">
              <div className="text-[var(--vtx-semanticCritText)] font-bold">
                Impacto Financiero: ${resolvingDiscrepancy.financialImpact.toFixed(2)}
              </div>
              <div className="text-[var(--vtx-textSecondary)] mt-1">
                Cruce: {resolvingDiscrepancy.crossingFolio} &bull; {resolvingDiscrepancy.discrepancyType}
              </div>
            </div>
            <VortexSelect
              label="Acción de Resolución"
              value={resolveDiscrepancyForm.resolution}
              onChange={(val) => setResolveDiscrepancyForm({
                ...resolveDiscrepancyForm,
                resolution: val as TollDiscrepancyResolution,
              })}
              options={[
                { value: 'OperatorDeduction', label: 'Deducir al Operador (Descuento Nómina)' },
                { value: 'CarrierDeduction', label: 'Deducir a Permisionario Tercero (Flete)' },
                { value: 'ConcessionaireCreditNote', label: 'Aclaración con Concesionaria (Nota Crédito)' },
                { value: 'CompanyAbsorbed', label: 'Absorber por la Empresa (Gasto Extraordinario)' },
              ]}
            />
            <VortexInput
              label="Folio de Deducción / Liquidación"
              required
              value={resolveDiscrepancyForm.settlementFolio}
              onChange={(val) => setResolveDiscrepancyForm({ ...resolveDiscrepancyForm, settlementFolio: val })}
            />
            <VortexTextarea
              label={t('Justificación')}
              rows={2}
              value={resolveDiscrepancyForm.notes}
              onChange={(val) => setResolveDiscrepancyForm({ ...resolveDiscrepancyForm, notes: val })}
            />
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowResolveDiscrepancyModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="danger"
              >
                {loading ? 'Aplicando...' : 'Aplicar Resolución'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showStatementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowStatementModal(false)}
          title="Registrar Estado de Cuenta de Concesionaria"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitCreateStatement} className="mt-4 space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Folio Estado de Cuenta"
                required
                value={statementForm.statementFolio}
                onChange={(val) => setStatementForm({ ...statementForm, statementFolio: val })}
              />
              <VortexInput
                label="Proveedor Concesionaria"
                required
                value={statementForm.providerName}
                onChange={(val) => setStatementForm({ ...statementForm, providerName: val })}
              />
            </div>
            <VortexInput
              label="UUID SAT Factura CFDI (36 caracteres)"
              required
              placeholder="8FA491C2-3341-4E7B-98A1-123456789ABC"
              value={statementForm.invoiceUuid}
              onChange={(val) => setStatementForm({ ...statementForm, invoiceUuid: val })}
            />
            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('Subtotal')}
                type="number"
                step="0.01"
                value={statementForm.totalGrossAmount.toString()}
                onChange={(val) => setStatementForm({ ...statementForm, totalGrossAmount: Number(val) || 0 })}
              />
              <VortexInput
                label={t('IVA (16%)')}
                type="number"
                step="0.01"
                value={statementForm.totalVatAmount.toString()}
                onChange={(val) => setStatementForm({ ...statementForm, totalVatAmount: Number(val) || 0 })}
              />
              <VortexInput
                label="Total Neto"
                type="number"
                step="0.01"
                value={statementForm.totalNetAmount.toString()}
                onChange={(val) => setStatementForm({ ...statementForm, totalNetAmount: Number(val) || 0 })}
              />
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowStatementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                {loading ? 'Guardando...' : 'Registrar'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReconcileStatementModal && reconcilingStatement && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReconcileStatementModal(false)}
          title={t('Conciliar con CFDI SAT Timbrado')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitReconcileStatement} className="mt-4 space-y-4">
            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg text-xs text-[var(--vtx-semanticCryoText)]">
              <strong>Estado de Cuenta:</strong> {reconcilingStatement.statementFolio} &bull; Total: ${reconcilingStatement.totalNetAmount.toFixed(2)}
            </div>
            <VortexInput
              label="UUID SAT Emitido por PAC (36 caracteres)"
              required
              value={reconcileStatementForm.invoiceUuid}
              onChange={(val) => setReconcileStatementForm({ ...reconcileStatementForm, invoiceUuid: val })}
            />
            <VortexTextarea
              label="Notas de Conciliación Fiscal"
              rows={2}
              value={reconcileStatementForm.notes}
              onChange={(val) => setReconcileStatementForm({ ...reconcileStatementForm, notes: val })}
            />
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowReconcileStatementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                {loading ? 'Conciliando...' : 'Aplicar Conciliación'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
