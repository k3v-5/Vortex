import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n } from '../../components/vortex';
import {
  EquipmentActionPlanDto,
  ActionPlanFormState,
  ResolvePlanFormState
} from './equipmentChecklistTypes';

interface EquipmentChecklistActionPlanModalsProps {
  showNewActionPlanModal: boolean;
  onCloseNewActionPlanModal: () => void;
  handleCreateActionPlan: (e: React.FormEvent) => void;
  actionPlanForm: ActionPlanFormState;
  setActionPlanForm: React.Dispatch<React.SetStateAction<ActionPlanFormState>>;

  showResolvePlanModal: boolean;
  onCloseResolvePlanModal: () => void;
  handleResolveActionPlan: (e: React.FormEvent) => void;
  resolvePlanForm: ResolvePlanFormState;
  setResolvePlanForm: React.Dispatch<React.SetStateAction<ResolvePlanFormState>>;
  selectedActionPlan: EquipmentActionPlanDto | null;
}

export const EquipmentChecklistActionPlanModals: React.FC<EquipmentChecklistActionPlanModalsProps> = ({
  showNewActionPlanModal,
  onCloseNewActionPlanModal,
  handleCreateActionPlan,
  actionPlanForm,
  setActionPlanForm,
  showResolvePlanModal,
  onCloseResolvePlanModal,
  handleResolveActionPlan,
  resolvePlanForm,
  setResolvePlanForm,
  selectedActionPlan
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showNewActionPlanModal && (
        <VortexModal
          title={t('Generar Plan de Acción Correctiva')}
          isOpen={showNewActionPlanModal}
          onClose={onCloseNewActionPlanModal}
        >
          <form onSubmit={handleCreateActionPlan} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Unidad Afectada"
                type="text"
                required
                value={actionPlanForm.equipmentEconomicNumber}
                onChange={(val) => setActionPlanForm({ ...actionPlanForm, equipmentEconomicNumber: val })}
              />
              <VortexSelect
                label={t('Severidad')}
                value={actionPlanForm.severity}
                onChange={(val) => setActionPlanForm({ ...actionPlanForm, severity: val })}
              >
                <option value="CRITICAL">Crítica (Inmoviliza Unidad)</option>
                <option value="HIGH">{t('Alta')}</option>
                <option value="MEDIUM">{t('Media')}</option>
                <option value="LOW">{t('Baja')}</option>
              </VortexSelect>
            </div>

            <VortexTextarea
              label="Causa Raíz Diagnosticada"
              rows={2}
              required
              value={actionPlanForm.rootCause}
              onChange={(val) => setActionPlanForm({ ...actionPlanForm, rootCause: val })}
            />

            <VortexTextarea
              label="Acción Correctiva a Ejecutar"
              rows={2}
              required
              value={actionPlanForm.correctiveAction}
              onChange={(val) => setActionPlanForm({ ...actionPlanForm, correctiveAction: val })}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Técnico Asignado"
                type="text"
                required
                value={actionPlanForm.assignedToTechnician}
                onChange={(val) => setActionPlanForm({ ...actionPlanForm, assignedToTechnician: val })}
              />
              <VortexInput
                label="Fecha Límite de Atención"
                type="date"
                required
                value={actionPlanForm.targetCompletionDateUtc}
                onChange={(val) => setActionPlanForm({ ...actionPlanForm, targetCompletionDateUtc: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseNewActionPlanModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Registrar Plan
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showResolvePlanModal && selectedActionPlan && (
        <VortexModal
          title={`Concluir Plan de Acción: ${selectedActionPlan.folio}`}
          isOpen={showResolvePlanModal}
          onClose={onCloseResolvePlanModal}
        >
          <form onSubmit={handleResolveActionPlan} className="space-y-4">
            <div className="p-3 rounded bg-[var(--vtx-bgSubtle)] text-xs space-y-1">
              <div><span className="font-semibold">{t('Unidad:')}</span> {selectedActionPlan.equipmentEconomicNumber}</div>
              <div><span className="font-semibold">Severidad:</span> {selectedActionPlan.severity}</div>
              <div><span className="font-semibold">Acción:</span> {selectedActionPlan.correctiveAction}</div>
            </div>

            <VortexInput
              label="Técnico que Concluyó"
              type="text"
              required
              value={resolvePlanForm.technicianName}
              onChange={(val) => setResolvePlanForm({ ...resolvePlanForm, technicianName: val })}
            />

            <VortexTextarea
              label="Notas de Resolución y Piezas Reemplazadas"
              rows={3}
              required
              value={resolvePlanForm.resolutionNotes}
              onChange={(val) => setResolvePlanForm({ ...resolvePlanForm, resolutionNotes: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseResolvePlanModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Cerrar Plan de Acción
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
