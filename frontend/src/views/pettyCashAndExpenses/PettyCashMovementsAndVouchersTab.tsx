import React from 'react';
import { Search, Plus, ShieldCheck, AlertTriangle } from 'lucide-react';
import {
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
  VortexSpinner, useVortexI18n } from '../../components/vortex';
import {
  PettyCashFundDto,
  PettyCashMovementDto,
  PettyCashVoucherDetailDto,
  AddVoucherDetailPayload
} from './types';

interface PettyCashMovementsAndVouchersTabProps {
  movementsSearch: string;
  setMovementsSearch: (val: string) => void;
  selectedFundId: number | null;
  setSelectedFundId: (id: number | null) => void;
  funds: PettyCashFundDto[];
  openMovementCreate: (fundId?: number) => void;
  filteredMovements: PettyCashMovementDto[];
  movementColumns: VortexDataTableColumn<PettyCashMovementDto>[];
  selectedMovement: PettyCashMovementDto | null;
  loadMovementVouchers: (movement: PettyCashMovementDto) => void;
  vouchers: PettyCashVoucherDetailDto[];
  loadingVouchers: boolean;
  setVoucherForm: (form: AddVoucherDetailPayload) => void;
  setShowVoucherModal: (show: boolean) => void;
}

export const PettyCashMovementsAndVouchersTab: React.FC<PettyCashMovementsAndVouchersTabProps> = ({
  movementsSearch,
  setMovementsSearch,
  selectedFundId,
  setSelectedFundId,
  funds,
  openMovementCreate,
  filteredMovements,
  movementColumns,
  selectedMovement,
  loadMovementVouchers,
  vouchers,
  loadingVouchers,
  setVoucherForm,
  setShowVoucherModal
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row gap-3 items-center justify-between">
        <div className="flex items-center gap-2 w-full sm:w-auto flex-wrap">
          <div className="w-full sm:w-80">
            <VortexInput
              value={movementsSearch}
              onChange={val => setMovementsSearch(val)}
              placeholder={t('Buscar por folio, concepto o beneficiario...')}
              icon={Search}
            />
          </div>

          <div className="w-60">
            <VortexSelect
              value={selectedFundId || ''}
              onChange={val => setSelectedFundId(val ? Number(val) : null)}
              options={[
                { value: '', label: 'Todos los Fondos' },
                ...funds.map(f => ({ value: f.id, label: `${f.fundCode} - ${f.fundName}` })),
              ]}
            />
          </div>
        </div>

        <VortexButton
          variant="primary"
          onClick={() => openMovementCreate(selectedFundId || undefined)}
        >
          <Plus className="w-4 h-4 mr-1" />
          
          {t('Registrar Movimiento')}
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] overflow-hidden shadow-sm">
          <VortexDataTable
            data={filteredMovements}
            columns={movementColumns}
            keyExtractor={m => m.id}
            onRowClick={m => loadMovementVouchers(m)}
            emptyMessage="No se encontraron movimientos de efectivo registrados."
          />
        </div>

        <div className="rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] p-5 shadow-sm">
          <div className="flex items-center justify-between pb-3 border-b border-[var(--vtx-borderDefault)] mb-4">
            <div>
              <h3 className="font-semibold text-base text-[var(--vtx-textPrimary)]">
                Comprobantes Fiscales (CFDI)
              </h3>
              <span className="text-xs text-[var(--vtx-textMuted)]">
                {selectedMovement ? `Movimiento ${selectedMovement.movementFolio}` : 'Selecciona un movimiento'}
              </span>
            </div>

            {selectedMovement && (
              <VortexButton
                variant="cryo"
                size="sm"
                onClick={() => {
                  setVoucherForm({
                    movementId: selectedMovement.id,
                    expenseConceptId: 0,
                    expenseConceptCode: '',
                    expenseConceptName: '',
                    fiscalUuid: '',
                    invoiceFolio: '',
                    supplierTaxId: '',
                    supplierName: '',
                    subtotal: selectedMovement.subtotalAmount,
                    taxes: selectedMovement.taxesAmount,
                    total: selectedMovement.totalAmount,
                    isDeductibleSat: true,
                    attachmentFileName: '',
                    notes: ''
                  });
                  setShowVoucherModal(true);
                }}
              >
                <Plus className="w-3.5 h-3.5 mr-1" />
                Adjuntar CFDI
              </VortexButton>
            )}
          </div>

          {loadingVouchers && (
            <div className="py-8 flex justify-center">
              <VortexSpinner size="md" />
            </div>
          )}

          {!loadingVouchers && selectedMovement && (
            <div className="space-y-3">
              {vouchers.map(v => (
                <div
                  key={v.id}
                  className="p-3 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSubtle)]/30 space-y-2 text-xs"
                >
                  <div className="flex items-start justify-between">
                    <div>
                      <span className="font-semibold text-sm text-[var(--vtx-textPrimary)] block">
                        {v.expenseConceptName}
                      </span>
                      <span className="text-[var(--vtx-textMuted)]">
                        {v.supplierName || 'Proveedor No Registrado'} ({v.supplierTaxId || 'RFC Genérico'})
                      </span>
                    </div>
                    <span className="font-mono font-bold text-sm text-[var(--vtx-textPrimary)]">
                      ${v.total.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>

                  <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between text-[var(--vtx-textSecondary)]">
                    <div>
                      {v.fiscalUuid ? (
                        <span className="inline-flex items-center gap-1 font-mono text-[10px] text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-1.5 py-0.5 rounded">
                          <ShieldCheck className="w-3 h-3" />
                          {v.fiscalUuid.substring(0, 18)}...
                        </span>
                      ) : (
                        <span className="inline-flex items-center gap-1 text-[10px] text-[var(--vtx-semanticWarnText)] bg-[var(--vtx-semanticWarnBg)] px-1.5 py-0.5 rounded">
                          <AlertTriangle className="w-3 h-3" />
                          Comprobante Estándar (Sin CFDI)
                        </span>
                      )}
                    </div>
                    <span>{t('Folio:')} {v.invoiceFolio || 'N/D'}</span>
                  </div>
                </div>
              ))}

              {vouchers.length === 0 && (
                <div className="text-center py-6 text-[var(--vtx-textMuted)] text-xs">
                  Aún no hay comprobantes adjuntos a este movimiento.
                </div>
              )}
            </div>
          )}

          {!loadingVouchers && !selectedMovement && (
            <div className="text-center py-12 text-[var(--vtx-textMuted)] text-sm">
              Selecciona un movimiento en la lista para revisar o adjuntar facturas fiscales y comprobantes de gasto.
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
