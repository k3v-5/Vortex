import React from 'react';
import { Fuel, Receipt, DollarSign } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import { TripSettlementDetails } from '../../types/modular-engine';
import { getAuditStatusBadge } from './tripSettlementAndFuelColumns';

interface TripSettlementDetailModalProps {
  selectedSettlement: TripSettlementDetails;
  tokens: {
    bgElevated: string;
    bgSurface: string;
    borderDefault: string;
    textPrimary: string;
    textSecondary: string;
    textMuted: string;
    semanticOkText: string;
    semanticWarnText: string;
    semanticCritText: string;
    accentPrimary: string;
  };
  onClose: () => void;
}

export const TripSettlementDetailModal: React.FC<TripSettlementDetailModalProps> = ({
  selectedSettlement,
  tokens,
  onClose,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Liquidación de Viaje: ${selectedSettlement.folio}`}
      subtitle={`Orden de Asignación: ${selectedSettlement.assignmentOrderFolio} | Operador: ${selectedSettlement.operatorName} | Unidad: ${selectedSettlement.unitEconomicNumber}`}
      maxWidthClass="max-w-4xl"
    >
      <div className="space-y-6">
        <div
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
          className="grid grid-cols-1 md:grid-cols-4 gap-4 p-4 rounded-xl border text-center"
        >
          <div>
            <span style={{ color: tokens.textMuted }} className="text-xs uppercase tracking-wider block">
              Odómetro Inicial
            </span>
            <p style={{ color: tokens.textPrimary }} className="text-base font-bold font-mono">
              {selectedSettlement.initialOdometerKm.toLocaleString()} km
            </p>
          </div>
          <div>
            <span style={{ color: tokens.textMuted }} className="text-xs uppercase tracking-wider block">
              Odómetro Final
            </span>
            <p style={{ color: tokens.textPrimary }} className="text-base font-bold font-mono">
              {selectedSettlement.finalOdometerKm.toLocaleString()} km
            </p>
          </div>
          <div>
            <span style={{ color: tokens.textMuted }} className="text-xs uppercase tracking-wider block">
              Distancia Recorrida
            </span>
            <p style={{ color: tokens.accentPrimary }} className="text-base font-bold font-mono">
              {selectedSettlement.totalKmTraveled.toLocaleString()} km
            </p>
          </div>
          <div>
            <span style={{ color: tokens.textMuted }} className="text-xs uppercase tracking-wider block">
              Ruta / Destino
            </span>
            <p style={{ color: tokens.textPrimary }} className="text-xs font-semibold truncate" title={selectedSettlement.routeDescription}>
              {selectedSettlement.routeDescription || 'N/A'}
            </p>
          </div>
        </div>

        {selectedSettlement.fuelSummary && (
          <div
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
            className="p-4 rounded-xl border space-y-3"
          >
            <div className="flex items-center justify-between">
              <h4
                style={{ color: tokens.textPrimary }}
                className="text-xs font-bold uppercase tracking-wider flex items-center gap-1.5"
              >
                <Fuel style={{ color: tokens.accentPrimary }} className="w-4 h-4" />
                Consumo y Auditoría de Eficiencia Diésel
              </h4>
              {getAuditStatusBadge(selectedSettlement.fuelSummary.auditStatus)}
            </div>
            <div className="grid grid-cols-2 md:grid-cols-5 gap-3 text-xs">
              <div>
                <span style={{ color: tokens.textMuted }}>Litros Totales:</span>
                <p style={{ color: tokens.textPrimary }} className="font-mono font-bold">
                  {selectedSettlement.fuelSummary.totalLitersLoaded.toFixed(2)} L
                </p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }}>Rendimiento Real:</span>
                <p style={{ color: tokens.accentPrimary }} className="font-mono font-bold">
                  {selectedSettlement.fuelSummary.actualEfficiencyKmPerLiter.toFixed(2)} km/L
                </p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }}>Meta por Política:</span>
                <p style={{ color: tokens.textSecondary }} className="font-mono font-bold">
                  {selectedSettlement.fuelSummary.targetEfficiencyKmPerLiter.toFixed(2)} km/L
                </p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }}>Deducción Diésel:</span>
                <p style={{ color: tokens.semanticCritText }} className="font-mono font-bold">
                  ${selectedSettlement.fuelSummary.fuelDeductionAmount.toFixed(2)}
                </p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }}>Bono Rendimiento:</span>
                <p style={{ color: tokens.semanticOkText }} className="font-mono font-bold">
                  ${selectedSettlement.fuelSummary.fuelBonusAmount.toFixed(2)}
                </p>
              </div>
            </div>
          </div>
        )}

        {/* Gastos Comprobados en Ruta */}
        <div className="space-y-3">
          <div className="flex items-center justify-between">
            <h4
              style={{ color: tokens.textPrimary }}
              className="text-xs font-bold uppercase tracking-wider flex items-center gap-1.5"
            >
              <Receipt style={{ color: tokens.accentPrimary }} className="w-4 h-4" />
              Gastos Comprobados en Ruta ({selectedSettlement.expenses.length})
            </h4>
            <span style={{ color: tokens.semanticOkText }} className="text-xs font-bold font-mono">
              Total: ${selectedSettlement.totalExpensesAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })} MXN
            </span>
          </div>
          <VortexDataTable<TripSettlementDetails['expenses'][number]>
            data={selectedSettlement.expenses}
            keyExtractor={(e) => e.id.toString()}
            emptyMessage="No se registraron gastos de ruta para este viaje."
            columns={[
              {
                key: 'type',
                header: 'Tipo de Gasto',
                render: (e) => (
                  <span style={{ color: tokens.textPrimary }} className="font-semibold">
                    {e.expenseType}
                  </span>
                ),
              },
              {
                key: 'ticket',
                header: 'Ticket / Folio',
                render: (e) => (
                  <span style={{ color: tokens.textMuted }} className="font-mono">
                    {e.voucherOrTicketNumber || 'N/A'}
                  </span>
                ),
              },
              {
                key: 'uuid',
                header: 'Tag / UUID SAT',
                render: (e) => (
                  <span style={{ color: tokens.accentPrimary }} className="font-mono">
                    {e.electronicTagOrUuid || 'Sin Tag/CFDI'}
                  </span>
                ),
              },
              {
                key: 'notes',
                header: 'Notas',
                render: (e) => (
                  <span style={{ color: tokens.textSecondary }}>
                    {e.notes || '-'}
                  </span>
                ),
              },
              {
                key: 'amount',
                header: 'Importe',
                align: 'right',
                render: (e) => (
                  <span style={{ color: tokens.textPrimary }} className="font-mono font-bold">
                    ${e.amount.toFixed(2)}
                  </span>
                ),
              },
            ]}
          />
        </div>

        {/* Anticipos Operativos */}
        <div className="space-y-3">
          <div className="flex items-center justify-between">
            <h4
              style={{ color: tokens.textPrimary }}
              className="text-xs font-bold uppercase tracking-wider flex items-center gap-1.5"
            >
              <DollarSign style={{ color: tokens.semanticWarnText }} className="w-4 h-4" />
              Anticipos a Operador ({selectedSettlement.advances.length})
            </h4>
            <span style={{ color: tokens.semanticWarnText }} className="text-xs font-bold font-mono">
              Total: ${selectedSettlement.totalAdvancesAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })} MXN
            </span>
          </div>
          <VortexDataTable<TripSettlementDetails['advances'][number]>
            data={selectedSettlement.advances}
            keyExtractor={(a) => a.id.toString()}
            emptyMessage="No se registraron anticipos para este viaje."
            columns={[
              {
                key: 'date',
                header: 'Fecha',
                render: (a) => (
                  <span style={{ color: tokens.textMuted }}>
                    {new Date(a.advanceDateUtc).toLocaleDateString()}
                  </span>
                ),
              },
              {
                key: 'method',
                header: 'Método',
                render: (a) => (
                  <span style={{ color: tokens.textSecondary }}>
                    {a.paymentMethod}
                  </span>
                ),
              },
              {
                key: 'reference',
                header: 'Referencia',
                render: (a) => (
                  <span style={{ color: tokens.textPrimary }} className="font-mono">
                    {a.referenceNumber}
                  </span>
                ),
              },
              {
                key: 'authorizedBy',
                header: 'Autorizado Por',
                render: (a) => (
                  <span style={{ color: tokens.textSecondary }}>
                    {a.authorizedBy}
                  </span>
                ),
              },
              {
                key: 'amount',
                header: 'Monto',
                align: 'right',
                render: (a) => (
                  <span style={{ color: tokens.semanticWarnText }} className="font-mono font-bold">
                    ${a.amount.toFixed(2)}
                  </span>
                ),
              },
            ]}
          />
        </div>

        {/* Consolidación Financiera */}
        <div
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
          className="p-4 rounded-xl border space-y-3"
        >
          <h4
            style={{ color: tokens.textPrimary }}
            className="text-xs font-bold uppercase tracking-wider"
          >
            Consolidación y Saldo Neto a Dispersar
          </h4>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4 text-xs">
            <div>
              <span style={{ color: tokens.textMuted }} className="block text-[11px]">Flete Convenido:</span>
              <p style={{ color: tokens.semanticOkText }} className="font-mono font-bold text-sm">
                ${selectedSettlement.baseFreightAmount.toFixed(2)}
              </p>
            </div>
            <div>
              <span style={{ color: tokens.textMuted }} className="block text-[11px]">(+) Bonos y Gastos:</span>
              <p style={{ color: tokens.accentPrimary }} className="font-mono font-bold text-sm">
                ${(selectedSettlement.totalBonusesAmount + selectedSettlement.totalExpensesAmount).toFixed(2)}
              </p>
            </div>
            <div>
              <span style={{ color: tokens.textMuted }} className="block text-[11px]">(-) Anticipos y Diésel:</span>
              <p style={{ color: tokens.semanticCritText }} className="font-mono font-bold text-sm">
                ${(selectedSettlement.totalAdvancesAmount + selectedSettlement.fuelDeductionAmount).toFixed(2)}
              </p>
            </div>
            <div
              style={{
                backgroundColor: tokens.bgSurface,
                borderColor: tokens.borderDefault,
              }}
              className="p-2.5 rounded-lg border"
            >
              <span style={{ color: tokens.accentPrimary }} className="font-bold uppercase text-[10px] block">
                Saldo Neto a Pagar:
              </span>
              <p style={{ color: tokens.textPrimary }} className="font-mono font-bold text-lg">
                ${selectedSettlement.netAmountToPay.toLocaleString('en-US', { minimumFractionDigits: 2 })} MXN
              </p>
            </div>
          </div>

          {selectedSettlement.bankDepositReference && (
            <div
              style={{ borderColor: tokens.borderDefault }}
              className="text-xs border-t pt-2 flex items-center justify-between"
            >
              <span style={{ color: tokens.textSecondary }}>
                Referencia Bancaria: <strong style={{ color: tokens.textPrimary }}>{selectedSettlement.bankDepositReference}</strong>
              </span>
              {selectedSettlement.paidAtUtc && (
                <span style={{ color: tokens.textMuted }}>
                  Dispersado el: {new Date(selectedSettlement.paidAtUtc).toLocaleString()}
                </span>
              )}
            </div>
          )}
        </div>

        <div
          style={{ borderColor: tokens.borderDefault }}
          className="flex justify-end pt-3 border-t"
        >
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={onClose}
          >
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
