import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TripCashAdvanceState } from './useTripCashAdvanceState';

interface TripCashAdvanceTeamAndPolicyModalsProps {
  state: TripCashAdvanceState;
  onCreateTeamSettlement: (e: React.FormEvent) => Promise<void>;
  onUpsertFixedPolicy: (e: React.FormEvent) => Promise<void>;
}

export const TripCashAdvanceTeamAndPolicyModals: React.FC<TripCashAdvanceTeamAndPolicyModalsProps> = ({
  state,
  onCreateTeamSettlement,
  onUpsertFixedPolicy,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Modal Team Driver */}
      {state.isNewTeamSettlementModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsNewTeamSettlementModalOpen(false)}
          title="Registro de Liquidación para Pareja de Operadores"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onCreateTeamSettlement} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">ID Asignación</label>
                <VortexInput
                  type="number"
                  required
                  value={String(state.teamForm.assignmentOrderId || '')}
                  onChange={(val) => state.setTeamForm({ ...state.teamForm, assignmentOrderId: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Folio Viaje')}</label>
                <VortexInput
                  required
                  value={state.teamForm.tripFolio}
                  onChange={(val) => state.setTeamForm({ ...state.teamForm, tripFolio: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Operador 1 (Titular)</label>
                <VortexInput
                  required
                  value={state.teamForm.primaryDriverName}
                  onChange={(val) => state.setTeamForm({ ...state.teamForm, primaryDriverName: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Operador 2 (Relevo)</label>
                <VortexInput
                  required
                  value={state.teamForm.secondaryDriverName}
                  onChange={(val) => state.setTeamForm({ ...state.teamForm, secondaryDriverName: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Monto Total Anticipado</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(state.teamForm.totalAdvanceAmount || '')}
                  onChange={(val) => state.setTeamForm({ ...state.teamForm, totalAdvanceAmount: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">% Operador 1</label>
                <VortexInput
                  type="number"
                  value={String(state.teamForm.primaryDriverSplitPercentage)}
                  onChange={(val) => state.setTeamForm({ ...state.teamForm, primaryDriverSplitPercentage: Number(val), secondaryDriverSplitPercentage: 100 - Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">% Operador 2</label>
                <VortexInput
                  type="number"
                  disabled
                  value={String(state.teamForm.secondaryDriverSplitPercentage)}
                  onChange={() => {}}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton variant="secondary" onClick={() => state.setIsNewTeamSettlementModalOpen(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Deducción
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal Tabulador de Anticipo Fijo */}
      {state.isNewPolicyModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsNewPolicyModalOpen(false)}
          title={t('Configuración de Tabulador de Anticipo Fijo por Ruta')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onUpsertFixedPolicy} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Código de Tabulador</label>
                <VortexInput
                  required
                  value={state.policyForm.policyCode}
                  onChange={(val) => state.setPolicyForm({ ...state.policyForm, policyCode: val })}
                  placeholder="FX-MTY-NLD-T3"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Nombre Ruta</label>
                <VortexInput
                  required
                  value={state.policyForm.routeName}
                  onChange={(val) => state.setPolicyForm({ ...state.policyForm, routeName: val })}
                  placeholder="Monterrey - Nuevo Laredo"
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Ciudad Origen')}</label>
                <VortexInput
                  required
                  value={state.policyForm.originCity}
                  onChange={(val) => state.setPolicyForm({ ...state.policyForm, originCity: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Ciudad Destino')}</label>
                <VortexInput
                  required
                  value={state.policyForm.destinationCity}
                  onChange={(val) => state.setPolicyForm({ ...state.policyForm, destinationCity: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Anticipo Fijo Tabulado</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(state.policyForm.fixedAdvanceAmount || '')}
                  onChange={(val) => state.setPolicyForm({ ...state.policyForm, fixedAdvanceAmount: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Tope Máximo Permitido</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(state.policyForm.maxAdvanceAllowed || '')}
                  onChange={(val) => state.setPolicyForm({ ...state.policyForm, maxAdvanceAllowed: Number(val) })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton variant="secondary" onClick={() => state.setIsNewPolicyModalOpen(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Tabulador
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
