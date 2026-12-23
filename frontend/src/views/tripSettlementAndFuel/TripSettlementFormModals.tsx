import React from 'react';
import { PlusCircle, Receipt, DollarSign } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateTripSettlementPayload,
  AddSettlementExpensePayload,
  AddSettlementAdvancePayload,
} from '../../types/modular-engine';

interface TripSettlementFormModalsProps {
  tokens: {
    borderDefault: string;
    semanticWarnBg: string;
    semanticWarnBorder: string;
    semanticWarnText: string;
  };
  loading: boolean;
  showCreateSettlementModal: boolean;
  onCloseCreateSettlement: () => void;
  newSettlement: CreateTripSettlementPayload;
  setNewSettlement: (val: CreateTripSettlementPayload) => void;
  onSubmitCreateSettlement: (e: React.FormEvent) => void;
  showAddExpenseModal: boolean;
  onCloseAddExpense: () => void;
  newExpense: AddSettlementExpensePayload;
  setNewExpense: (val: AddSettlementExpensePayload) => void;
  onSubmitAddExpense: (e: React.FormEvent) => void;
  showAddAdvanceModal: boolean;
  onCloseAddAdvance: () => void;
  newAdvance: AddSettlementAdvancePayload;
  setNewAdvance: (val: AddSettlementAdvancePayload) => void;
  onSubmitAddAdvance: (e: React.FormEvent) => void;
}

export const TripSettlementFormModals: React.FC<TripSettlementFormModalsProps> = ({
  tokens,
  loading,
  showCreateSettlementModal,
  onCloseCreateSettlement,
  newSettlement,
  setNewSettlement,
  onSubmitCreateSettlement,
  showAddExpenseModal,
  onCloseAddExpense,
  newExpense,
  setNewExpense,
  onSubmitAddExpense,
  showAddAdvanceModal,
  onCloseAddAdvance,
  newAdvance,
  setNewAdvance,
  onSubmitAddAdvance,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Create Settlement Modal */}
      {showCreateSettlementModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCreateSettlement}
          title="Nueva Liquidación de Viaje"
          subtitle={t('Generar liquidación operativa con conciliación de odómetro y flete base.')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitCreateSettlement} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="ID Orden de Asignación"
                type="number"
                required
                value={newSettlement.assignmentOrderId}
                onChange={(val) => setNewSettlement({ ...newSettlement, assignmentOrderId: Number(val) })}
              />
              <VortexInput
                label="ID Unidad / Tractor"
                type="number"
                required
                value={newSettlement.unitId}
                onChange={(val) => setNewSettlement({ ...newSettlement, unitId: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('ID Operador')}
                type="number"
                required
                value={newSettlement.operatorId}
                onChange={(val) => setNewSettlement({ ...newSettlement, operatorId: Number(val) })}
              />
              <VortexInput
                label="Flete Base ($ MXN)"
                type="number"
                step="0.01"
                required
                value={newSettlement.baseFreightAmount}
                onChange={(val) => setNewSettlement({ ...newSettlement, baseFreightAmount: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Odómetro Inicial (km)"
                type="number"
                required
                value={newSettlement.initialOdometerKm}
                onChange={(val) => setNewSettlement({ ...newSettlement, initialOdometerKm: Number(val) })}
              />
              <VortexInput
                label="Odómetro Final (km)"
                type="number"
                required
                value={newSettlement.finalOdometerKm}
                onChange={(val) => setNewSettlement({ ...newSettlement, finalOdometerKm: Number(val) })}
              />
            </div>

            <VortexInput
              label="Descripción de Ruta"
              type="text"
              value={newSettlement.routeDescription || ''}
              onChange={(val) => setNewSettlement({ ...newSettlement, routeDescription: val })}
              placeholder="ej. Monterrey -> Nuevo Laredo -> Monterrey"
            />

            <div
              style={{ borderColor: tokens.borderDefault }}
              className="pt-3 border-t flex justify-end gap-2"
            >
              <VortexButton
                type="button"
                variant="ghost"
                size="sm"
                onClick={onCloseCreateSettlement}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                size="sm"
                loading={loading} disabled={loading}
                icon={PlusCircle}
              >
                Crear Liquidación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Add Expense Modal */}
      {showAddExpenseModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAddExpense}
          title="Registrar Gasto de Ruta"
          subtitle={t('Capturar comprobante o ticket de casetas, maniobras o viáticos.')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitAddExpense} className="space-y-4 text-xs">
            <VortexSelect
              label="Tipo de Gasto"
              value={newExpense.expenseType}
              onChange={(val) => setNewExpense({ ...newExpense, expenseType: val })}
              options={[
                { value: 'CASETA_PEAJE', label: 'Caseta de Peaje' },
                { value: 'MANIOBRA', label: 'Maniobra / Carga y Descarga' },
                { value: 'PENSION', label: 'Pensión / Pernocta de Unidad' },
                { value: 'BASCULA', label: 'Báscula de Pesaje' },
                { value: 'VIATICO', label: 'Viático de Ruta' },
                { value: 'OTRO', label: 'Otro Gasto Operativo' },
              ]}
            />

            <VortexInput
              label="Monto ($ MXN)"
              type="number"
              step="0.01"
              required
              value={newExpense.amount}
              onChange={(val) => setNewExpense({ ...newExpense, amount: Number(val) })}
            />

            <VortexInput
              label="Folio de Ticket / Comprobante"
              type="text"
              value={newExpense.voucherOrTicketNumber || ''}
              onChange={(val) => setNewExpense({ ...newExpense, voucherOrTicketNumber: val })}
              placeholder="ej. TK-099281"
            />

            <VortexInput
              label="Tag IAVE/PASE o UUID SAT"
              type="text"
              value={newExpense.electronicTagOrUuid || ''}
              onChange={(val) => setNewExpense({ ...newExpense, electronicTagOrUuid: val })}
              placeholder="ej. TAG-IAVE-998822 o UUID"
            />

            <VortexInput
              label={t('Notas / Justificación')}
              type="text"
              value={newExpense.notes || ''}
              onChange={(val) => setNewExpense({ ...newExpense, notes: val })}
              placeholder="ej. Libramiento norte caseta autopista"
            />

            <div
              style={{ borderColor: tokens.borderDefault }}
              className="pt-3 border-t flex justify-end gap-2"
            >
              <VortexButton
                type="button"
                variant="ghost"
                size="sm"
                onClick={onCloseAddExpense}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                size="sm"
                loading={loading} disabled={loading}
                icon={Receipt}
              >
                Guardar Gasto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Add Advance Modal */}
      {showAddAdvanceModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAddAdvance}
          title={t('Autorizar Anticipo a Operador')}
          subtitle="Registrar anticipo en efectivo o transferencia contra liquidación."
          maxWidthClass="max-w-md"
        >
          <div
            style={{
              backgroundColor: tokens.semanticWarnBg,
              borderColor: tokens.semanticWarnBorder,
              color: tokens.semanticWarnText,
            }}
            className="p-3 rounded-lg border text-xs mb-4"
          >
            Anticipos sujetos a validación de tope normativo por política operativa. Anticipos que superen el límite requieren autorización gerencial previa.
          </div>

          <form onSubmit={onSubmitAddAdvance} className="space-y-4 text-xs">
            <VortexInput
              label="Monto del Anticipo ($ MXN)"
              type="number"
              step="0.01"
              required
              value={newAdvance.amount}
              onChange={(val) => setNewAdvance({ ...newAdvance, amount: Number(val) })}
            />

            <VortexSelect
              label={t('Método de Dispersión')}
              value={newAdvance.paymentMethod}
              onChange={(val) => setNewAdvance({ ...newAdvance, paymentMethod: val })}
              options={[
                { value: 'TRANSFERENCIA', label: 'Transferencia Bancaria SPEI' },
                { value: 'EFECTIVO', label: 'Efectivo en Ventanilla' },
                { value: 'TARJETA_OPERADOR', label: 'Tarjeta de Débito Operador' },
                { value: 'VALE', label: 'Vale de Anticipo' },
              ]}
            />

            <VortexInput
              label="Referencia / Folio"
              type="text"
              required
              value={newAdvance.referenceNumber}
              onChange={(val) => setNewAdvance({ ...newAdvance, referenceNumber: val })}
              placeholder="ej. SPEI-88219"
            />

            <VortexInput
              label="Comentarios / Propósito"
              type="text"
              value={newAdvance.comments || ''}
              onChange={(val) => setNewAdvance({ ...newAdvance, comments: val })}
              placeholder="ej. Viáticos de casetas y pernocta"
            />

            <div
              style={{ borderColor: tokens.borderDefault }}
              className="pt-3 border-t flex justify-end gap-2"
            >
              <VortexButton
                type="button"
                variant="ghost"
                size="sm"
                onClick={onCloseAddAdvance}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                size="sm"
                loading={loading} disabled={loading}
                icon={DollarSign}
              >
                Autorizar Anticipo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
