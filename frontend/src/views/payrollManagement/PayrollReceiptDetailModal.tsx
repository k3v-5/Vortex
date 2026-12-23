import React from 'react';
import { CheckCircle2 } from 'lucide-react';
import { VortexModal, VortexButton, useVortexI18n } from '../../components/vortex';
import { PayrollEngineReceiptDto } from '../../types/modular-engine';

export interface PayrollReceiptDetailModalProps {
  selectedReceiptDetail: PayrollEngineReceiptDto | null;
  onClose: () => void;
}

export const PayrollReceiptDetailModal: React.FC<PayrollReceiptDetailModalProps> = ({
  selectedReceiptDetail,
  onClose,
}) => {
  const { t } = useVortexI18n();
  if (!selectedReceiptDetail) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Recibo Fiscal de Nómina ${selectedReceiptDetail.receiptFolio}`}
      maxWidthClass="max-w-2xl"
    >
      <div className="p-6 space-y-4 max-h-[80vh] overflow-y-auto">
        <div className="grid grid-cols-2 gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
          <div>
            <div className="text-xs text-[var(--vtx-textMuted)]">{t('Colaborador')}</div>
            <div className="font-bold text-[var(--vtx-textPrimary)]">{selectedReceiptDetail.employeeName}</div>
            <div className="text-xs text-[var(--vtx-textSecondary)]">{selectedReceiptDetail.jobPosition}</div>
            <div className="text-xs text-[var(--vtx-textMuted)] mt-1">NSS: {selectedReceiptDetail.employeeNss}</div>
          </div>
          <div>
            <div className="text-xs text-[var(--vtx-textMuted)]">Datos Fiscales</div>
            <div className="font-mono text-xs text-[var(--vtx-textPrimary)]">{t('RFC:')} {selectedReceiptDetail.employeeRfc}</div>
            <div className="font-mono text-xs text-[var(--vtx-textPrimary)]">CURP: {selectedReceiptDetail.employeeCurp}</div>
            <div className="text-xs text-[var(--vtx-textMuted)] mt-1">
              SBC: ${selectedReceiptDetail.integratedDailySalarySbc.toFixed(2)}
            </div>
          </div>
        </div>

        <div>
          <h4 className="text-xs font-semibold text-[var(--vtx-semanticOkText)] uppercase tracking-wider mb-2">
            Desglose de Percepciones
          </h4>
          <div className="space-y-1">
            {selectedReceiptDetail.perceptions.map((p) => (
              <div key={p.id} className="flex justify-between text-xs py-1 border-b border-[var(--vtx-borderStrong)]">
                <span>
                  {p.description} (SAT: {p.satPerceptionKey})
                </span>
                <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">${p.totalAmount.toFixed(2)}</span>
              </div>
            ))}
            <div className="flex justify-between text-xs font-bold pt-1 text-[var(--vtx-semanticOkText)]">
              <span>Total Percepciones Brutas</span>
              <span>${selectedReceiptDetail.totalGrossPerceptions.toFixed(2)}</span>
            </div>
          </div>
        </div>

        <div>
          <h4 className="text-xs font-semibold text-[var(--vtx-semanticCritText)] uppercase tracking-wider mb-2">
            Desglose de Deducciones
          </h4>
          <div className="space-y-1">
            {selectedReceiptDetail.deductions.map((d) => (
              <div key={d.id} className="flex justify-between text-xs py-1 border-b border-[var(--vtx-borderStrong)]">
                <span>
                  {d.description} (SAT: {d.satDeductionKey})
                </span>
                <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">${d.amount.toFixed(2)}</span>
              </div>
            ))}
            <div className="flex justify-between text-xs font-bold pt-1 text-[var(--vtx-semanticCritText)]">
              <span>Total Deducciones</span>
              <span>${selectedReceiptDetail.totalDeductions.toFixed(2)}</span>
            </div>
          </div>
        </div>

        <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-xl flex items-center justify-between">
          <span className="font-bold text-[var(--vtx-textPrimary)]">{t('Neto a Pagar')}</span>
          <span className="text-xl font-bold font-mono text-[var(--vtx-semanticOkText)]">
            ${selectedReceiptDetail.netSalaryToPay.toFixed(2)} MXN
          </span>
        </div>

        {selectedReceiptDetail.fiscalUuid && (
          <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl space-y-2">
            <div className="flex items-center justify-between">
              <span className="text-xs font-bold text-[var(--vtx-semanticOkText)] flex items-center gap-1.5">
                <CheckCircle2 className="w-4 h-4" />
                Timbrado Fiscal Certificado por SAT / PAC
              </span>
              <span className="text-[11px] text-[var(--vtx-textMuted)]">{selectedReceiptDetail.pacProviderName}</span>
            </div>
            <div>
              <span className="text-[10px] text-[var(--vtx-textMuted)] block">Folio Fiscal (UUID):</span>
              <span className="font-mono text-xs text-[var(--vtx-textPrimary)]">{selectedReceiptDetail.fiscalUuid}</span>
            </div>
            <div>
              <span className="text-[10px] text-[var(--vtx-textMuted)] block">Sello Digital CFD (Control):</span>
              <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] break-all">
                {selectedReceiptDetail.digitalSealCfd}
              </span>
            </div>
            <div>
              <span className="text-[10px] text-[var(--vtx-textMuted)] block">Sello Digital SAT:</span>
              <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] break-all">
                {selectedReceiptDetail.digitalSealSat}
              </span>
            </div>
          </div>
        )}

        <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
          <VortexButton variant="secondary" type="button" onClick={onClose}>
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
