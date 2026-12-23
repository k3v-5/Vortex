import React from 'react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import {
  Plus as PlusIcon,
  QrCode as QrCodeIcon,
} from 'lucide-react';
import type { CustomsManeuverVoucherDto } from '../../types/modular-engine';

export interface InternationalDispatchVouchersTabProps {
  vouchers: CustomsManeuverVoucherDto[];
  onOpenCreateVoucherModal: () => void;
  onAuthorizeVoucher: (id: number) => void;
  onOpenReconcileModal: (voucher: CustomsManeuverVoucherDto) => void;
}

export const InternationalDispatchVouchersTab: React.FC<InternationalDispatchVouchersTabProps> = ({
  vouchers,
  onOpenCreateVoucherModal,
  onAuthorizeVoucher,
  onOpenReconcileModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-3 rounded-xl border border-[var(--vtx-borderDefault)]">
        <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
          Vales Digitales con Firma Criptográfica y Código QR para Operadores y Maniobras en Garita
        </span>

        <VortexButton
          onClick={onOpenCreateVoucherModal}
          variant="primary"
          icon={PlusIcon}
        >
          Emitir Vale Maniobra
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {vouchers.map((v) => (
          <div key={v.id} className="p-4 rounded-xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] space-y-3">
            <div className="flex justify-between items-start">
              <div>
                <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)] text-sm block">{v.folio}</span>
                <span className="text-[11px] text-[var(--vtx-textMuted)]">{v.serviceTypeName}</span>
              </div>
              <span
                className={`px-2 py-0.5 rounded text-[10px] font-semibold ${
                  v.status === 'Autorizado'
                    ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                    : v.status === 'ConciliadoFactura'
                    ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
                    : v.status === 'Cancelado'
                    ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
                    : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                }`}
              >
                {v.statusName}
              </span>
            </div>

            <div className="space-y-1 text-xs text-[var(--vtx-textMuted)]">
              <div className="flex justify-between">
                <span>{t('Proveedor:')}</span>
                <span className="text-[var(--vtx-textPrimary)] truncate max-w-[150px]">{v.providerName}</span>
              </div>
              <div className="flex justify-between">
                <span>{t('Unidad:')}</span>
                <span className="font-mono text-[var(--vtx-textPrimary)]">{v.tractorUnitCode}</span>
              </div>
              <div className="flex justify-between">
                <span>{t('Subtotal:')}</span>
                <span className="font-mono text-[var(--vtx-textSecondary)]">${v.subtotal.toFixed(2)}</span>
              </div>
              <div className="flex justify-between">
                <span>IVA (16%):</span>
                <span className="font-mono text-[var(--vtx-textMuted)]">+${v.vatAmount.toFixed(2)}</span>
              </div>
              <div className="flex justify-between">
                <span>{t('Retención 4%:')}</span>
                <span className="font-mono text-[var(--vtx-semanticCritText)]">-${v.vatRetentionAmount.toFixed(2)}</span>
              </div>
              <div className="flex justify-between font-bold text-[var(--vtx-textPrimary)] pt-1 border-t border-[var(--vtx-borderDefault)]">
                <span>Total a Pagar:</span>
                <span className="font-mono text-[var(--vtx-semanticOkText)]">${v.totalAmount.toFixed(2)} {v.currency}</span>
              </div>
            </div>

            <div className="flex items-center gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <div className="p-1 rounded bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)]">
                <QrCodeIcon className="w-5 h-5 text-[var(--vtx-textMuted)]" />
              </div>
              <div className="flex-1 text-[10px] font-mono text-[var(--vtx-textMuted)] truncate">
                {v.qrCodePayload}
              </div>
            </div>

            <div className="flex gap-2 pt-1">
              {v.status === 'EmitidoPendiente' && (
                <VortexButton
                  variant="success"
                  className="flex-1"
                  onClick={() => onAuthorizeVoucher(v.id)}
                >
                  
                  {t('Autorizar')}
                </VortexButton>
              )}
              {v.status === 'Autorizado' && (
                <VortexButton
                  variant="primary"
                  className="flex-1"
                  onClick={() => onOpenReconcileModal(v)}
                >
                  Conciliar Factura
                </VortexButton>
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
