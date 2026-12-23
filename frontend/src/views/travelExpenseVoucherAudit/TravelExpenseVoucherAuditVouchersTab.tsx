import React, { useMemo } from 'react';
import {
  VortexDataTable,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexEmptyState,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import {
  Truck,
  Plus,
  Paperclip,
  CheckCircle2,
  DollarSign,
} from 'lucide-react';
import { TravelExpenseVoucherAuditState } from './useTravelExpenseVoucherAuditState';
import {
  getHeaderDetailsColumns,
} from './travelExpenseVoucherAuditColumns';
import {
  ExpenseVoucherAuditHeaderDto,
  ExpenseVoucherAuditDetailDto,
} from '../../types/modular-engine';

interface TravelExpenseVoucherAuditVouchersTabProps {
  state: TravelExpenseVoucherAuditState;
  onAuditDetail: (d: ExpenseVoucherAuditDetailDto) => void;
  onAuthorizeVoucher: (h: ExpenseVoucherAuditHeaderDto) => void;
  onFinalizeVerification: (h: ExpenseVoucherAuditHeaderDto) => void;
  onLoadAttachments: (headerId: number) => void;
}

export const TravelExpenseVoucherAuditVouchersTab: React.FC<TravelExpenseVoucherAuditVouchersTabProps> = ({
  state,
  onAuditDetail,
  onAuthorizeVoucher,
  onFinalizeVerification,
  onLoadAttachments,
}) => {
  const { t } = useVortexI18n();
  const filteredHeaders = useMemo(() => {
    return state.headers.filter((h) => {
      const matchesSearch =
        h.folio.toLowerCase().includes(state.searchFilter.toLowerCase()) ||
        h.employeeFullName.toLowerCase().includes(state.searchFilter.toLowerCase()) ||
        h.tripFolio.toLowerCase().includes(state.searchFilter.toLowerCase()) ||
        h.destination.toLowerCase().includes(state.searchFilter.toLowerCase());

      const matchesStatus = state.statusFilter === 'TODOS' || h.status === state.statusFilter;
      return matchesSearch && matchesStatus;
    });
  }, [state.headers, state.searchFilter, state.statusFilter]);

  const selectedHeaderDetails = useMemo(() => {
    if (!state.selectedHeader) return [];
    return state.details.filter((d) => d.expenseHeaderId === state.selectedHeader!.id);
  }, [state.details, state.selectedHeader]);

  const headerDetailsColumns = getHeaderDetailsColumns(onAuditDetail);

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row gap-3 items-center justify-between bg-[var(--vtx-bgSurface)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
        <div className="w-full sm:w-80">
          <VortexInput
            placeholder={t('Buscar por folio, operador, viaje o destino...')}
            value={state.searchFilter}
            onChange={(val) => state.setSearchFilter(val)}
          />
        </div>

        <div className="w-full sm:w-56">
          <VortexSelect
            value={state.statusFilter}
            onChange={(val) => state.setStatusFilter(val)}
            options={[
              { value: 'TODOS', label: 'Todos los Estados' },
              { value: 'REGISTRADA', label: 'Registrada' },
              { value: 'AUTORIZADA', label: 'Autorizada' },
              { value: 'EN_REVISION', label: 'En Revisión' },
              { value: 'LIBERADA', label: 'Liberada / Cerrada' },
            ]}
          />
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-1 space-y-3">
          {filteredHeaders.length === 0 ? (
            <VortexEmptyState
              title="Sin comprobaciones"
              description="No se encontraron solicitudes con los filtros indicados."
            />
          ) : (
            filteredHeaders.map((h) => {
              const isSelected = state.selectedHeader?.id === h.id;
              return (
                <div
                  key={h.id}
                  onClick={() => {
                    state.setSelectedHeader(h);
                    onLoadAttachments(h.id);
                  }}
                  className={`p-4 rounded-lg border cursor-pointer transition-all ${
                    isSelected
                      ? 'border-[var(--vtx-accentPrimary)] bg-[var(--vtx-bgSubtle)] shadow-sm'
                      : 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] hover:border-[var(--vtx-accentPrimary)]'
                  }`}
                >
                  <div className="flex items-center justify-between mb-2">
                    <span className="font-semibold text-sm text-[var(--vtx-textPrimary)]">
                      {h.folio}
                    </span>
                    <VortexStatusBadge
                      status={
                        h.status === 'LIBERADA'
                          ? 'OK'
                          : h.status === 'EN_REVISION'
                          ? 'INFO'
                          : h.status === 'AUTORIZADA'
                          ? 'WARN'
                          : 'DEFAULT'
                      }
                      labelOverride={h.status.replace(/_/g, ' ')}
                    />
                  </div>

                  <div className="text-sm font-medium text-[var(--vtx-textPrimary)]">
                    {h.employeeFullName} ({h.employeeCode})
                  </div>

                  <div className="text-xs text-[var(--vtx-textSecondary)] mt-1 flex items-center gap-1">
                    <Truck className="w-3.5 h-3.5" />  {t('Viaje:')} {h.tripFolio} | Unidad: {h.vehicleCode}
                  </div>

                  <div className="mt-3 pt-2 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between text-xs">
                    <span className="text-[var(--vtx-textMuted)]">
                      Solicitado: <strong className="text-[var(--vtx-textPrimary)]">${h.requestedAmount.toLocaleString('es-MX')}</strong>
                    </span>
                    <span className="text-[var(--vtx-textMuted)]">
                      Comprobado: <strong className="text-[var(--vtx-textPrimary)]">${h.verifiedAmount.toLocaleString('es-MX')}</strong>
                    </span>
                  </div>
                </div>
              );
            })
          )}
        </div>

        <div className="lg:col-span-2">
          {state.selectedHeader ? (
            <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5 space-y-5">
              <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 border-b border-[var(--vtx-borderDefault)] pb-4">
                <div>
                  <div className="flex items-center gap-3">
                    <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">
                      
                      {t('Folio:')} {state.selectedHeader.folio}
                    </h2>
                    <VortexStatusBadge
                      status={
                        state.selectedHeader.status === 'LIBERADA'
                          ? 'OK'
                          : state.selectedHeader.status === 'EN_REVISION'
                          ? 'INFO'
                          : 'WARN'
                      }
                      labelOverride={state.selectedHeader.status.replace(/_/g, ' ')}
                    />
                  </div>
                  <p className="text-xs text-[var(--vtx-textSecondary)] mt-1">
                    
                    {t('Destino:')} {state.selectedHeader.destination} | Viaje: {state.selectedHeader.tripFolio}
                  </p>
                </div>

                <div className="flex items-center gap-2">
                  {state.selectedHeader.status === 'REGISTRADA' && (
                    <VortexButton
                      variant="primary"
                      icon={DollarSign}
                      onClick={() => onAuthorizeVoucher(state.selectedHeader!)}
                    >
                      Dispersar Viático
                    </VortexButton>
                  )}

                  {state.selectedHeader.status !== 'LIBERADA' && (
                    <>
                      <VortexButton
                        variant="secondary"
                        icon={Plus}
                        onClick={() => {
                          state.setNewDetailForm({
                            ...state.newDetailForm,
                            expenseHeaderId: state.selectedHeader!.id,
                          });
                          state.setIsAddDetailModalOpen(true);
                        }}
                      >
                        
                        {t('Agregar Partida')}
                      </VortexButton>

                      <VortexButton
                        variant="secondary"
                        icon={Paperclip}
                        onClick={() => {
                          state.setAttachmentForm({
                            ...state.attachmentForm,
                            expenseHeaderId: state.selectedHeader!.id,
                          });
                          state.setIsUploadAttachmentModalOpen(true);
                        }}
                      >
                        Anexar Digital
                      </VortexButton>

                      <VortexButton
                        variant="primary"
                        icon={CheckCircle2}
                        onClick={() => onFinalizeVerification(state.selectedHeader!)}
                      >
                        Finiquitar y Cerrar
                      </VortexButton>
                    </>
                  )}
                </div>
              </div>

              <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 bg-[var(--vtx-bgCanvas)] p-4 rounded-lg border border-[var(--vtx-borderDefault)] text-xs">
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Anticipo Dispersado</span>
                  <span className="font-bold text-sm text-[var(--vtx-textPrimary)]">
                    ${state.selectedHeader.disbursedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Total Comprobado</span>
                  <span className="font-bold text-sm text-[var(--vtx-accentPrimary)]">
                    ${state.selectedHeader.verifiedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Partidas Registradas</span>
                  <span className="font-bold text-sm text-[var(--vtx-textPrimary)]">
                    {selectedHeaderDetails.length} Comprobantes
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block">Saldo Neto Liquidación</span>
                  <span
                    className={`font-bold text-sm ${
                      state.selectedHeader.balanceRefundAmount < 0
                        ? 'text-[var(--vtx-semanticWarnText)]'
                        : state.selectedHeader.balanceRefundAmount > 0
                        ? 'text-[var(--vtx-semanticCritText)]'
                        : 'text-[var(--vtx-textPrimary)]'
                    }`}
                  >
                    ${Math.abs(state.selectedHeader.balanceRefundAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}{' '}
                    {state.selectedHeader.balanceRefundAmount < 0 ? '(A favor Empresa)' : state.selectedHeader.balanceRefundAmount > 0 ? '(A favor Operador)' : '(Saldado)'}
                  </span>
                </div>
              </div>

              <div>
                <h3 className="text-sm font-semibold text-[var(--vtx-textPrimary)] mb-3 flex items-center justify-between">
                  <span>Desglose de Partidas y Comprobantes ({selectedHeaderDetails.length})</span>
                </h3>

                {selectedHeaderDetails.length === 0 ? (
                  <VortexEmptyState
                    title="Sin partidas comprobadas"
                    description="Este viaje no cuenta con facturas o tickets registrados aún."
                  />
                ) : (
                  <VortexDataTable<ExpenseVoucherAuditDetailDto>
                    data={selectedHeaderDetails}
                    columns={headerDetailsColumns}
                    emptyMessage="Este viaje no cuenta con facturas o tickets registrados aún."
                  />
                )}
              </div>
            </div>
          ) : (
            <VortexEmptyState
              title={t('Ninguna solicitud seleccionada')}
              description="Seleccione una solicitud del panel lateral para inspeccionar el desglose de gastos y anexos."
            />
          )}
        </div>
      </div>
    </div>
  );
};
