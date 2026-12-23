import React from 'react';
import { Receipt, FileCheck, CheckCircle2 } from 'lucide-react';
import { ClientBankDepositDto } from '../../types/modular-engine';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { formatCurrency } from './types';

interface PaymentApplicationTabProps {
  deposits: ClientBankDepositDto[];
  selectedDepositId: number | '';
  onDepositChange: (depositId: number | '') => void;
  appInvoiceId: number;
  onInvoiceIdChange: (id: number) => void;
  appInvoiceSeries: string;
  onInvoiceSeriesChange: (series: string) => void;
  appInvoiceFolio: string;
  onInvoiceFolioChange: (folio: string) => void;
  appInvoiceUuid: string;
  onInvoiceUuidChange: (uuid: string) => void;
  appPreviousBalance: number;
  onPreviousBalanceChange: (balance: number) => void;
  appAmountToApply: number;
  onAmountToApplyChange: (amount: number) => void;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const PaymentApplicationTab: React.FC<PaymentApplicationTabProps> = ({
  deposits,
  selectedDepositId,
  onDepositChange,
  appInvoiceId,
  onInvoiceIdChange,
  appInvoiceSeries,
  onInvoiceSeriesChange,
  appInvoiceFolio,
  onInvoiceFolioChange,
  appInvoiceUuid,
  onInvoiceUuidChange,
  appPreviousBalance,
  onPreviousBalanceChange,
  appAmountToApply,
  onAmountToApplyChange,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  const selectedDepositObj = deposits.find((d) => d.id === Number(selectedDepositId));

  return (
    <div className="mt-4 grid grid-cols-1 lg:grid-cols-3 gap-6">
      <div className="bg-[var(--vtx-bgElevated)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm flex flex-col justify-between">
        <div>
          <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <Receipt className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            Aplicación de Pago a Factura CFDI 4.0
          </h3>
          <p className="text-xs text-[var(--vtx-textSecondary)] mt-1">
            Afecta directamente el saldo insoluto de la factura fiscal y concilia el movimiento bancario recaudado.
          </p>

          <form onSubmit={onSubmit} className="mt-4 space-y-4">
            <VortexSelect
              label="Depósito Bancario con Saldo Disponible:"
              value={String(selectedDepositId)}
              onChange={(val) => onDepositChange(val ? Number(val) : '')}
              required
              options={[
                { value: '', label: '-- Seleccionar Depósito --' },
                ...deposits
                  .filter((d) => d.availableBalance > 0)
                  .map((d) => ({
                    value: String(d.id),
                    label: `${d.depositFolio} | ${d.customerName} | Saldo: ${formatCurrency(d.availableBalance)}`,
                  })),
              ]}
            />

            {selectedDepositObj && (
              <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg text-xs space-y-1">
                <div>
                  <span className="font-semibold text-[var(--vtx-semanticCryoText)]">Referencia:</span>{' '}
                  <span className="text-[var(--vtx-textSecondary)]">{selectedDepositObj.bankMovementReference}</span>
                </div>
                <div>
                  <span className="font-semibold text-[var(--vtx-semanticCryoText)]">Banco:</span>{' '}
                  <span className="text-[var(--vtx-textSecondary)]">
                    {selectedDepositObj.bankName} ({selectedDepositObj.bankAccountNumber})
                  </span>
                </div>
                <div>
                  <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{t('Saldo Disponible:')}</span>{' '}
                  <span className="font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(selectedDepositObj.availableBalance)}</span>
                </div>
              </div>
            )}

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="ID Factura:"
                type="number"
                required
                value={String(appInvoiceId)}
                onChange={(val) => onInvoiceIdChange(Number(val) || 0)}
              />
              <VortexInput
                label="Serie Factura:"
                required
                value={appInvoiceSeries}
                onChange={onInvoiceSeriesChange}
              />
              <VortexInput
                label="Folio Factura:"
                required
                value={appInvoiceFolio}
                onChange={onInvoiceFolioChange}
              />
            </div>

            <VortexInput
              label="UUID Fiscal Factura:"
              required
              value={appInvoiceUuid}
              onChange={onInvoiceUuidChange}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Saldo Anterior:"
                type="number"
                step="0.01"
                required
                value={String(appPreviousBalance)}
                onChange={(val) => onPreviousBalanceChange(Number(val) || 0)}
              />
              <VortexInput
                label="Monto a Aplicar:"
                type="number"
                step="0.01"
                required
                value={String(appAmountToApply)}
                onChange={(val) => onAmountToApplyChange(Number(val) || 0)}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgSubtle)] border border-[var(--vtx-borderDefault)] rounded-lg flex items-center justify-between text-xs">
              <span className="font-semibold text-[var(--vtx-textSecondary)]">Saldo Insoluto Resultante:</span>
              <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">
                {formatCurrency(Math.max(0, appPreviousBalance - appAmountToApply))}
              </span>
            </div>

            <VortexButton
              type="submit"
              loading={loading} disabled={loading || !selectedDepositId || appAmountToApply <= 0}
              variant="primary"
              icon={CheckCircle2}
            >
              Aplicar Cobranza y Recalcular
            </VortexButton>
          </form>
        </div>
      </div>

      <div className="lg:col-span-2 bg-[var(--vtx-bgElevated)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm flex flex-col justify-between">
        <div>
          <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <FileCheck className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
            Historial de Facturas y Aplicaciones de Cobranza
          </h3>
          <p className="text-xs text-[var(--vtx-textSecondary)] mt-1">
            Consulta analítica de las últimas recepciones de pago procesadas en el período.
          </p>

          <div className="mt-4 border border-[var(--vtx-borderDefault)] rounded-lg overflow-hidden">
            <DynamicBrowserGrid browserKey="brw-reporte-aplicacion-pagos" />
          </div>
        </div>
      </div>
    </div>
  );
};
