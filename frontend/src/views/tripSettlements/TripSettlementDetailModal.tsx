import React from 'react';
import { useVortexTheme, VortexModal, VortexStatusBadge, VortexDataTable, useVortexI18n } from '../../components/vortex';
import type { TripSettlementState } from './useTripSettlementState';

interface TripSettlementDetailModalProps {
  state: TripSettlementState;
}

export const TripSettlementDetailModal: React.FC<TripSettlementDetailModalProps> = ({ state }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { isDetailModalOpen, setIsDetailModalOpen, selectedSettlement } = state;

  return (
    <VortexModal
      tokens={tokens}
      isOpen={isDetailModalOpen}
      onClose={() => setIsDetailModalOpen(false)}
      title={`Detalle de Liquidación - ${selectedSettlement?.folio || ''}`}
      maxWidthClass="max-w-4xl"
    >
      {selectedSettlement && (
        <div className="space-y-6">
          <div className="grid grid-cols-2 sm:grid-cols-4 gap-4 p-4 rounded-xl bg-[var(--vtx-bgElevated)]">
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">Socio / Permisionario</span>
              <span className="text-sm font-semibold">{selectedSettlement.partnerName}</span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">{t('RFC')}</span>
              <span className="text-sm font-semibold">{selectedSettlement.partnerTaxId}</span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">CLABE de Depósito</span>
              <span className="text-sm font-semibold font-mono">{selectedSettlement.bankAccountClabe}</span>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">Estado Actual</span>
              <VortexStatusBadge
                tokens={tokens}
                status={selectedSettlement.status === 'AUTORIZADA' ? 'APPROVED' : selectedSettlement.status === 'BORRADOR' ? 'PENDING' : 'REJECTED'}
                labelOverride={selectedSettlement.status}
                size="sm"
              />
            </div>
          </div>

          <div>
            <h4 className="text-sm font-semibold mb-2">Viajes y Fletes Conciliados</h4>
            <VortexDataTable
              data={selectedSettlement.details}
              rowKey={(d) => d.id}
              emptyMessage="No hay viajes o fletes conciliados."
              columns={[
                {
                  key: 'waybill',
                  header: 'Carta Porte / Asignación',
                  render: (d) => <span className="font-medium">{d.waybillFolio || d.assignmentOrderFolio}</span>,
                },
                {
                  key: 'route',
                  header: 'Ruta',
                  render: (d) => <span style={{ color: tokens.textMuted }} className="text-xs">{`${d.routeOrigin} -> ${d.routeDestination}`}</span>,
                },
                {
                  key: 'unit',
                  header: 'Unidad',
                  render: (d) => <span className="text-xs">{d.economicNumber}</span>,
                },
                {
                  key: 'freightAmount',
                  header: 'Flete Bruto',
                  align: 'right',
                  render: (d) => `$${d.freightAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
                },
                {
                  key: 'partnerCommissionRate',
                  header: 'Comisión',
                  align: 'right',
                  render: (d) => `${(d.partnerCommissionRate * 100).toFixed(0)}%`,
                },
                {
                  key: 'operatorSalaryDeduction',
                  header: 'Sueldo Operador',
                  align: 'right',
                  render: (d) => (
                    <span className="text-[var(--vtx-semanticCritText)]">
                      -${d.operatorSalaryDeduction.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  ),
                },
                {
                  key: 'partnerGrossEarnings',
                  header: 'Ganancia Socio',
                  align: 'right',
                  render: (d) => (
                    <span className="font-semibold text-[var(--vtx-semanticOkText)]">
                      ${d.partnerGrossEarnings.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  ),
                },
              ]}
            />
          </div>

          <div>
            <h4 className="text-sm font-semibold mb-2">Deducciones de Gastos y Vales de Combustible</h4>
            <VortexDataTable
              data={selectedSettlement.deductions}
              rowKey={(ded) => ded.id}
              emptyMessage="No hay deducciones de gastos registradas."
              columns={[
                {
                  key: 'expenseConceptName',
                  header: 'Concepto',
                  render: (ded) => <span className="font-medium">{ded.expenseConceptName}</span>,
                },
                {
                  key: 'voucherFolio',
                  header: 'Folio Vale',
                  render: (ded) => <span className="text-xs">{ded.voucherFolio}</span>,
                },
                {
                  key: 'taxVoucherUuid',
                  header: 'UUID Fiscal SAT',
                  render: (ded) => <span style={{ color: tokens.textMuted }} className="text-xs font-mono">{ded.taxVoucherUuid || 'Sin UUID (No Fiscal)'}</span>,
                },
                {
                  key: 'amount',
                  header: 'Importe Deducible',
                  align: 'right',
                  render: (ded) => (
                    <span className="text-[var(--vtx-semanticCritText)] font-medium">
                      -${ded.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  ),
                },
              ]}
            />
          </div>

          <div className="p-4 rounded-xl border flex flex-col sm:flex-row justify-between items-center bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)]">
            <div>
              <span className="text-xs text-[var(--vtx-textMuted)] block">Total Percepciones: ${selectedSettlement.totalPerceptions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
              <span className="text-xs text-[var(--vtx-textMuted)] block">Total Deducciones: ${selectedSettlement.totalDeductions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
            </div>
            <div className="text-right mt-2 sm:mt-0">
              <span className="text-xs text-[var(--vtx-semanticOkText)] block font-semibold">SALDO NETO A LIQUIDAR</span>
              <span className="text-2xl font-bold text-[var(--vtx-semanticOkText)]">
                ${selectedSettlement.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {selectedSettlement.currency}
              </span>
            </div>
          </div>
        </div>
      )}
    </VortexModal>
  );
};
