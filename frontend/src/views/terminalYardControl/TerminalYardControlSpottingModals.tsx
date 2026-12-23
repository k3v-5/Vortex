import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import { Check } from 'lucide-react';
import {
  TerminalYardParkingSpotDto,
  TerminalYardSpottingMovementDto,
  CreateTerminalSpottingMovementRequest,
  CompleteTerminalSpottingMovementRequest,
  RegisterTerminalOperationExpenseRequest,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';

export interface TerminalYardControlSpottingModalsProps {
  parkingSpots: TerminalYardParkingSpotDto[];
  showSpottingModal: boolean;
  onCloseSpottingModal: () => void;
  spottingForm: CreateTerminalSpottingMovementRequest;
  setSpottingForm: React.Dispatch<React.SetStateAction<CreateTerminalSpottingMovementRequest>>;
  handleCreateSpotting: (e: React.FormEvent) => void;
  showCompleteModal: boolean;
  onCloseCompleteModal: () => void;
  selectedMovementForCompletion: TerminalYardSpottingMovementDto | null;
  completionForm: CompleteTerminalSpottingMovementRequest;
  setCompletionForm: React.Dispatch<React.SetStateAction<CompleteTerminalSpottingMovementRequest>>;
  handleCompleteSpotting: (e: React.FormEvent) => void;
  showExpenseModal: boolean;
  onCloseExpenseModal: () => void;
  expenseForm: RegisterTerminalOperationExpenseRequest;
  setExpenseForm: React.Dispatch<React.SetStateAction<RegisterTerminalOperationExpenseRequest>>;
  handleRegisterExpense: (e: React.FormEvent) => void;
  spottingMovements: TerminalYardSpottingMovementDto[];
  loading: boolean;
}

export const TerminalYardControlSpottingModals: React.FC<TerminalYardControlSpottingModalsProps> = ({
  parkingSpots,
  showSpottingModal,
  onCloseSpottingModal,
  spottingForm,
  setSpottingForm,
  handleCreateSpotting,
  showCompleteModal,
  onCloseCompleteModal,
  selectedMovementForCompletion,
  completionForm,
  setCompletionForm,
  handleCompleteSpotting,
  showExpenseModal,
  onCloseExpenseModal,
  expenseForm,
  setExpenseForm,
  handleRegisterExpense,
  spottingMovements,
  loading,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && expenseForm.authorizedBy !== sessionAuthorizer) {
      setExpenseForm({ ...expenseForm, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, expenseForm.authorizedBy]);

  return (
    <>
      {/* Modal Nueva Maniobra Spotting */}
      <VortexModal
        isOpen={showSpottingModal}
        onClose={onCloseSpottingModal}
        title="Programar Maniobra de Hostler (Spotting)"
      >
        <form onSubmit={handleCreateSpotting} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Tipo de Maniobra
              </label>
              <VortexSelect
                value={spottingForm.movementType}
                onChange={(val) => setSpottingForm({ ...spottingForm, movementType: val as any })}
                options={[
                  { value: 'Repositioning', label: 'Reubicación Interna' },
                  { value: 'CrossDockStaging', label: 'Posicionamiento en Rampa' },
                  { value: 'WashBayTransfer', label: 'Traslado a Lavado' },
                  { value: 'ShopMaintenanceTransfer', label: 'Traslado a Taller' },
                  { value: 'OutboundStaging', label: 'Bahía de Salida' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Identificador de Unidad / Remolque
              </label>
              <VortexInput
                value={spottingForm.unitOrTrailerIdentifier}
                onChange={(val) => setSpottingForm({ ...spottingForm, unitOrTrailerIdentifier: val.toUpperCase() })}
                placeholder="R-8840"
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Bahía Origen
              </label>
              <VortexSelect
                value={spottingForm.sourceSpotId ? String(spottingForm.sourceSpotId) : ''}
                onChange={(val) => setSpottingForm({ ...spottingForm, sourceSpotId: val ? Number(val) : undefined })}
                options={[
                  { value: '', label: 'Punto de Entrada / Caseta' },
                  ...parkingSpots.map(s => ({
                    value: String(s.id),
                    label: `${s.spotName} (${s.blockZone})`
                  }))
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Bahía / Rampa Destino
              </label>
              <VortexSelect
                value={spottingForm.targetSpotId ? String(spottingForm.targetSpotId) : ''}
                onChange={(val) => setSpottingForm({ ...spottingForm, targetSpotId: val ? Number(val) : undefined })}
                options={[
                  { value: '', label: 'Seleccione bahía destino' },
                  ...parkingSpots.map(s => ({
                    value: String(s.id),
                    label: `${s.spotName} (${s.blockZone} - ${s.occupancyStatus})`
                  }))
                ]}
              />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Operador de Mula
              </label>
              <VortexInput
                value={spottingForm.hostlerOperatorName}
                onChange={(val) => setSpottingForm({ ...spottingForm, hostlerOperatorName: val })}
                placeholder="Juan Escutia"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Tractor Spotter (Mula)
              </label>
              <VortexInput
                value={spottingForm.spotterTruckUnitNumber || ''}
                onChange={(val) => setSpottingForm({ ...spottingForm, spotterTruckUnitNumber: val.toUpperCase() })}
                placeholder="MULA-01"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Tarifa Maniobra (MXN)
              </label>
              <VortexInput
                type="number"
                value={(spottingForm.spottingFeeAmount ?? 0).toString()}
                onChange={(val) => setSpottingForm({ ...spottingForm, spottingFeeAmount: Number(val) })}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Observaciones / Instrucciones
            </label>
            <VortexInput
              value={spottingForm.observations || ''}
              onChange={(val) => setSpottingForm({ ...spottingForm, observations: val })}
              placeholder="Prioridad alta para carga refrigerada"
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={onCloseSpottingModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit" loading={loading}>
              Asignar Maniobra
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal Concluir Maniobra */}
      <VortexModal
        isOpen={showCompleteModal}
        onClose={onCloseCompleteModal}
        title={t('Concluir Maniobra de Spotting')}
      >
        <form onSubmit={handleCompleteSpotting} className="space-y-4">
          <p className="text-xs text-[var(--vtx-textSecondary)]">
            Confirme la finalización de la maniobra <strong className="text-[var(--vtx-accentPrimary)]">{selectedMovementForCompletion?.folio}</strong> para la unidad <strong className="text-[var(--vtx-textPrimary)]">{selectedMovementForCompletion?.unitOrTrailerIdentifier}</strong>.
          </p>

          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Odómetro Final Mula (Km)
            </label>
            <VortexInput
              type="number"
              value={(completionForm.finalOdometer ?? '').toString()}
              onChange={(val) => setCompletionForm({ ...completionForm, finalOdometer: Number(val) })}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Observaciones de Cierre
            </label>
            <VortexInput
              value={completionForm.observations || ''}
              onChange={(val) => setCompletionForm({ ...completionForm, observations: val })}
              placeholder="Unidad posicionada y calzada en rampa"
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={onCloseCompleteModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit" loading={loading} icon={Check}>
              Confirmar Cierre de Maniobra
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal Gasto Operativo */}
      <VortexModal
        isOpen={showExpenseModal}
        onClose={onCloseExpenseModal}
        title="Registrar Gasto Operativo de Patio a Comprobar"
      >
        <form onSubmit={handleRegisterExpense} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Maniobra Asociada
              </label>
              <VortexSelect
                value={expenseForm.yardSpottingMovementId}
                onChange={(val) => setExpenseForm({ ...expenseForm, yardSpottingMovementId: Number(val) })}
                options={spottingMovements.map(m => ({
                  value: m.id,
                  label: `${m.folio} - ${m.unitOrTrailerIdentifier}`
                }))}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Tipo de Gasto
              </label>
              <VortexSelect
                value={expenseForm.expenseType}
                onChange={(val) => setExpenseForm({ ...expenseForm, expenseType: String(val) })}
                options={[
                  { value: 'COMBUSTIBLE_MULA', label: 'Combustible Mula de Patio' },
                  { value: 'LAVADO_EXTERIOR', label: 'Lavado / Sanitizado de Caja' },
                  { value: 'REPARACION_MENOR', label: 'Reparación Menor en Bahía' },
                  { value: 'MANIOBRA_EXTERNA', label: 'Apoyo de Maniobra Externa' },
                  { value: 'INSUMOS_CASETA', label: 'Insumos y Papelería de Caseta' },
                ]}
              />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Importe')}
              </label>
              <VortexInput
                type="number"
                value={expenseForm.amount.toString()}
                onChange={(val) => setExpenseForm({ ...expenseForm, amount: Number(val) })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Moneda')}
              </label>
              <VortexSelect
                value={expenseForm.currency}
                onChange={(val) => setExpenseForm({ ...expenseForm, currency: String(val) })}
                options={[
                  { value: 'MXN', label: 'MXN - Pesos Mexicanos' },
                  { value: 'USD', label: 'USD - Dólares' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                No. Ticket / Factura
              </label>
              <VortexInput
                value={expenseForm.receiptOrTicketNumber || ''}
                onChange={(val) => setExpenseForm({ ...expenseForm, receiptOrTicketNumber: val.toUpperCase() })}
                placeholder="TCK-99214"
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Autorizado Por')}
              </label>
              <VortexInput
                readOnly
                disabled
                value={sessionAuthorizer}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Descripción / Motivo
              </label>
              <VortexInput
                value={expenseForm.expenseDescription || ''}
                onChange={(val) => setExpenseForm({ ...expenseForm, expenseDescription: val })}
                placeholder={t('Carga de 15L de diesel para mula de patio')}
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={onCloseExpenseModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit" loading={loading}>
              Guardar Gasto
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
