import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
  VortexSpinner,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type {
  CreateExtraordinaryExpenseReceiptRequest,
  CreateExtraordinaryExpenseReceiptDetailRequest,
} from './types';

interface ReceiptModalProps {
  isOpen: boolean;
  onClose: () => void;
  tokens: {
    textPrimary: string;
    textSecondary: string;
    bgSubtle: string;
    borderDefault: string;
  };
  receiptForm: CreateExtraordinaryExpenseReceiptRequest;
  setReceiptForm: React.Dispatch<React.SetStateAction<CreateExtraordinaryExpenseReceiptRequest>>;
  receiptDetailLine: CreateExtraordinaryExpenseReceiptDetailRequest;
  setReceiptDetailLine: React.Dispatch<React.SetStateAction<CreateExtraordinaryExpenseReceiptDetailRequest>>;
  onAddReceiptDetail: () => void;
  onSaveReceipt: (e: React.FormEvent) => Promise<void>;
  actionLoading: boolean;
  formatCurrency: (val: number) => string;
}

export const ReceiptModal: React.FC<ReceiptModalProps> = ({
  isOpen,
  onClose,
  tokens,
  receiptForm,
  setReceiptForm,
  receiptDetailLine,
  setReceiptDetailLine,
  onAddReceiptDetail,
  onSaveReceipt,
  actionLoading,
  formatCurrency,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Generar Recibo de Gastos Extraordinarios')}
    >
      <form onSubmit={onSaveReceipt} className="space-y-4">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Operador Receptor *
            </label>
            <LookupPicker
              lookupKey="pick-trabajador-gastos"
              onSelect={(item) => {
                if (item) {
                  setReceiptForm(prev => ({
                    ...prev,
                    driverEmployeeId: Number(item.id) || 1,
                    driverFullName: item.description,
                  }));
                }
              }}
              placeholder="Seleccione operador..."
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Unidad Tractocamión *
            </label>
            <LookupPicker
              lookupKey="pick-unidades-gastos"
              onSelect={(item) => {
                if (item) {
                  setReceiptForm(prev => ({
                    ...prev,
                    tractorUnitCode: item.code || item.id,
                  }));
                }
              }}
              placeholder="Seleccione unidad..."
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Remolque (Opcional)
            </label>
            <VortexInput
              value={receiptForm.trailerCode || ''}
              onChange={val => setReceiptForm(prev => ({ ...prev, trailerCode: val }))}
              placeholder="R-XXX"
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Folio de Viaje / Asignación
            </label>
            <VortexInput
              value={receiptForm.tripFolio || ''}
              onChange={val => setReceiptForm(prev => ({ ...prev, tripFolio: val }))}
              placeholder="VIA-YYYY-NNNN"
            />
          </div>
        </div>

        <div
          className="p-3 rounded border space-y-3"
          style={{ backgroundColor: tokens.bgSubtle, borderColor: tokens.borderDefault }}
        >
          <h5 className="text-xs font-semibold" style={{ color: tokens.textPrimary }}>
            Agregar Partida de Gasto
          </h5>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-2">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Concepto *
              </label>
              <LookupPicker
                lookupKey="pick-tipo-concepto-gasto"
                onSelect={(item) => {
                  if (item) {
                    setReceiptDetailLine(prev => ({
                      ...prev,
                      expenseConceptId: Number(item.id) || 1,
                      conceptCode: item.code || 'CONC',
                      conceptName: item.description,
                    }));
                  }
                }}
                placeholder="Seleccionar concepto..."
              />
            </div>

            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Importe Subtotal ($) *
              </label>
              <VortexInput
                type="number"
                step="0.01"
                value={receiptDetailLine.amountMxn ? receiptDetailLine.amountMxn.toString() : ''}
                onChange={val => setReceiptDetailLine(prev => ({ ...prev, amountMxn: parseFloat(val) || 0 }))}
                placeholder="0.00"
              />
            </div>

            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                IVA / Impuesto ($)
              </label>
              <VortexInput
                type="number"
                step="0.01"
                value={receiptDetailLine.taxAmountMxn ? receiptDetailLine.taxAmountMxn.toString() : ''}
                onChange={val => setReceiptDetailLine(prev => ({ ...prev, taxAmountMxn: parseFloat(val) || 0 }))}
                placeholder="0.00"
              />
            </div>

            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Ticket / Ref. Comprobante
              </label>
              <VortexInput
                value={receiptDetailLine.ticketOrInvoiceRef || ''}
                onChange={val => setReceiptDetailLine(prev => ({ ...prev, ticketOrInvoiceRef: val }))}
                placeholder="TCK-12345"
              />
            </div>

            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                UUID Fiscal (Opcional)
              </label>
              <VortexInput
                value={receiptDetailLine.fiscalUuid || ''}
                onChange={val => setReceiptDetailLine(prev => ({ ...prev, fiscalUuid: val }))}
                placeholder={t('UUID SAT')}
              />
            </div>

            <div className="flex items-end">
              <VortexButton
                type="button"
                variant="secondary"
                size="sm"
                onClick={onAddReceiptDetail}
                icon={Plus}
              >
                
                {t('Agregar Partida')}
              </VortexButton>
            </div>
          </div>

          {receiptForm.details.length > 0 && (
            <div className="mt-2">
              <VortexDataTable<CreateExtraordinaryExpenseReceiptDetailRequest>
                data={receiptForm.details}
                rowKey={(_, idx) => idx}
                columns={[
                  {
                    key: 'conceptName',
                    header: 'Concepto',
                    render: d => <span>{d.conceptName}</span>,
                  },
                  {
                    key: 'amountMxn',
                    header: 'Monto',
                    align: 'right',
                    render: d => <span>{formatCurrency(d.amountMxn)}</span>,
                  },
                  {
                    key: 'taxAmountMxn',
                    header: 'IVA',
                    align: 'right',
                    render: d => <span>{formatCurrency(d.taxAmountMxn)}</span>,
                  },
                  {
                    key: 'ticketOrInvoiceRef',
                    header: 'Ticket/Ref',
                    render: d => <span>{d.ticketOrInvoiceRef || 'S/N'}</span>,
                  },
                ]}
              />
            </div>
          )}
        </div>

        <div>
          <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
            Notas / Justificación General
          </label>
          <VortexTextarea
            rows={2}
            value={receiptForm.notes || ''}
            onChange={val => setReceiptForm(prev => ({ ...prev, notes: val }))}
            placeholder={t('Detalle los motivos y causas del gasto en ruta...')}
          />
        </div>

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton
            type="button"
            variant="secondary"
            size="sm"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            size="sm"
            disabled={actionLoading}
          >
            {actionLoading ? <VortexSpinner size="sm" /> : 'Emitir Recibo'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
